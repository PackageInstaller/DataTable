using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LRawImage", 12)]
public class LRawImage : RawImage, II18NTranslator, IUnbindable
{
	internal AssetHandle matHandle;

	internal AssetOperation assetOperation;

	private bool m_isTextureLoaded;

	[SerializeField]
	[Tooltip("垂直翻转")]
	private bool m_flipVertical;

	[SerializeField]
	[Tooltip("水平翻转")]
	private bool m_flipHorizontal;

	[SerializeField]
	[Tooltip("原始图片路径")]
	private string m_originalImagePath;

	[SerializeField]
	private bool m_CullNoneSprite = true;

	[NonSerialized]
	private static readonly VertexHelper s_VertexHelper = new VertexHelper();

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

	public string originalImagePath
	{
		get
		{
			return m_originalImagePath;
		}
		set
		{
			m_originalImagePath = value;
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

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		if (texture == null && m_CullNoneSprite)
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

	public virtual void LoadTexture(string texturePath)
	{
		m_isTextureLoaded = true;
		try
		{
			AssetOperation assetOperation = this.assetOperation;
			this.assetOperation = AssetManager.Instance.LoadAssetSync<Texture>(texturePath, EAssetOperationModule.UI);
			Texture asset = this.assetOperation.GetAsset<Texture>();
			texture = asset;
			assetOperation.Dispose();
		}
		catch
		{
		}
	}

	public virtual void LoadTextureAsync(string texturePath, Action<Texture> onComplete = null)
	{
		m_isTextureLoaded = true;
		AssetOperation oldassetOperation = assetOperation;
		assetOperation = AssetManager.Instance.LoadAssetAsync<Texture>(texturePath, EAssetOperationModule.UI, (AssetOperation operation) =>
		{
			try
			{
				Texture asset = operation.GetAsset<Texture>();
				texture = asset;
				oldassetOperation.Dispose();
				onComplete?.Invoke(asset);
			}
			catch
			{
				onComplete?.Invoke(null);
			}
		}, AssetLoadPriority.GetPriority("UI_Page"));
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

	protected override void OnDestroy()
	{
		base.OnDestroy();
		I18NManager.UnregisterI18NEvent(this);
		ClearBindings();
	}

	public void ClearBindings()
	{
		matHandle?.Release();
		assetOperation.Dispose();
	}

	public bool ShouldCheckRegion()
	{
		return false;
	}

	public object GetLanguageResource()
	{
		return texture;
	}

	public string GetResourcePath()
	{
		return m_originalImagePath;
	}

	public void SetResourcePath(string path)
	{
		originalImagePath = path;
		texture = null;
	}

	public void OnLanguageChange(I18NConst.ELanguage language)
	{
		string language2 = I18NConst.LanguageEnum2Tag.get_Item(language);
		UpdateLangTexture(language2);
	}

	public void UpdateLangTexture(string language = null)
	{
		if (!string.IsNullOrEmpty(m_originalImagePath))
		{
			if (string.IsNullOrEmpty(language))
			{
				language = I18NManager.CurLanguageTag;
			}
			LoadTexture(m_originalImagePath);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		I18NManager.RegisterI18NEvent(this);
		if (!string.IsNullOrEmpty(m_originalImagePath) && !m_isTextureLoaded)
		{
			UpdateLangTexture();
		}
	}
}
