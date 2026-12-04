using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class GrayGroup : MonoBehaviour
{
	[SerializeField]
	private bool _isGray = true;

	[SerializeField]
	private Material _grayMaterial;

	private Dictionary<Graphic, Material> originalMaterials = new Dictionary<Graphic, Material>();

	public bool isGray
	{
		get
		{
			return _isGray;
		}
		set
		{
			if (_isGray != value)
			{
				_isGray = value;
				ApplyGray(_isGray);
			}
		}
	}

	private void Awake()
	{
		if (_grayMaterial == null)
		{
			LogGame.LogError("_grayMaterial 未赋值！建议使用Res/03_Prefabs/UI/Common/Material/UIGrayMaterial.mat");
		}
	}

	private void OnEnable()
	{
		ApplyGray(_isGray);
	}

	private void OnDisable()
	{
		foreach (KeyValuePair<Graphic, Material> originalMaterial in originalMaterials)
		{
			if (originalMaterial.Key != null)
			{
				originalMaterial.Key.material = originalMaterial.Value;
			}
		}
		originalMaterials.Clear();
	}

	private void ApplyGray(bool isGray)
	{
		ExImage[] componentsInChildren = GetComponentsInChildren<ExImage>(includeInactive: true);
		foreach (ExImage exImage in componentsInChildren)
		{
			if (!originalMaterials.ContainsKey(exImage))
			{
				originalMaterials.set_Item((Graphic)exImage, exImage.material);
			}
			exImage.material = ((isGray && _grayMaterial != null) ? _grayMaterial : originalMaterials.get_Item((Graphic)exImage));
		}
	}
}
