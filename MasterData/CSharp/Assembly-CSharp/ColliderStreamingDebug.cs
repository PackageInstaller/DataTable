using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

public class ColliderStreamingDebug : MonoBehaviour
{
	[SerializeField]
	private bool isDebug;

	public bool IsDebug
	{
		get
		{
			return isDebug;
		}
		set
		{
			isDebug = value;
		}
	}

	public ColliderStreaming ColliderStreaming { get; set; }

	private void OnGUI()
	{
		if (isDebug)
		{
			GUI.skin.label.fontSize = 18;
			Rect position = new Rect(10f, 10f, 480f, 250f);
			GUI.Box(position, "Collider Metrics");
			GUI.Label(new Rect(position.x + 10f, position.y + 30f, 400f, 40f), $"Collider Count: {ColliderStreaming.ColliderCount}");
			GUI.Label(new Rect(position.x + 10f, position.y + 70f, 400f, 40f), $"Box Count: {ColliderStreaming.BoxColliderCount}");
			GUI.Label(new Rect(position.x + 10f, position.y + 110f, 400f, 40f), $"Mesh Count: {ColliderStreaming.MeshColliderCount}");
			GUI.Label(new Rect(position.x + 10f, position.y + 150f, 400f, 40f), $"Sphere Count: {ColliderStreaming.SphereColliderCount}");
			GUI.Label(new Rect(position.x + 10f, position.y + 190f, 400f, 40f), $"Capsule Count: {ColliderStreaming.CapsuleColliderCount}");
		}
	}
}
