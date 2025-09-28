using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SIA.Models
{
    public class RoomManagement
    {
        [BsonId]
        public ObjectId Id { get; set; } 

        [BsonElement("name")]
        public string Name { get; set; }

        //[BsonElement("room_type")]
        //public string room_type { get; set; }

        //[BsonElement("capacity")]
        //public int capacity { get; set; }

        //[BsonElement("price")]
        //public double price { get; set; }

        //[BsonElement("status")]
        //public string status { get; set; }
    }
}