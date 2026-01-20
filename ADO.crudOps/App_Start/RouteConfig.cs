using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ADO.crudOps
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapMvcAttributeRoutes();

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Students", action = "GetStudents", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "NewEntry",
                url: "{controller}/{action}",
                defaults: new { controller = "Students", action = "AddStudent", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Retrieve",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Students", action = "GetStudentDetails", id = UrlParameter.Optional },
                constraints: new { id =@"\d+"}
            );
            routes.MapRoute(
                name: "Update",
                url: "{controller}/{action}",
                defaults: new { controller = "Students", action = "Update", id = UrlParameter.Optional }
            );
            routes.MapRoute(
                name: "Delete",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Students", action = "DeleteStudent", id = UrlParameter.Optional }
            );
        }
    }
}
