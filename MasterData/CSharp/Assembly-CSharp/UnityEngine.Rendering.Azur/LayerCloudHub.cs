namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public class LayerCloudHub : MonoBehaviour
{
	[NonReorderable]
	public Renderer[] extras;

	public Material mat;

	public Material matInstance { get; private set; }

	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			extras = GetComponentsInChildren<Renderer>();
			MeshRenderer component = GetComponent<MeshRenderer>();
			if (component != null && mat == null)
			{
				mat = new Material(component.sharedMaterial);
			}
		}
		if (mat != null)
		{
			matInstance = new Material(mat);
		}
	}

	private void OnDisable()
	{
		if (matInstance != null)
		{
			Object.DestroyImmediate(matInstance);
		}
	}
}
