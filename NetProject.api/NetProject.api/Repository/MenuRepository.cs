using NetProject.api.Models.Request;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using NetProject.api.Models.Response;
using WebGrease;

namespace NetProject.api.Repository
{
    public class MenuRepository
    {
        
        
        public bool AddMenu(CreateMenuRequest request)
        {
            string sql = @"INSERT INTO dbo.Base_Menu
                        (menu_id,menu_father_id,menu_title,menu_describe,menu_type,menu_url,menu_disabled,menu_add_time,menu_modify_time)
                        VALUES(NEWID(),@FatherId,@MenuTitle,@MenuDescribe,@MenuType,@MenuUrl,@MenuDisabled,GETDATE(),GETDATE());";
            //建立数据库链接
            string connectionString = ConfigurationManager.ConnectionStrings["NetProjectDb"].ConnectionString;
            //1.获取数据库名称
            Guid fatherId = request.MenuFatherId ?? Guid.Empty;
            //建立连接
            using (SqlConnection connection = new SqlConnection(connectionString))
                //建立命令对象,传入sql


            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@FatherId", SqlDbType.UniqueIdentifier).Value = fatherId;
                command.Parameters.Add("@MenuTitle", SqlDbType.NVarChar).Value = request.MenuTitle;
                command.Parameters.Add("@MenuDescribe", SqlDbType.NVarChar).Value = request.MenuDescribe;
                command.Parameters.Add("@MenuType", SqlDbType.VarChar).Value = request.MenuType;
                command.Parameters.Add("@MenuUrl", SqlDbType.VarChar).Value = request.MenuUrl;
                command.Parameters.Add("@MenuDisabled", SqlDbType.Char).Value = request.MenuDisabled;
                //打开数据库链接
                connection.Open();
                //执行insert语句， ==1的意思是返回影响的行数是否是1
                return command.ExecuteNonQuery() == 1;
            }
           
        }

        public bool Edit(CreateMenuRequest request)
        {
            string sql = @"update dbo.Base_Menu 
                           Set menu_title = coalesce(@MenuTitle,menu_title)
                             ,menu_url = coalesce(@MenuUrl,menu_url)
                             ,menu_disabled = coalesce(@MenuDisabled,menu_disabled)
                             ,menu_describe = coalesce(@MenuDescribe,menu_describe)
                             ,menu_modify_time = GETDATE()
                           where menu_id = @MenuId";
            string connectionString = ConfigurationManager.ConnectionStrings["NetProjectDb"].ConnectionString;
            using(SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                
                command.Parameters.Add("@MenuTitle", SqlDbType.NVarChar).Value = (object)request.MenuTitle?? DBNull.Value;
                command.Parameters.Add("@MenuUrl", SqlDbType.VarChar).Value = (object)request.MenuUrl?? DBNull.Value;
                command.Parameters.Add("@MenuDisabled", SqlDbType.Char).Value = (object)request.MenuDisabled?? DBNull.Value ;
                command.Parameters.Add("@MenuDescribe", SqlDbType.NVarChar).Value = (object)request.MenuDescribe?? DBNull.Value;
                command.Parameters.Add("@MenuId", SqlDbType.UniqueIdentifier).Value =request.MenuId;
                //打开连接
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        //返回菜单详情
        public MenuDetailResponse MenuDetail(Guid menuId)
        {
            //1.sql
            string sql = @"SELECT m.menu_title,m.menu_type,m.menu_describe,m.menu_url,m.menu_disabled,
                            m.menu_add_time,m.menu_modify_time,m.menu_father_id,p.menu_title as father_title,p.menu_id
                            FROM dbo.Base_Menu as m 
                                left join dbo.Base_menu as p on m.menu_father_id = p.menu_id 
                            WHERE m.menu_id = @MenuId";
            //2. dbConnection
            string connectionString = ConfigurationManager.ConnectionStrings["NetProjectDb"].ConnectionString;
            //3.
            using (SqlConnection connection = new SqlConnection(connectionString))

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@MenuId", SqlDbType.UniqueIdentifier).Value = menuId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }
                    return new MenuDetailResponse
                    {
                        MenuId = menuId,
                        MenuDescribe = reader.GetString(reader.GetOrdinal("menu_describe")),
                        MenuTitle = reader.GetString(reader.GetOrdinal("menu_title")),
                        MenuType = reader.GetString(reader.GetOrdinal("menu_type")),
                        MenuUrl = reader.GetString(reader.GetOrdinal("menu_url")),
                        MenuDisabled = reader.GetString(reader.GetOrdinal("menu_disabled")),
                        MenuAddTime = reader.GetDateTime(reader.GetOrdinal("menu_add_time")),
                        MenuModifyTime = reader.GetDateTime(reader.GetOrdinal("menu_modify_time")),
                        MenuFatherId = reader.GetGuid(reader.GetOrdinal("menu_father_id")),
                        MenuFatherTitle = reader.GetString(reader.GetOrdinal("father_title"))?? null
                    };
                }
            }
        }

        public List<MenuTreeResponse> MenuTree()
        {
            string sql = @"SELECT menu_id, menu_title,
                        NULLIF(menu_father_id,N'00000000-0000-0000-0000-000000000000') as father_id
                        FROM dbo.Base_Menu";
            //1.拿到数据库
            string connectionString = ConfigurationManager.ConnectionStrings["NetProjectDb"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                //开启连接
                connection.Open();
                //命令对象读取数据库
                using (var reader = command.ExecuteReader())
                {
                    List<MenuTreeResponse> responses = new List<MenuTreeResponse>();
                    while (reader.Read())
                    {
                        MenuTreeResponse response = new MenuTreeResponse
                        {
                            MenuId = reader.GetGuid(reader.GetOrdinal("menu_id")),
                            MenuTitle = reader.GetString(reader.GetOrdinal("menu_title")),
                            MenuFatherId = reader.IsDBNull(reader.GetOrdinal("father_id")) ? (Guid?)null : reader.GetGuid(reader.GetOrdinal("father_id"))
                        };
                        responses.Add(response);
                    }

                    return responses;
                }
            }
            
        }

        public MenuPageResponse PageList(MenuListRequest request)
        {
            int page = request.Page;
            int pageSize = request.PageSize;
            //1.sql查询,先查出所有的一级菜单
            string sql = @"Select COUNT(*) From dbo.Base_Menu;
 
                           Select menu_id,menu_title,menu_type,menu_url,menu_disabled,menu_describe,menu_father_id
                           From dbo.Base_Menu
                           Order By menu_add_time,menu_id
                           OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY; ";
            MenuPageResponse responses = new MenuPageResponse();
            string connectionString = ConfigurationManager.ConnectionStrings["NetProjectDb"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql,connection))
            {
                //赋值
                command.Parameters.Add("@Offset", SqlDbType.BigInt).Value = (page -1L) * pageSize;
                command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    //读第一条sql
                    reader.Read();
                    responses.Total = reader.GetInt32(0);
                    
                    //读第二条sql
                    reader.NextResult();
                    
                    while (reader.Read())
                    {
                        responses.Rows.Add(new MenuItemResponse
                        {
                            MenuId = reader.GetGuid(reader.GetOrdinal("menu_id")),
                            MenuTitle = reader.GetString(reader.GetOrdinal("menu_title")),
                            MenuType = reader.GetString(reader.GetOrdinal("menu_type")),
                            MenuDisabled = reader.GetString(reader.GetOrdinal("menu_disabled")),
                            MenuDescribe = reader.GetString(reader.GetOrdinal("menu_describe")),
                            MenuUrl = reader.GetString(reader.GetOrdinal("menu_url")),
                            MenuFatherId = reader.GetGuid(reader.GetOrdinal("menu_father_id"))
                        });
                        
                    }
                }
            }
            return responses;
        }
    }
}