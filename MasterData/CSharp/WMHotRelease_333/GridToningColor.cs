using System.Collections;
using UnityEngine;

public class GridToningColor : BaseEffectToningColor
{
	private MeshRenderer _meshRenderer;

	private MaterialPropertyBlock _propertyBlock;

	private void Awake()
	{
		_meshRenderer = GetComponent<MeshRenderer>();
		_propertyBlock = new MaterialPropertyBlock();
	}

	private void Start()
	{
		if (!(_meshRenderer == null))
		{
			StartCoroutine(DelayToDo());
		}
	}

	private IEnumerator DelayToDo()
	{
		yield return new WaitForSeconds(0.01f);
		Color color = GetToningColor();
		_propertyBlock.SetColor("_Tint", color);
		_meshRenderer.SetPropertyBlock(_propertyBlock);
	}
}
