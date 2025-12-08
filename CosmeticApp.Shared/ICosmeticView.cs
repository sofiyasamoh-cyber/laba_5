using System;
using System.Collections.Generic;
using CosmeticApp.Model;

namespace CosmeticApp.Shared
{
    public interface ICosmeticView
    {
        
        event EventHandler LoadRequested;
        event EventHandler<int> CosmeticSelected;
        event EventHandler<Cosmetic> CosmeticCreateRequested;
        event EventHandler<Cosmetic> CosmeticUpdateRequested;
        event EventHandler<int> CosmeticDeleteRequested;
        event EventHandler<Brand> FilterByBrandRequested;
        event EventHandler<decimal> FilterExpensiveRequested;

        
        void DisplayCosmetics(IEnumerable<Cosmetic> cosmetics);
        void DisplayMessage(string message);
        void DisplayError(string error);
        void ClearForm();
        void PopulateForm(Cosmetic cosmetic);
    }
}