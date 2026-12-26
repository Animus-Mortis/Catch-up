using System.Threading.Tasks;
using CatchUp.Shared.Dto;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class PingTest : MonoBehaviour
{
   private const string BaseUrl = "http://localhost:5287";

   private async void Start()
   {
      var response = await Get<PingResponse>("/ping");
      Debug.Log($"Server says: {response.Message}, time: {response.ServerTime}");
   }
   
   private static async Task<T> Get<T>(string path)
   {
      using var request = UnityWebRequest.Get(BaseUrl + path);
      var operation = request.SendWebRequest();

      while (!operation.isDone)
         await Task.Yield();

      if (request.result != UnityWebRequest.Result.Success)
         throw new System.Exception($"{request.responseCode} {request.error}");

      return JsonConvert.DeserializeObject<T>(request.downloadHandler.text);
   }
}
