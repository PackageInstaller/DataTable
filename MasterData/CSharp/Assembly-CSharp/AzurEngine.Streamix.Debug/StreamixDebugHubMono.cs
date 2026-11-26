using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixDebugHubMono : MonoBehaviour
{
	public StreamixDebugHubCore HubCore { get; set; }

	private void OnGUI()
	{
		HubCore?.Draw();
	}
}
