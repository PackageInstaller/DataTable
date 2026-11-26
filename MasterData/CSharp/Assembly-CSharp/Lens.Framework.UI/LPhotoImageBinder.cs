using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LPhotoImage))]
public class LPhotoImageBinder : BinderBase
{
	public enum AttributeType
	{
		spriteName = 10005,
		spriteNameByResource = 220005,
		materialName = 20005,
		cullNoneSprite = 30003,
		sprite = 40008,
		overrideSprite = 50008,
		preserveAspect = 60003,
		fillCenter = 70003,
		fillAmount = 80006,
		fillClockwise = 90003,
		fillOrigin = 100004,
		alphaHitTestMinimumThreshold = 110006,
		useSpriteMesh = 120003,
		pixelsPerUnitMultiplier = 130006,
		onCullStateChanged = 140101,
		maskable = 150003,
		isMaskingGraphic = 160003,
		color = 170007,
		raycastTarget = 180003,
		enabled = 190003,
		desaturate = 200003,
		colorTransparent = 210006
	}

	private AssetOperation assetOperation;

	public override void SetString(Object mono, int linkerType, string value)
	{
		if (mono == null)
		{
			return;
		}
		LImage target = mono as LImage;
		if (target == null)
		{
			return;
		}
		switch ((AttributeType)linkerType)
		{
		case AttributeType.spriteName:
			target.LoadSprite(value);
			break;
		case AttributeType.spriteNameByResource:
			target.LoadSprite(value, isAtlas: false);
			break;
		case AttributeType.materialName:
		{
			if (string.IsNullOrEmpty(value))
			{
				target.material = null;
				break;
			}
			target.matHandle.Release();
			string address = "Assets/ResourcesAssets/" + value + ".mat";
			assetOperation = AssetManager.Instance.LoadAssetAsync<Material>(address, EAssetOperationModule.UI, (AssetOperation operation) =>
			{
				if (target != null)
				{
					target.material = operation.GetAsset<Material>();
				}
				assetOperation.Dispose();
			}, AssetLoadPriority.GetPriority("UI_Page"));
			break;
		}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LImage lImage = mono as LImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.cullNoneSprite:
				lImage.cullNoneSprite = value;
				break;
			case AttributeType.preserveAspect:
				lImage.preserveAspect = value;
				break;
			case AttributeType.fillCenter:
				lImage.fillCenter = value;
				break;
			case AttributeType.fillClockwise:
				lImage.fillClockwise = value;
				break;
			case AttributeType.useSpriteMesh:
				lImage.useSpriteMesh = value;
				break;
			case AttributeType.maskable:
				lImage.maskable = value;
				break;
			case AttributeType.isMaskingGraphic:
				lImage.isMaskingGraphic = value;
				break;
			case AttributeType.raycastTarget:
				lImage.raycastTarget = value;
				break;
			case AttributeType.enabled:
				lImage.enabled = value;
				break;
			case AttributeType.desaturate:
				lImage.desaturate = value;
				break;
			}
		}
	}

	public override void SetSprite(Object mono, int linkerType, Sprite value)
	{
		base.SetSprite(mono, linkerType, value);
		if (!(mono == null))
		{
			LImage lImage = mono as LImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.sprite:
				lImage.sprite = value;
				break;
			case AttributeType.overrideSprite:
				lImage.overrideSprite = value;
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			LImage lImage = mono as LImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.fillAmount:
				lImage.fillAmount = value;
				break;
			case AttributeType.alphaHitTestMinimumThreshold:
				lImage.alphaHitTestMinimumThreshold = value;
				break;
			case AttributeType.pixelsPerUnitMultiplier:
				lImage.pixelsPerUnitMultiplier = value;
				break;
			case AttributeType.colorTransparent:
				lImage.color = new Color(lImage.color.r, lImage.color.g, lImage.color.b, value);
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LImage lImage = mono as LImage;
			if (linkerType == 100004)
			{
				lImage.fillOrigin = value;
			}
		}
	}

	public override void SetActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		base.SetActionBoolean(mono, linkerType, action);
		if (!(mono == null))
		{
			LImage lImage = mono as LImage;
			if (linkerType == 140101)
			{
				lImage.onCullStateChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		if (!(mono == null))
		{
			LImage lImage = mono as LImage;
			if (linkerType == 140101)
			{
				lImage.onCullStateChanged.RemoveListener(action);
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			LImage lImage = mono as LImage;
			if (linkerType == 170007)
			{
				lImage.color = value;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LImage).onCullStateChanged.RemoveAllListeners();
		}
	}

	public override void Dispose()
	{
		assetOperation.Dispose();
	}
}
