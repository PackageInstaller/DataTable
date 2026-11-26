using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LPhotoRawImage))]
public class LPhotoRawImageBinder : LRawImageBinder
{
	public new enum AttributeType
	{
		TextureName = 10005,
		MaterialName = 20005,
		CullNoneSprite = 30003,
		UvRect = 40010,
		OnCullStateChanged = 50101,
		Maskable = 60003,
		IsMaskingGraphic = 70003,
		Color = 80007,
		RaycastTarget = 90003,
		Enabled = 100003,
		PhotoName = 110005,
		Texture = 120011,
		Desaturate = 130003
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		LPhotoRawImage lPhotoRawImage = mono as LPhotoRawImage;
		if (!(lPhotoRawImage == null))
		{
			switch ((AttributeType)linkerType)
			{
			case AttributeType.TextureName:
				lPhotoRawImage.UnLoadPhoto();
				base.SetString(mono, linkerType, value);
				break;
			case AttributeType.PhotoName:
				lPhotoRawImage.LoadPhoto(value);
				break;
			default:
				base.SetString(mono, linkerType, value);
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		LPhotoRawImage lPhotoRawImage = mono as LPhotoRawImage;
		if (!(lPhotoRawImage == null))
		{
			if (linkerType == 130003)
			{
				lPhotoRawImage.Desaturate = value;
			}
			else
			{
				base.SetBoolean(mono, linkerType, value);
			}
		}
	}

	public override void SetSystemObject(Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		LPhotoRawImage lPhotoRawImage = mono as LPhotoRawImage;
		if (!(lPhotoRawImage == null))
		{
			if (linkerType == 120011)
			{
				lPhotoRawImage.SetExternalTexture(value as Texture);
			}
			else
			{
				base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
			}
		}
	}
}
