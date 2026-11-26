using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Events;
using YooAsset;

namespace Lens.Framework.UI;

[Binder(typeof(LRawImage))]
public class LRawImageBinder : BinderBase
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
		enabled = 100003
	}

	private AssetOperation assetOperation;

	public override void SetString(Object mono, int linkerType, string value)
	{
		if (mono == null)
		{
			return;
		}
		LRawImage target = mono as LRawImage;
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
			AssetHandle oldMatHandle = target.matHandle;
			assetOperation = AssetManager.Instance.LoadAssetAsync<Material>(address, EAssetOperationModule.UI, (AssetOperation operation) =>
			{
				if (target != null)
				{
					target.material = operation.GetAsset<Material>();
				}
				oldMatHandle.Dispose();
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
			LRawImage lRawImage = mono as LRawImage;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.cullNoneSprite:
				lRawImage.cullNoneSprite = value;
				break;
			case AttributeType.maskable:
				lRawImage.maskable = value;
				break;
			case AttributeType.isMaskingGraphic:
				lRawImage.isMaskingGraphic = value;
				break;
			case AttributeType.raycastTarget:
				lRawImage.raycastTarget = value;
				break;
			case AttributeType.enabled:
				lRawImage.enabled = value;
				break;
			}
		}
	}

	public override void SetRect(Object mono, int linkerType, Rect value)
	{
		base.SetRect(mono, linkerType, value);
		if (!(mono == null))
		{
			LRawImage lRawImage = mono as LRawImage;
			if (linkerType == 40010)
			{
				lRawImage.uvRect = value;
			}
		}
	}

	public override void SetActionBoolean(Object mono, int linkerType, UnityAction<bool> action)
	{
		base.SetActionBoolean(mono, linkerType, action);
		if (!(mono == null))
		{
			LRawImage lRawImage = mono as LRawImage;
			if (linkerType == 50101)
			{
				lRawImage.onCullStateChanged.AddListener(action);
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
			LRawImage lRawImage = mono as LRawImage;
			if (linkerType == 80007)
			{
				lRawImage.color = value;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			(mono as LRawImage).onCullStateChanged.RemoveAllListeners();
		}
	}

	public override void Dispose()
	{
		assetOperation.Dispose();
	}
}
