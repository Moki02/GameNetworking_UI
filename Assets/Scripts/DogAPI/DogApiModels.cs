using System.Collections.Generic;
using Newtonsoft.Json;

namespace DogAPI
{
    [System.Serializable]
    public class DogApiResponse
    {
        [JsonProperty("data")]
        public List<DogBreed> Data { get; set; }

        [JsonProperty("meta")]
        public MetaData Meta { get; set; }

        [JsonProperty("links")]
        public LinksData Links { get; set; }
    }

    [System.Serializable]
    public class DogBreed
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("attributes")]
        public BreedAttributes Attributes { get; set; }
        
        [JsonProperty("relationships")]
        public Relationships Relationships { get; set; }
    }

    [System.Serializable]
    public class BreedAttributes
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("life")]
        public LifeSpan Life { get; set; }

        [JsonProperty("male_weight")]
        public Weight RangeMaleWeight { get; set; }

        [JsonProperty("female_weight")]
        public Weight RangeFemaleWeight { get; set; }

        [JsonProperty("hypoallergenic")]
        public bool Hypoallergenic { get; set; }
    }

    [System.Serializable]
    public class LifeSpan
    {
        [JsonProperty("max")]
        public int Max { get; set; }

        [JsonProperty("min")]
        public int Min { get; set; }
    }

    [System.Serializable]
    public class Weight
    {
        [JsonProperty("max")]
        public int Max { get; set; }

        [JsonProperty("min")]
        public int Min { get; set; }
    }
    
    [System.Serializable]
    public class Relationships
    {
        [JsonProperty("group")]
        public GroupRelation Group { get; set; }
    }

     [System.Serializable]
    public class GroupRelation
    {
        [JsonProperty("data")]
        public GroupData Data { get; set; }
    }

    [System.Serializable]
    public class GroupData
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }


    [System.Serializable]
    public class MetaData
    {
        [JsonProperty("pagination")]
        public PaginationData Pagination { get; set; }
    }

    [System.Serializable]
    public class PaginationData
    {
        [JsonProperty("current")]
        public int Current { get; set; }

        [JsonProperty("next")]
        public int Next { get; set; }

        [JsonProperty("last")]
        public int Last { get; set; }

        [JsonProperty("records")]
        public int Records { get; set; }
    }

    [System.Serializable]
    public class LinksData
    {
        [JsonProperty("self")]
        public string Self { get; set; }

        [JsonProperty("current")]
        public string Current { get; set; }

        [JsonProperty("next")]
        public string Next { get; set; }

        [JsonProperty("last")]
        public string Last { get; set; }
    }
}
