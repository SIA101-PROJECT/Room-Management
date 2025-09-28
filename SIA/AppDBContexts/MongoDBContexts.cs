using MongoDB.Driver;
using SIA.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace SIA.AppDBContexts
{
    public class MongoDBContexts
    {
        private readonly IMongoDatabase _database;

        public MongoDBContexts()
        {
            var connectionString = ConfigurationManager.AppSettings["MongoDbConnection"];
            var databaseName = ConfigurationManager.AppSettings["MongoDbDatabase"];

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<RoomManagement> RoomManagement => _database.GetCollection<RoomManagement>("RoomManagement");
        public IMongoCollection<Test> Test => _database.GetCollection<Test>("Test");
    }
}