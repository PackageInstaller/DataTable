using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI.Utility;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LMaskImage : Image, IUnbindable
{
	[SerializeField]
	public float alphaThreshold = 0.5f;

	internal AssetOperation spriteHandle;

	internal AssetOperation spriteAtlasHandle;

	internal AssetOperation matHandle;

	internal AssetOperation assetOperation;

	private static Material s_desaturateMaterial;

	private Sprite activeSprite;

	[SerializeField]
	private string m_spriteName;

	[SerializeField]
	[Tooltip("垂直翻转")]
	private bool m_flipVertical;

	[SerializeField]
	[Tooltip("水平翻转")]
	private bool m_flipHorizontal;

	[SerializeField]
	[Tooltip("自动NativeSize")]
	private bool m_autoNativeSize;

	[SerializeField]
	[Tooltip("运行时优化掉为精灵为空的图片")]
	private bool m_CullNoneSprite;

	[SerializeField]
	[Tooltip("去色")]
	private bool m_desaturate;

	[SerializeField]
	[Tooltip("异步加载")]
	private bool m_isAsync;

	[SerializeField]
	[Tooltip("默认图片视为占位图")]
	private bool m_defaultIsPlaceholder;

	[NonSerialized]
	private static readonly VertexHelper s_VertexHelper;

	private static readonly List<SpriteAtlas> s_LoadedSpriteAtlas;

	public string spriteName
	{
		get
		{
			return m_spriteName;
		}
		set
		{
			m_spriteName = value;
		}
	}

	public bool flipVertical
	{
		get
		{
			return m_flipVertical;
		}
		set
		{
			m_flipVertical = value;
		}
	}

	public bool flipHorizontal
	{
		get
		{
			return m_flipHorizontal;
		}
		set
		{
			m_flipHorizontal = value;
		}
	}

	public bool autoNativeSize
	{
		get
		{
			return m_autoNativeSize;
		}
		set
		{
			m_autoNativeSize = value;
			if (value)
			{
				SetNativeSize();
			}
		}
	}

	public bool cullNoneSprite
	{
		get
		{
			return m_CullNoneSprite;
		}
		set
		{
			m_CullNoneSprite = value;
		}
	}

	public bool desaturate
	{
		get
		{
			return m_desaturate;
		}
		set
		{
			m_desaturate = value;
			OnSetDesaturate();
		}
	}

	static LMaskImage()
	{
		s_VertexHelper = new VertexHelper();
		s_LoadedSpriteAtlas = new List<SpriteAtlas>();
		SpriteAtlasManager.atlasRegistered -= RebuildImage;
		SpriteAtlasManager.atlasRegistered += RebuildImage;
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		if (CullNoneSprite() || !spriteIsReady(overrideSprite))
		{
			toFill.Clear();
		}
		else
		{
			base.OnPopulateMesh(toFill);
		}
	}

	protected override void UpdateGeometry()
	{
		if (m_flipHorizontal || m_flipVertical)
		{
			if (useLegacyMeshGeneration)
			{
				DoLegacyMeshGeneration();
			}
			else
			{
				DoMeshGeneration();
			}
		}
		else
		{
			base.UpdateGeometry();
		}
	}

	private new void Awake()
	{
		Image component = GetComponent<Image>();
		if (component != null)
		{
			activeSprite = component.sprite;
		}
	}

	private void DoMeshGeneration()
	{
		if (rectTransform != null && rectTransform.rect.width >= 0f && rectTransform.rect.height >= 0f)
		{
			OnPopulateMesh(s_VertexHelper);
		}
		else
		{
			s_VertexHelper.Clear();
		}
		List<Component> list = ListPool2<Component>.Get();
		GetComponents(typeof(IMeshModifier), list);
		for (int i = 0; i < list.Count; i++)
		{
			((IMeshModifier)list.get_Item(i)).ModifyMesh(s_VertexHelper);
		}
		ListPool2<Component>.Release(list);
		s_VertexHelper.FillMesh(Graphic.workerMesh);
		ImageFlipUVUtility.CorrectMeshFlippedUV(Graphic.workerMesh, m_flipVertical, m_flipHorizontal);
		canvasRenderer.SetMesh(Graphic.workerMesh);
	}

	private void DoLegacyMeshGeneration()
	{
		if (rectTransform != null && rectTransform.rect.width >= 0f && rectTransform.rect.height >= 0f)
		{
			OnPopulateMesh(Graphic.workerMesh);
		}
		else
		{
			Graphic.workerMesh.Clear();
		}
		List<Component> list = ListPool2<Component>.Get();
		GetComponents(typeof(IMeshModifier), list);
		for (int i = 0; i < list.Count; i++)
		{
			((IMeshModifier)list.get_Item(i)).ModifyMesh(Graphic.workerMesh);
		}
		ListPool2<Component>.Release(list);
		ImageFlipUVUtility.CorrectMeshFlippedUV(Graphic.workerMesh, m_flipVertical, m_flipHorizontal);
		canvasRenderer.SetMesh(Graphic.workerMesh);
	}

	private bool CullNoneSprite()
	{
		if (overrideSprite == null)
		{
			return m_CullNoneSprite;
		}
		return false;
	}

	private static void RebuildImage(SpriteAtlas spriteAtlas)
	{
		if (!s_LoadedSpriteAtlas.Contains(spriteAtlas))
		{
			s_LoadedSpriteAtlas.Add(spriteAtlas);
		}
	}

	private static bool spriteIsReady(Sprite sprite)
	{
		if (sprite == null)
		{
			return true;
		}
		if (sprite.texture != null)
		{
			return true;
		}
		for (int num = s_LoadedSpriteAtlas.Count - 1; num >= 0; num--)
		{
			SpriteAtlas spriteAtlas = s_LoadedSpriteAtlas.get_Item(num);
			if (spriteAtlas != null)
			{
				if (spriteAtlas.CanBindTo(sprite))
				{
					return true;
				}
			}
			else
			{
				s_LoadedSpriteAtlas.RemoveAt(num);
			}
		}
		return false;
	}

	public void LoadSprite(string spritePath, bool isSpriteAtlas = true)
	{
		LoadSpriteAsync(spritePath, isSpriteAtlas).Forget();
	}

	private async UniTask LoadSpriteAsync(string spritePath, bool isSpriteAtlas)
	{
		if (string.IsNullOrEmpty(spritePath))
		{
			InternalSetSprite(null);
			ClearBindings();
			return;
		}
		if (isSpriteAtlas)
		{
			spriteHandle.Dispose();
			int num = spritePath.LastIndexOf("/");
			int num2 = spritePath.LastIndexOf("/", num - 1);
			string text = spritePath.Substring(num2 + 1, num - num2 - 1);
			string address = "UI/Atlas/" + text + ".spriteatlas";
			AssetOperation oldHandle = spriteAtlasHandle;
			SpriteAtlas asset;
			if (m_isAsync)
			{
				AssetOperation newHandle = (spriteAtlasHandle = AssetManager.Instance.LoadAssetAsync<SpriteAtlas>(address, EAssetOperationModule.UI, null, AssetLoadPriority.GetPriority("UI_Page")));
				await newHandle.Task;
				asset = newHandle.GetAsset<SpriteAtlas>();
				oldHandle.Dispose();
				if (!newHandle.Equals(spriteAtlasHandle))
				{
					return;
				}
			}
			else
			{
				assetOperation = AssetManager.Instance.LoadAssetSync<SpriteAtlas>(address, EAssetOperationModule.UI);
				asset = assetOperation.GetAsset<SpriteAtlas>();
				oldHandle.Dispose();
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(spritePath);
			InternalSetSprite(asset.GetSprite(fileNameWithoutExtension));
		}
		else
		{
			spriteAtlasHandle.Dispose();
			AssetOperation oldHandle = spriteHandle;
			Sprite asset2;
			if (m_isAsync)
			{
				AssetOperation newHandle = (spriteHandle = AssetManager.Instance.LoadAssetAsync<Sprite>(spritePath, EAssetOperationModule.UI, null, AssetLoadPriority.GetPriority("UI_Page")));
				await newHandle.Task;
				asset2 = newHandle.GetAsset<Sprite>();
				oldHandle.Dispose();
				if (!newHandle.Equals(spriteHandle))
				{
					return;
				}
			}
			else
			{
				assetOperation = AssetManager.Instance.LoadAssetSync<Sprite>(spritePath, EAssetOperationModule.UI);
				asset2 = assetOperation.GetAsset<Sprite>();
				oldHandle.Dispose();
			}
			activeSprite = asset2;
			InternalSetSprite(asset2);
		}
		if (m_autoNativeSize)
		{
			SetNativeSize();
		}
	}

	private void InternalSetSprite(Sprite sp)
	{
		if (m_defaultIsPlaceholder)
		{
			overrideSprite = sp;
		}
		else
		{
			sprite = sp;
		}
	}

	public void OnSetDesaturate()
	{
		if (m_desaturate)
		{
			if (!s_desaturateMaterial)
			{
				s_desaturateMaterial = Resources.Load<Material>("UI-Desaturate");
			}
			material = s_desaturateMaterial;
		}
		else
		{
			material = null;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ClearBindings();
	}

	public void ClearBindings()
	{
		spriteHandle.Dispose();
		matHandle.Dispose();
		spriteAtlasHandle.Dispose();
		assetOperation.Dispose();
	}

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		if (alphaThreshold <= 0f)
		{
			return true;
		}
		if (alphaThreshold > 1f)
		{
			return false;
		}
		if (activeSprite == null)
		{
			return false;
		}
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var localPoint))
		{
			return false;
		}
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		localPoint.x += rectTransform.pivot.x * pixelAdjustedRect.width;
		localPoint.y += rectTransform.pivot.y * pixelAdjustedRect.height;
		localPoint = MapCoordinate(localPoint, pixelAdjustedRect);
		Rect textureRect = activeSprite.textureRect;
		float u = (textureRect.x + localPoint.x) / (float)activeSprite.texture.width;
		float v = (textureRect.y + localPoint.y) / (float)activeSprite.texture.height;
		float r = activeSprite.texture.GetPixelBilinear(u, v).r;
		float g = activeSprite.texture.GetPixelBilinear(u, v).g;
		float b = activeSprite.texture.GetPixelBilinear(u, v).b;
		if (r >= alphaThreshold && b >= alphaThreshold && g >= alphaThreshold)
		{
			return true;
		}
		return false;
	}

	private Vector2 MapCoordinate(Vector2 local, Rect rect)
	{
		Rect rect2 = activeSprite.rect;
		return new Vector2(local.x * rect2.width / rect.width, local.y * rect2.height / rect.height);
	}

	private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect)
	{
		Rect rect = rectTransform.rect;
		for (int i = 0; i <= 1; i++)
		{
			if (rect.size.get_Item(i) != 0f)
			{
				float num = adjustedRect.size.get_Item(i) / rect.size.get_Item(i);
				border.get_Item(i) *= num;
				border.get_Item(i + 2) *= num;
			}
			float num2 = border.get_Item(i) + border.get_Item(i + 2);
			if (adjustedRect.size.get_Item(i) < num2 && num2 != 0f)
			{
				float num = adjustedRect.size.get_Item(i) / num2;
				border.get_Item(i) *= num;
				border.get_Item(i + 2) *= num;
			}
		}
		return border;
	}
}
