using UnityEngine;

namespace CSnap.Client;

public class HolographicShaderProxy : MonoBehaviour
{
	public Renderer[] renderers;

	[Range(0f, 1f)]
	public float DissoveValue;

	private static readonly int DissolveValueID = Shader.PropertyToID("_DissolveValue");

	private void Update()
	{
		SetMat();
	}

	private void OnEnable()
	{
		SetMat();
	}

	private void OnDisable()
	{
		SetMat();
	}

	private void SetMat()
	{
		Renderer[] array = renderers;
		for (int i = 0; i < array.Length; i++)
		{
			Material[] materials = array[i].materials;
			for (int j = 0; j < materials.Length; j++)
			{
				materials[j].SetFloat(DissolveValueID, DissoveValue);
			}
		}
	}
}
