using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskManager.api.Models
{
    public class CompletionStatus
    {
        public int Id { get; set; }
        public required string Status { get; set; }
    }
}