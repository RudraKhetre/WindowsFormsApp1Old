namespace WindowsFormsApp1
{
    public class SubmissionRecord
    {
        public int SrNo { get; set; }
        public bool Select { get; set; }
        public string ISN { get; set; }
        public string SeqNo { get; set; }
        public string DrugAPI { get; set; }
        public string SubOwner { get; set; }
        public string UUID { get; set; }
        public string CurrentRootDirName { get; set; }
        public string NewRootDirName { get; set; }

        // Constructor to make creating new records easier
        public SubmissionRecord(int srNo, string isn, string seqNo, string drugApi, string subOwner, string uuid, string currentName)
        {
            SrNo = srNo;
            Select = false; // Checkboxes are unchecked by default
            ISN = isn;
            SeqNo = seqNo;
            DrugAPI = drugApi;
            SubOwner = subOwner;
            UUID = uuid;
            CurrentRootDirName = currentName;
            // The logic for the "New Name" is based on the image provided
            NewRootDirName = $"{srNo}max-length-root-director";
        }
    }
}