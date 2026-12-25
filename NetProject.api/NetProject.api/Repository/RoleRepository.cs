using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using NetProject.api.Models.Request;
using NetProject.api.Models.Response;

namespace NetProject.api.Repository
{
    public class RoleRepository
    {
        private string _connectionString = ConfigurationManager.ConnectionStrings["NetProjectDb"].ConnectionString;
        public bool Add(SaveRoleRequest request)
        {
            string sql = @"insert into dbo.Base_Role(role_id,role_title,role_describe,role_disabled,role_add_time,role_modify_time)
                           values (NEWID(),@RoleTitle,@RoleDescribe,@RoleDisabled,GETDATE(),GETDATE())";

            using(SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql,connection))
            {
                command.Parameters.Add("@RoleTitle", SqlDbType.NVarChar).Value = request.RoleTitle;
                command.Parameters.Add("@RoleDescribe", SqlDbType.NVarChar).Value = request.RoleDescribe;
                command.Parameters.Add("@RoleDisabled", SqlDbType.Char).Value = request.RoleDisabled;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool Edit(SaveRoleRequest request)
        {
            string sql = @"Update dbo.Base_Role
                           Set role_title = coalesce(@RoleTitle,role_title),
                               role_describe = coalesce(@RoleDescribe,role_describe),
                               role_disabled = coalesce(@RoleDisabled,role_disabled),
                               role_modify_time = GETDATE()
                            WHERE role_id = @RoleId";
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql,connection))
            {
                command.Parameters.Add("@RoleTitle", SqlDbType.NVarChar).Value = (object)request.RoleTitle ?? DBNull.Value;
                command.Parameters.Add("@RoleDescribe", SqlDbType.NVarChar).Value =(object) request.RoleDescribe ?? DBNull.Value;
                command.Parameters.Add("@RoleDisabled", SqlDbType.Char).Value = (object)request.RoleDisabled ?? DBNull.Value;
                command.Parameters.Add("@RoleId", SqlDbType.UniqueIdentifier).Value = request.RoleId;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }


        public RolePageListResponse List(RolePageListRequest request)
        {
            string sql = @"select count(*) from dbo.Base_Role;

                           select role_id,role_title,role_describe,role_disabled
                           from dbo.Base_Role
                           ORDER BY  role_modify_time,role_id";
            RolePageListResponse responses = new RolePageListResponse();

            using(SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    
                    //读第一条sql
                    reader.Read();
                    responses.Total = reader.GetInt32(0);
                    //sql 2
                    reader.NextResult();
                    while (reader.Read())
                    {
                        responses.RoleItems.Add(new RoleItem
                        {
                            RoleId = reader.GetGuid(reader.GetOrdinal("role_id")),
                            RoleDescribe = reader.GetString(reader.GetOrdinal("role_describe")),
                            RoleTitle = reader.GetString(reader.GetOrdinal("role_title")),
                            RoleDisabled = reader.GetString(reader.GetOrdinal("role_disabled"))
                        });
                    }
                    
                }
            }
            return responses;
        }

        public SaveRoleResponse Detail(Guid id)
        {
            string sql = @"select role_title,role_describe,role_disabled
                           from dbo.Base_Role 
                           WHERE  role_id = @id";
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    reader.Read();
                    return new SaveRoleResponse
                    {
                        RoleDescribe = reader.GetString(reader.GetOrdinal("role_describe")),
                        RoleDisabled = reader.GetString(reader.GetOrdinal("role_disabled")),
                        RoleTitle = reader.GetString(reader.GetOrdinal("role_title")),
                    };
                }
            }
        }
        
        public bool BindMenu(MenuBindRequest request)
        {
            string sql = @"insert into dbo.Base_RoleMenuRelation(relation_id,relation_role_id,relation_menu_id,role_add_time)
                           VALUES (NEWID(),@RoleId,@MenuId,GETDATE())";
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql,connection))
            {
                command.Parameters.Add("@RoleId", SqlDbType.UniqueIdentifier).Value = request.RelationRoleId;
                SqlParameter menuIdSqlParameter = command.Parameters.Add("@MenuId", SqlDbType.UniqueIdentifier);
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    command.Transaction = transaction;
                    try
                    {
                        foreach (RelationMenuId menuId in request.RelationMenuIds)
                        {
                            menuIdSqlParameter.Value = menuId;
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        return true;
                    } 
                    catch 
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }

        public bool Delete(Guid id)
        {
            //sql先根据roleId删除关联表中的所有绑定菜单,然后再删除角色
            string sql = @"DELETE FROM dbo.Base_RoleMenuRelation where relation_role_id = @RoleId;
                           DELETE FROM dbo.Base_Role where role_id = @RoleId;";
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                command.Parameters.Add("@RoleId", SqlDbType.UniqueIdentifier).Value = id;
                
                    
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        command.Transaction = transaction;
                        try
                        {
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            return true;
                        }
                        catch 
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                
                
            }
        }
    }
}