using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetPractice.AdoNet
{
    public class GradeDto
    {
        public int GradeId { get; set; }

        public int StudentId { get; set; }

        public string Subject { get; set; } = "";

        public int Mark { get; set; }
    }

}
