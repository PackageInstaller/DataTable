using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class UIModuleAsyncImageBase : UIModule
{
	protected class ImageLoadContext
	{
		public int pendingCount;

		public int loadedImgCount;

		public bool isComplete;

		public bool isDestroyed;

		public int timeoutTimerId;

		public bool isSetupFinished;
	}

	protected ImageLoadContext m_imageLoadCtx;

	protected CanvasGroup m_canvasGroup;

	private Action m_onImageLoadComplete;

	protected virtual float ImageLoadTimeout => 3f;

	protected void InitAsyncImageLoad(CanvasGroup canvasGroup = null)
	{
		m_imageLoadCtx = new ImageLoadContext
		{
			pendingCount = 0,
			loadedImgCount = 0,
			isComplete = false,
			isDestroyed = false,
			timeoutTimerId = 0,
			isSetupFinished = false
		};
		if (canvasGroup != null)
		{
			m_canvasGroup = canvasGroup;
		}
		else if (gameObject != null)
		{
			m_canvasGroup = gameObject.GetComponent<CanvasGroup>();
			if (m_canvasGroup == null)
			{
				m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}
		}
		if (m_canvasGroup != null)
		{
			m_canvasGroup.alpha = 0f;
		}
	}

	protected bool ShowUIAfterImageLoad()
	{
		if (m_imageLoadCtx == null || m_imageLoadCtx.isDestroyed)
		{
			return false;
		}
		if (m_canvasGroup != null)
		{
			m_canvasGroup.alpha = 1f;
		}
		return true;
	}

	protected void LoadImageAsync(LImageBinderWrap<string> imageBinderWrap, string path, Action onSingleComplete = null)
	{
		if (m_imageLoadCtx == null || m_imageLoadCtx.isDestroyed)
		{
			return;
		}
		if (string.IsNullOrEmpty(path))
		{
			onSingleComplete?.Invoke();
			return;
		}
		if (imageBinderWrap.bindData.obj == null)
		{
			onSingleComplete?.Invoke();
			return;
		}
		m_imageLoadCtx.pendingCount++;
		LImage lImage = imageBinderWrap.bindData.obj as LImage;
		if (lImage != null)
		{
			lImage.LoadSprite(path, isAtlas: true, ELImageLoadType.ForceAsync, () =>
			{
				OnSingleImageLoaded(onSingleComplete);
			});
		}
		else
		{
			imageBinderWrap.Value = path;
			OnSingleImageLoaded(onSingleComplete);
		}
	}

	protected void LoadImageAsync(LImage lImage, string path, bool isAtlas = true, Action onSingleComplete = null)
	{
		if (m_imageLoadCtx == null || m_imageLoadCtx.isDestroyed)
		{
			return;
		}
		if (lImage == null || string.IsNullOrEmpty(path))
		{
			onSingleComplete?.Invoke();
			return;
		}
		m_imageLoadCtx.pendingCount++;
		lImage.LoadSprite(path, isAtlas, ELImageLoadType.ForceAsync, () =>
		{
			OnSingleImageLoaded(onSingleComplete);
		});
	}

	protected void LoadRawImageAsync(LRawImage lRawImage, string path, Action onSingleComplete = null)
	{
		if (m_imageLoadCtx == null || m_imageLoadCtx.isDestroyed)
		{
			return;
		}
		if (lRawImage == null || string.IsNullOrEmpty(path))
		{
			onSingleComplete?.Invoke();
			return;
		}
		m_imageLoadCtx.pendingCount++;
		lRawImage.LoadTextureAsync(path, (Texture t) =>
		{
			OnSingleImageLoaded(onSingleComplete);
		});
	}

	private void OnSingleImageLoaded(Action onSingleComplete)
	{
		if (m_imageLoadCtx != null && !m_imageLoadCtx.isDestroyed)
		{
			onSingleComplete?.Invoke();
			m_imageLoadCtx.loadedImgCount++;
			if (m_imageLoadCtx.isSetupFinished && m_imageLoadCtx.loadedImgCount >= m_imageLoadCtx.pendingCount && m_imageLoadCtx.pendingCount > 0 && !m_imageLoadCtx.isComplete)
			{
				CompleteImageLoad();
			}
		}
	}

	protected void FinishImageLoadSetup(Action onComplete, string moduleName = "")
	{
		if (m_imageLoadCtx == null || m_imageLoadCtx.isDestroyed)
		{
			onComplete?.Invoke();
			return;
		}
		m_imageLoadCtx.isSetupFinished = true;
		m_onImageLoadComplete = onComplete;
		if (m_imageLoadCtx.isComplete)
		{
			m_onImageLoadComplete?.Invoke();
		}
		else if (m_imageLoadCtx.loadedImgCount >= m_imageLoadCtx.pendingCount && m_imageLoadCtx.pendingCount > 0)
		{
			CompleteImageLoad();
		}
		else if (m_imageLoadCtx.pendingCount == 0)
		{
			CompleteImageLoad();
		}
		else
		{
			StartImageLoadTimeout(moduleName);
		}
	}

	private void CompleteImageLoad()
	{
		if (m_imageLoadCtx != null && !m_imageLoadCtx.isComplete && !m_imageLoadCtx.isDestroyed)
		{
			m_imageLoadCtx.isComplete = true;
			StopImageLoadTimeout();
			m_onImageLoadComplete?.Invoke();
		}
	}

	private void StartImageLoadTimeout(string moduleName)
	{
		if (m_imageLoadCtx == null || m_imageLoadCtx.isDestroyed)
		{
			return;
		}
		m_imageLoadCtx.timeoutTimerId = TimerMgr.instance.Once((float d) =>
		{
			if (m_imageLoadCtx != null && !m_imageLoadCtx.isComplete && !m_imageLoadCtx.isDestroyed)
			{
				CompleteImageLoad();
			}
		}, ImageLoadTimeout);
	}

	private void StopImageLoadTimeout()
	{
		if (m_imageLoadCtx != null && m_imageLoadCtx.timeoutTimerId != 0)
		{
			TimerMgr.instance.Stop(m_imageLoadCtx.timeoutTimerId);
			m_imageLoadCtx.timeoutTimerId = 0;
		}
	}

	protected void DestroyImageLoadContext()
	{
		StopImageLoadTimeout();
		if (m_imageLoadCtx != null)
		{
			m_imageLoadCtx.isDestroyed = true;
			m_imageLoadCtx = null;
		}
		m_canvasGroup = null;
		m_onImageLoadComplete = null;
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		DestroyImageLoadContext();
		base.OnClose();
	}
}
