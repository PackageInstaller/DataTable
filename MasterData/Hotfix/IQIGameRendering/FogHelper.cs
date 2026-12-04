using UnityEngine;

[ExecuteAlways]
public class FogHelper : MonoBehaviour
{
	private static readonly int BoundsCenterId = Shader.PropertyToID("_BoundsCenter");

	private static readonly int BoundsExtentsId = Shader.PropertyToID("_BoundsExtents");

	private Renderer targetRenderer;

	private MaterialPropertyBlock propertyBlock;

	private Renderer TargetRenderer
	{
		get
		{
			if (targetRenderer == null)
			{
				targetRenderer = GetComponent<Renderer>();
			}
			return targetRenderer;
		}
	}

	private void Update()
	{
		Renderer renderer = TargetRenderer;
		if (!(renderer == null))
		{
			Vector3 position = transform.position;
			Vector3 vector = transform.lossyScale * 0.5f;
			transform.rotation = Quaternion.identity;
			if (propertyBlock == null)
			{
				propertyBlock = new MaterialPropertyBlock();
			}
			renderer.GetPropertyBlock(propertyBlock);
			propertyBlock.SetVector(BoundsCenterId, position);
			propertyBlock.SetVector(BoundsExtentsId, vector);
			renderer.SetPropertyBlock(propertyBlock);
		}
	}
}
