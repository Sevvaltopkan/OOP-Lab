using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example
{
    public abstract class BaseClass
    {
        protected BaseClass()
        {
            Id = Guid.NewGuid();
            CreatedDate = DateTime.Now;
        }

        public Guid Id { get; private set; }
        public DateTime CreatedDate { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}- Created Date: {CreatedDate}";
        }
    }
}
