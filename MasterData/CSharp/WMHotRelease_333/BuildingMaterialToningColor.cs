using UnityEngine;

public class BuildingMaterialToningColor : BuildingBaseToningColor
{
	public string propertyName;

	private Renderer _meshRenderer;

	private MaterialPropertyBlock _propertyBlock;

	private void Awake()
	{
		_meshRenderer = GetComponent<Renderer>();
		_propertyBlock = new MaterialPropertyBlock();
	}

	protected override void ChangeColor()
	{
		if (!(_meshRenderer == null))
		{
			Color toningColor = GetToningColor();
			_meshRenderer.GetPropertyBlock(_propertyBlock);
			_propertyBlock.SetColor(propertyName, toningColor);
			_meshRenderer.SetPropertyBlock(_propertyBlock);
		}
	}
}
