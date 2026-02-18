using RandomPoseGenerator.Models;
using System.Net.Http.Json;

namespace RandomPoseGenerator.Services
{
	public class PoseService
	{
		private readonly HttpClient _httpClient;
		private List<PoseModel>? _poses;

		public PoseService(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task InitializeAsync()
		{
			if (_poses != null) return;

			_poses = await _httpClient.GetFromJsonAsync<List<PoseModel>>("poses.json");
		}

		public PoseModel? GetRandomPose()
		{
			if ( _poses == null || _poses.Count == 0) return null;

			var random = new Random();

			int index = random.Next(_poses.Count);

			return _poses[index];
		}
	}
}
