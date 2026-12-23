using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_advanced_session02
{
    class Product
    {
        private int id;
        private string name;
        private string category;
        private double price;
        private int stock;

        public int Id
        {
            get { return id; }
            set 
            {
                if(value > 0)
                    id = value;
            }
        }
        public string Name
        {
            get { return name; }
            set
            {
                if(!string.IsNullOrEmpty(value))
                    name = value;
            }
        }
        public string Category
        {
            get { return category; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    category = value;
            }
        }
        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0) 
                    price = value;
            }
        }
        public int Stock
        {
            get { return stock; }
            set
            {
                if (value > 0)
                    stock = value;
            }

        }
    }
}
