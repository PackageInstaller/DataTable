using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LFrameAnimImage))]
public class LFrameAnimImageBinder : BinderBase
{
	public enum AttributeType
	{
		textureName = 10005,
		materialName = 20005,
		cullNoneSprite = 30003,
		uvRect = 40010,
		onCullStateChanged = 50101,
		maskable = 60003,
		isMaskingGraphic = 70003,
		color = 80007,
		raycastTarget = 90003,
		enabled = 100003,
		frameCountPerRow = 110004,
		frameCountPerCol = 120004,
		frameCount = 130004,
		frameAnimFps = 140006,
		frameAnimParamsComplete = 150003
	}

	private AssetOperation assetOperation;

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		if (!(mono == null))
		{
			LFrameAnimImage lFrameAnimImage = mono as LFrameAnimImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.frameCountPerRow:
				lFrameAnimImage.frameCountPerRow = value;
				break;
			case AttributeType.frameCountPerCol:
				lFrameAnimImage.frameCountPerCol = value;
				break;
			case AttributeType.frameCount:
				lFrameAnimImage.frameCount = value;
				break;
			}
		}
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		if (!(mono == null))
		{
			LFrameAnimImage lFrameAnimImage = mono as LFrameAnimImage;
			if (linkerType == 140006)
			{
				lFrameAnimImage.frameAnimFps = value;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		if (mono == null)
		{
			return;
		}
		LFrameAnimImage target = mono as LFrameAnimImage;
		switch ((AttributeType)linkerType)
		{
		case AttributeType.textureName:
			if (string.IsNullOrEmpty(value))
			{
				target.texture = null;
			}
			else
			{
				target.LoadTexture(value);
			}
			break;
		case AttributeType.materialName:
		{
			if (string.IsNullOrEmpty(value))
			{
				target.material = null;
				break;
			}
			string address = "Assets/ResourcesAssets/" + value + ".mat";
			_ = target.matHandle;
			assetOperation = AssetManager.Instance.LoadAssetAsync<Material>(address, EAssetOperationModule.UI, (AssetOperation operation) =>
			{
				if (target != null)
				{
					target.material = operation.GetAsset<Material>();
				}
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
			LFrameAnimImage lFrameAnimImage = mono as LFrameAnimImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.cullNoneSprite:
				lFrameAnimImage.cullNoneSprite = value;
				break;
			case AttributeType.maskable:
				lFrameAnimImage.maskable = value;
				break;
			case AttributeType.isMaskingGraphic:
				lFrameAnimImage.isMaskingGraphic = value;
				break;
			case AttributeType.raycastTarget:
				lFrameAnimImage.raycastTarget = value;
				break;
			case AttributeType.enabled:
				lFrameAnimImage.enabled = value;
				break;
			case AttributeType.frameAnimParamsComplete:
				lFrameAnimImage.frameAnimParamsComplete = value;
				break;
			}
		}
	}

	public override void SetRect(Object mono, int linkerType, Rect value)
	{
		base.SetRect(mono, linkerType, value);
		if (!(mono == null))
		{
			LFrameAnimImage lFrameAnimImage = mono as LFrameAnimImage;
			if (linkerType == 40010)
			{
				lFrameAnimImage.uvRect = value;
			}
		}
	}

	public override void SetActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		base.SetActionBoolean(mono, linkerType, action);
		if (!(mono == null))
		{
			LFrameAnimImage lFrameAnimImage = mono as LFrameAnimImage;
			if (linkerType == 50101)
			{
				lFrameAnimImage.onCullStateChanged.AddListener(action);
			}
		}
	}

	public override void RemoveActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		if (!(mono == null))
		{
			LRawImage lRawImage = mono as LRawImage;
			if (linkerType == 50101)
			{
				lRawImage.onCullStateChanged.RemoveListener(action);
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			LFrameAnimImage lFrameAnimImage = mono as LFrameAnimImage;
			if (linkerType == 80007)
			{
				lFrameAnimImage.color = value;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LFrameAnimImage).onCullStateChanged.RemoveAllListeners();
		}
	}

	public override void Dispose()
	{
		assetOperation.Dispose();
	}
}
