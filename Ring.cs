using System;
using System.Collections.Generic;
using System.Text;

namespace GeOOP
{
public class Ring : IKujund
    {
        public double Rad { get; set; }
        public Ring(double rad)
        {
            Rad = rad;
        }
        public double ArvutaPindala() => Math.PI * (Rad * Rad);
        public double ArvutaÜmbermõõt() => (2 * Math.PI) * Rad;
    }
}
