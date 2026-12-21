using System;
using System.Collections.Generic;
using System.Text;

namespace BilgisayarTeknikServis.Entities
{
    // Tum tablolar icin ortak ozellikleri barindiran soyut temel sinif (Abstraction ve Inheritance)
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}