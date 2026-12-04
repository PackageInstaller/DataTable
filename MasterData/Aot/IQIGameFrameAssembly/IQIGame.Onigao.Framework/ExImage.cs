using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

[AddComponentMenu("UIEx/ExImage", 14)]
public class ExImage : Image, IUGUIEx
{
	[SerializeField]
	private bool _isAutoI18N;

	[SerializeField]
	private Sprite[] _switchSprites;

	public override Material defaultMaterial
	{
		get
		{
			if (!(m_Material == null))
			{
				return base.defaultMaterial;
			}
			return UIGammaDefaultMaterial.Material;
		}
	}

	public bool isAutoI18N
	{
		get
		{
			return _isAutoI18N;
		}
		set
		{
			_isAutoI18N = value;
		}
	}

	public object dynamicData { get; set; }

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	public override void SetClipRect(Rect clipRect, bool validRect)
	{
		base.SetClipRect(clipRect, validRect);
		if (!(material == defaultMaterial))
		{
			Vector4 value = new Vector4(clipRect.x, clipRect.y, clipRect.width, clipRect.height);
			material.SetVector(UICoreHelper.UIClipRect, value);
		}
	}

	public override void SetClipSoftness(Vector2 clipSoftness)
	{
		base.SetClipSoftness(clipSoftness);
		if (!(material == defaultMaterial))
		{
			Vector4 value = new Vector4(clipSoftness.x, clipSoftness.y, 0f, 0f);
			material.SetVector(UICoreHelper.UIClipSoftnessRect, value);
		}
	}
}
