using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class RedDotRenderer : IRedDotRenderer, IClass
{
	private GameObject renderGo;

	private RedDotRenderConfig config;

	private uint dotInstanceId;

	private bool isLoaded;

	private bool currentState;

	public string id { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Bind(RedDotRenderConfig config)
	{
		Release();
		this.config = config;
		if (config.IsExternalGameObject)
		{
			renderGo = config.externalGameObject;
			isLoaded = renderGo != null;
			if (isLoaded)
			{
				ApplyCustomSettings();
				ShowGameObject(currentState);
			}
		}
		else if (currentState)
		{
			LoadFromPath();
		}
	}

	public void RefreshState(bool state)
	{
		_ = currentState;
		currentState = state;
		if (state)
		{
			EnsureLoaded();
			ShowGameObject(show: true);
		}
		else if (isLoaded)
		{
			ShowGameObject(show: false);
		}
	}

	private void EnsureLoaded()
	{
		if (!isLoaded)
		{
			if (renderGo == null && !config.IsExternalGameObject && !string.IsNullOrEmpty(config.rootPath))
			{
				LoadFromPath();
			}
			else if (renderGo == null && !config.IsExternalGameObject && config.IsRedDotParentTran)
			{
				LoadFromByTran();
			}
		}
	}

	private void LoadFromByTran()
	{
		Transform tranRedDotParent = config.tranRedDotParent;
		LoadFrom(tranRedDotParent);
	}

	private void LoadFromPath()
	{
		if (!string.IsNullOrEmpty(config.rootPath))
		{
			Transform transform = UIManager.root.Find(config.rootPath);
			if (!transform)
			{
				MJLog.LogError("RedDotRenderer: LoadFromPath Failed, {0} is not exist!", config.rootPath);
			}
			else
			{
				LoadFrom(transform);
			}
		}
	}

	private void LoadFrom(Transform parent)
	{
		string empty = string.Empty;
		empty = (string.IsNullOrEmpty(config.customPrefabPath) ? RedDotDefine.GetPrefabPath(config.type) : config.customPrefabPath);
		renderGo = PrefabManager.Instance.Instantiate(empty, EAssetOperationModule.None, parent);
		dotInstanceId = renderGo.GetComponent<PrefabInstance>().instanceId;
		isLoaded = renderGo != null;
		if (isLoaded)
		{
			ApplyCustomSettings();
		}
	}

	private void ApplyCustomSettings()
	{
		if (isLoaded && !(renderGo == null))
		{
			if (renderGo.transform is RectTransform rectTrans)
			{
				ApplyPosition(rectTrans);
			}
			if (config.customScale != Vector3.one)
			{
				renderGo.transform.localScale = config.customScale;
			}
		}
	}

	private void ApplyPosition(RectTransform rectTrans)
	{
		switch (config.position)
		{
		case ERedDotPosition.TopRight:
			rectTrans.anchorMin = new Vector2(1f, 1f);
			rectTrans.anchorMax = new Vector2(1f, 1f);
			rectTrans.pivot = new Vector2(1f, 1f);
			rectTrans.anchoredPosition = config.customOffset;
			break;
		case ERedDotPosition.TopLeft:
			rectTrans.anchorMin = new Vector2(0f, 1f);
			rectTrans.anchorMax = new Vector2(0f, 1f);
			rectTrans.pivot = new Vector2(0f, 1f);
			rectTrans.anchoredPosition = config.customOffset;
			break;
		case ERedDotPosition.BottomRight:
			rectTrans.anchorMin = new Vector2(1f, 0f);
			rectTrans.anchorMax = new Vector2(1f, 0f);
			rectTrans.pivot = new Vector2(1f, 0f);
			rectTrans.anchoredPosition = config.customOffset;
			break;
		case ERedDotPosition.BottomLeft:
			rectTrans.anchorMin = new Vector2(0f, 0f);
			rectTrans.anchorMax = new Vector2(0f, 0f);
			rectTrans.pivot = new Vector2(0f, 0f);
			rectTrans.anchoredPosition = config.customOffset;
			break;
		case ERedDotPosition.Center:
			rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
			rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
			rectTrans.pivot = new Vector2(0.5f, 0.5f);
			rectTrans.anchoredPosition = config.customOffset;
			break;
		case ERedDotPosition.Custom:
			rectTrans.anchoredPosition += config.customOffset;
			break;
		}
	}

	private void ShowGameObject(bool show)
	{
		renderGo?.ActiveTrans(show);
	}

	public void Release()
	{
		if (dotInstanceId != 0)
		{
			PrefabManager.Instance.Destroy(dotInstanceId);
			dotInstanceId = 0u;
		}
		renderGo = null;
		isLoaded = false;
	}

	public void OnReset()
	{
		id = string.Empty;
		Release();
		config = default;
		currentState = false;
	}

	public GameObject GetRenderGO()
	{
		return renderGo;
	}
}
