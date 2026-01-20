using ADO.crudOps.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.crudOps.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<Students> GetAll();
        Students GetById(int id);
        int CreateStudent(Students s);
        int UpdateStudent(Students s);
        int DeleteStudent(int id);
    }
}
