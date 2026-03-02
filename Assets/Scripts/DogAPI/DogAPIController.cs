using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

namespace DogAPI
{
    public class DogAPIController : MonoBehaviour
    {
        private const string BASE_URL = "https://dogapi.dog/api/v2/breeds";
        
        // This event is fired when dog data is successfully fetched and parsed
        public event Action<DogApiResponse> OnDogsFetched;
        public event Action<string> OnError;

        /// <summary>
        /// Fetches a list of dog breeds from the API for a specific page and size.
        /// </summary>
        /// <param name="pageNumber">The page number to fetch (1-indexed)</param>
        /// <param name="pageSize">The number of breeds per page</param>
        public void FetchDogBreeds(int pageNumber, int pageSize)
        {
            /// <summary>
            /// Starts the coroutine to perform the web request.
            /// </summary>
            StartCoroutine(GetDogBreedsCoroutine(pageNumber, pageSize));
        }

        private IEnumerator GetDogBreedsCoroutine(int pageNumber, int pageSize)
        {
            string url = $"{BASE_URL}?page[number]={pageNumber}&page[size]={pageSize}";

            using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
            {
                // Send the request and wait for a response
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.ConnectionError || 
                    webRequest.result == UnityWebRequest.Result.DataProcessingError ||
                    webRequest.result == UnityWebRequest.Result.ProtocolError)
                {
                    Debug.LogError($"Error Fetching Dog Data: {webRequest.error}");
                    OnError?.Invoke(webRequest.error);
                }
                else
                {
                    // Successfully fetched data
                    string jsonResponse = webRequest.downloadHandler.text;
                    
                    try 
                    {
                        // Parse JSON using Newtonsoft
                        DogApiResponse response = JsonConvert.DeserializeObject<DogApiResponse>(jsonResponse);
                        OnDogsFetched?.Invoke(response);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Error Parsing Dog JSON: {e.Message}");
                        OnError?.Invoke("Failed to parse dog data.");
                    }
                }
            }
        }
    }
}
