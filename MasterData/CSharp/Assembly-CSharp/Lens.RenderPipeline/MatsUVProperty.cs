using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class MatsUVProperty : MonoBehaviour
{
	public string propertyName;

	public List<Renderer> renders;

	[NonReorderable]
	public List<Vector4> tillingOffsets;

	private int propertyId;

	private MaterialPropertyBlock matProp;

	private bool reseted;

	private void Init()
	{
		propertyId = Shader.PropertyToID(propertyName);
		matProp = new MaterialPropertyBlock();
	}

	private void OnEnable()
	{
		Init();
	}

	private void OnDisable()
	{
		if (renders == null)
		{
			return;
		}
		foreach (Renderer render in renders)
		{
			if (!(render == null))
			{
				render.AZSetPropertyBlock("MatsUVProperty", null);
			}
		}
	}

	public void Update()
	{
		if (renders == null || tillingOffsets == null)
		{
			return;
		}
		if (matProp == null)
		{
			Init();
		}
		if (tillingOffsets.Count != renders.Count)
		{
			tillingOffsets.Add(new Vector4(1f, 1f, 0f, 0f));
			return;
		}
		for (int i = 0; i < renders.Count; i++)
		{
			Renderer r = renders.get_Item(i);
			Vector4 value = tillingOffsets.get_Item(i);
			r.AZGetPropertyBlock("MatsUVProperty", matProp);
			matProp.SetVector(propertyId, value);
			r.AZSetPropertyBlock("MatsUVProperty", matProp);
		}
	}

	private void OnValidate()
	{
	}
}
