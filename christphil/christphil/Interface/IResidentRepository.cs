using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using christphil.Model;

namespace christphil.Interface
{
    public interface IResidentRepository
    {
        void Add(Resident resident);
        void Update(Resident resident);
        void Delete(int id);
        List<Resident> GetAll();
    }
}
