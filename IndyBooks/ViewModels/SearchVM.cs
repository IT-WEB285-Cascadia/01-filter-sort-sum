using System;
using System.ComponentModel.DataAnnotations;
namespace IndyBooks.ViewModels
{
    public class SearchVM
    {
        [Display(Name = "Title to Find: ")]
        public String Title { get; set; } = "";

        [Display(Name = "Half-Price Sale: ")]
        public Boolean HalfPriceSale { get; set; }

        [Display(Name = "Author's Last Name: ")]
        public String Author { get; set; } = "";

        [Display(Name = "Min Price: ")]
        public Decimal MinPrice { get; set; }

        [Display(Name = "Max Price: ")]
        public Decimal MaxPrice { get; set; }
        
    }
}
