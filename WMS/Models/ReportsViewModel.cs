using System.Collections.Generic;

namespace WMS.Models
{
    public class ReportsViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalMovements { get; set; }
        public int TotalTriagesInProgress { get; set; }
        public List<Product> LowStockProducts { get; set; }
        public List<Movement> RecentMovements { get; set; }
        public Dictionary<TriageStage, int> TriageStageCounts { get; set; }
    }
}
