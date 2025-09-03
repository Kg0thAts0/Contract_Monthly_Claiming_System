namespace Contract_Monthly_Claiming_System.Models
{
    public class ReportModel
    {

        public string LecturerName { get; set; }
        public int TotalClaims { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public decimal TotalPaid { get; set; }

    }
}
