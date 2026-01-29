using System;

namespace MongoDb.Models;

public class MongoDBSettings
{
    public string AtlasURI { get; set; }
    public string DatabaseName { get; set; }
    public string LocalURI { get; set; }
    public bool UseLocalMongoDB { get; set; }

    public string ConnectionString => UseLocalMongoDB ? LocalURI : AtlasURI;
}
