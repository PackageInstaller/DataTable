using UnityEngine;

[ExecuteInEditMode]
public class EffectOffsetTransScale : MonoBehaviour
{
	public Renderer renderer;

	private MaterialPropertyBlock props;

	private void OnEnable()
	{
		renderer = GetComponent<Renderer>();
		props = new MaterialPropertyBlock();
	}

	private void OnDisable()
	{
		renderer.AZGetPropertyBlock("EffectOffsetTransScale", props);
		props.Clear();
		renderer?.AZSetPropertyBlock("EffectOffsetTransScale", props);
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (renderer != null && props != null)
		{
			renderer.AZGetPropertyBlock("EffectOffsetTransScale", props);
			props.SetVector("_OffsetTransformScale", transform.lossyScale);
			renderer?.AZSetPropertyBlock("EffectOffsetTransScale", props);
		}
	}
}
