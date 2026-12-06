using UnityEngine;

public class PrebakeSceneToCubemap : MonoBehaviour
{
	public Vector3 size = Vector3.one;

	public Vector3 center = Vector3.zero;

	public string savePath = "Assets/ArtsResource/Scene/Aimo_Common/";

	public int resolution = 1024;

	public Vector2 nearFarClip = new Vector2(0.1f, 100f);

	public LayerMask prebakeLayerMask = 1;

	public string reflectionLayerName = "TransparentEnvironment";
}
