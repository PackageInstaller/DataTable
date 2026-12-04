using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

public class ExRawImage : RawImage, IUGUIEx
{
	[SerializeField]
	private bool _isAutoI18N;

	[SerializeField]
	[Tooltip("这里保持比例以高为基准")]
	private bool _preserveAspect;

	private int _lastTextureHeight;

	private int _lastTextureWidth;

	private bool _preserveAspectDirty;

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

	public bool preserveAspect
	{
		get
		{
			return _preserveAspect;
		}
		set
		{
			_preserveAspect = value;
			UpdateWidthBasedOnHeight();
		}
	}

	public object dynamicData { get; set; }

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	private void Update()
	{
		if (texture != null && (_lastTextureWidth != texture.width || _lastTextureHeight != texture.height))
		{
			_lastTextureWidth = texture.width;
			_lastTextureHeight = texture.height;
			_preserveAspectDirty = true;
		}
		if (_preserveAspectDirty)
		{
			_preserveAspectDirty = false;
			UpdateWidthBasedOnHeight();
		}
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

	private void UpdateWidthBasedOnHeight()
	{
		if (preserveAspect && !(texture == null) && texture.height != 0)
		{
			float num = (float)texture.width / (float)texture.height;
			float y = rectTransform.sizeDelta.y;
			float x = y * num;
			rectTransform.sizeDelta = new Vector2(x, y);
			_preserveAspectDirty = false;
		}
	}
}
