using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.Models
{
    public class Division
    {
        public int DivisionId {get; set;}
        public string DivisionName {get; set;} = "";

        public Division(){}
    }
}