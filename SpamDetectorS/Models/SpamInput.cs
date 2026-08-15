using Microsoft.ML.Data;

namespace SpamDetectorS.Models
{
    public class SpamInput
    {
        [LoadColumn(0)] public float WordFreq_Make { get; set; }
        [LoadColumn(1)] public float WordFreq_Address { get; set; }
        [LoadColumn(2)] public float WordFreq_All { get; set; }
        [LoadColumn(3)] public float WordFreq_3d { get; set; }
        [LoadColumn(4)] public float WordFreq_Our { get; set; }
        [LoadColumn(5)] public float WordFreq_Over { get; set; }
        [LoadColumn(6)] public float WordFreq_Remove { get; set; }
        [LoadColumn(7)] public float WordFreq_Internet { get; set; }
        [LoadColumn(8)] public float WordFreq_Order { get; set; }
        [LoadColumn(9)] public float WordFreq_Mail { get; set; }
        [LoadColumn(10)] public float WordFreq_Receive { get; set; }
        [LoadColumn(11)] public float WordFreq_Will { get; set; }
        [LoadColumn(12)] public float WordFreq_People { get; set; }
        [LoadColumn(13)] public float WordFreq_Report { get; set; }
        [LoadColumn(14)] public float WordFreq_Addresses { get; set; }
        [LoadColumn(15)] public float WordFreq_Free { get; set; }
        [LoadColumn(16)] public float WordFreq_Business { get; set; }
        [LoadColumn(17)] public float WordFreq_Email { get; set; }
        [LoadColumn(18)] public float WordFreq_You { get; set; }
        [LoadColumn(19)] public float WordFreq_Credit { get; set; }
        [LoadColumn(20)] public float WordFreq_Your { get; set; }
        [LoadColumn(21)] public float WordFreq_Font { get; set; }
        [LoadColumn(22)] public float WordFreq_000 { get; set; }
        [LoadColumn(23)] public float WordFreq_Money { get; set; }
        [LoadColumn(24)] public float WordFreq_Hp { get; set; }
        [LoadColumn(25)] public float WordFreq_Hpl { get; set; }
        [LoadColumn(26)] public float WordFreq_George { get; set; }
        [LoadColumn(27)] public float WordFreq_650 { get; set; }
        [LoadColumn(28)] public float WordFreq_Lab { get; set; }
        [LoadColumn(29)] public float WordFreq_Labs { get; set; }
        [LoadColumn(30)] public float WordFreq_Telnet { get; set; }
        [LoadColumn(31)] public float WordFreq_857 { get; set; }
        [LoadColumn(32)] public float WordFreq_Data { get; set; }
        [LoadColumn(33)] public float WordFreq_415 { get; set; }
        [LoadColumn(34)] public float WordFreq_85 { get; set; }
        [LoadColumn(35)] public float WordFreq_Technology { get; set; }
        [LoadColumn(36)] public float WordFreq_1999 { get; set; }
        [LoadColumn(37)] public float WordFreq_Parts { get; set; }
        [LoadColumn(38)] public float WordFreq_Pm { get; set; }
        [LoadColumn(39)] public float WordFreq_Direct { get; set; }
        [LoadColumn(40)] public float WordFreq_Cs { get; set; }
        [LoadColumn(41)] public float WordFreq_Meeting { get; set; }
        [LoadColumn(42)] public float WordFreq_Original { get; set; }
        [LoadColumn(43)] public float WordFreq_Project { get; set; }
        [LoadColumn(44)] public float WordFreq_Re { get; set; }
        [LoadColumn(45)] public float WordFreq_Edu { get; set; }
        [LoadColumn(46)] public float WordFreq_Table { get; set; }
        [LoadColumn(47)] public float WordFreq_Conference { get; set; }
        [LoadColumn(48)] public float CharFreq_Semicolon { get; set; } // ;
        [LoadColumn(49)] public float CharFreq_RoundBracket { get; set; } // (
        [LoadColumn(50)] public float CharFreq_SquareBracket { get; set; } // [
        [LoadColumn(51)] public float CharFreq_Exclamation { get; set; } // !
        [LoadColumn(52)] public float CharFreq_Dollar { get; set; } // $
        [LoadColumn(53)] public float CharFreq_Hash { get; set; } // #
        [LoadColumn(54)] public float CapitalRunLengthAverage { get; set; }
        [LoadColumn(55)] public float CapitalRunLengthLongest { get; set; }
        [LoadColumn(56)] public float CapitalRunLengthTotal { get; set; }

        // Label (spam or not)
        [LoadColumn(57)] public bool Label { get; set; }
    }
}