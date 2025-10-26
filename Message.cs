using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example
{
    public class Message : BaseClass
    {

        private string _content = string.Empty;

        public Guid SenderId { get; private set; }
        public Guid RecevierId { get; private set; } 

        public string Content
        {
            get => _content;
            set
            {
                if (string.IsNullOrEmpty(value))
                    value = "*";
                _content = value;

            }
        }

        public Message(Guid senderId, Guid recevierId, string content) : base()
        {
            if (senderId == Guid.Empty)
                throw new ArgumentException("SenderId bos olamaz.");
            if (recevierId == Guid.Empty)
                throw new ArgumentException("RecevierId bos olamaz.");

            SenderId = senderId;
            RecevierId = recevierId;

            Content = content;
        }

        public override string ToString()
        {
            return $"{CreatedDate}-{SenderId}-{RecevierId}-{Content}";
        }
    }
}
