using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.UI;

public class CameraMiddleware : IMiddleware
{
	private HashSet<string> m_sceneUICameraFitForNarrowScreenHashSet = new HashSet<string>();

	private HashSet<string> m_sceneUIHashSet = new HashSet<string>();

	private HashSet<string> m_sceneEntryPageNameHashSet = new HashSet<string> { "pagePamiMailbox", "pagePetFinishDuel", "pageShop", "pageEntrustShop" };

	private HashSet<string> m_sceneUIPageNameNoFitForNarrowScreenHashSet = new HashSet<string> { "PageRaisingScenarioMain", "PageRaisingScenarioMain_Qiandai" };

	public void Initialize()
	{
		ConfigSection config = UIManager.pageConfigMap.GetUIConfigData().config;
		Camera uiCamera = CameraManager.uiCamera;
		uiCamera.clearFlags = CameraClearFlags.Depth;
		uiCamera.depth = 1f;
		Object.DontDestroyOnLoad(uiCamera.gameObject);
		uiCamera.orthographic = config.orthographic;
		uiCamera.cullingMask = config.cullingMask;
		uiCamera.fieldOfView = config.fieldOfView;
		uiCamera.orthographicSize = config.orthographicSize;
		if (!uiCamera.orthographic)
		{
			uiCamera.farClipPlane = 5000f;
			uiCamera.nearClipPlane = 0.01f;
		}
		if (uiCamera.TryGetComponent<UniversalAdditionalCameraData>(out var component))
		{
			LayerMask volumeLayerMask = component.volumeLayerMask;
			volumeLayerMask.value = config.volumeMask;
			component.volumeLayerMask = volumeLayerMask;
		}
	}

	public void OnPreTrigger(EUIStatus eve, Page p)
	{
		switch (eve)
		{
		case EUIStatus.ReqOpen:
		case EUIStatus.Showed:
			RefreshSceneVisableTag(eve, p);
			break;
		case EUIStatus.Closed:
		case EUIStatus.Hide:
			RefreshSceneVisableTag(eve, p);
			break;
		case EUIStatus.ReqClose:
		case EUIStatus.PreOpen:
		case EUIStatus.Opened:
			break;
		}
	}

	public void OnPostTrigger(EUIStatus eve, Page p)
	{
		switch (eve)
		{
		case EUIStatus.PreOpen:
			RefreshWorldState(eve, p);
			break;
		case EUIStatus.Showed:
			RefreshWorldState(eve, p);
			RefreshFullScreenUIHashSet(eve, p);
			break;
		case EUIStatus.Hide:
			RefreshWorldState(eve, p);
			RefreshFullScreenUIHashSet(eve, p);
			break;
		case EUIStatus.Opened:
		case EUIStatus.Closed:
			break;
		}
	}

	private void RefreshSceneVisableTag(EUIStatus e, Page p)
	{
		PageConfig config = p.config;
		if (!m_sceneUIPageNameNoFitForNarrowScreenHashSet.Contains(p.name) && (config.displayMode == EUIDisplay.SceneUI || m_sceneEntryPageNameHashSet.Contains(p.name)))
		{
			bool flag = false;
			switch (e)
			{
			case EUIStatus.ReqOpen:
			case EUIStatus.Showed:
				flag = m_sceneUICameraFitForNarrowScreenHashSet.Add(p.name);
				break;
			case EUIStatus.Closed:
			case EUIStatus.Hide:
				flag = m_sceneUICameraFitForNarrowScreenHashSet.Remove(p.name);
				break;
			}
			if (flag)
			{
				bool enable = m_sceneUICameraFitForNarrowScreenHashSet.Count > 0;
				CameraManager.SetCameraFitFOrNarrowScreen(CameraFitReason.UI, enable);
			}
		}
		if (config.group == EUIGroup.Stack && (config.displayMode == EUIDisplay.SceneUI || config.displayMode == EUIDisplay.Normal))
		{
			switch (e)
			{
			case EUIStatus.ReqOpen:
			case EUIStatus.Showed:
				UISceneManager.SetSceneVisibleTag(isActive: true, p.name);
				break;
			case EUIStatus.Closed:
			case EUIStatus.Hide:
				UISceneManager.SetSceneVisibleTag(isActive: false, p.name);
				break;
			}
		}
	}

	private void RefreshWorldState(EUIStatus e, Page p)
	{
		if (p.config.group == EUIGroup.Stack && RefreshSceneUIHashSet(e, p))
		{
			bool flag = m_sceneUIHashSet.Count == 0;
			SceneEffectHelper.ShowSceneBlackEffect(flag, SceneEffectHelper.SceneBlackEffectHideReason.SceneUI);
			HideBreakEffectArgs hideBreakEffectArgs = ClassManager.Get<HideBreakEffectArgs>();
			hideBreakEffectArgs.hideBerak = !flag;
			DriveManager.DispatchDrive(EExternalDrive.HideBreakEffect, hideBreakEffectArgs);
			ClassManager.Free(hideBreakEffectArgs);
		}
	}

	public void RefreshFullScreenUIHashSet(EUIStatus e, Page p)
	{
		PageConfig config = p.config;
		if (config.group == EUIGroup.Stack && config.displayMode == EUIDisplay.Normal)
		{
			UISceneManager.SetSceneVisible();
		}
	}

	public bool RefreshSceneUIHashSet(EUIStatus e, Page p)
	{
		bool result = false;
		if (p.config.displayMode == EUIDisplay.SceneUI)
		{
			switch (e)
			{
			case EUIStatus.PreOpen:
			case EUIStatus.Showed:
				result = m_sceneUIHashSet.Add(p.name);
				break;
			case EUIStatus.Hide:
				result = m_sceneUIHashSet.Remove(p.name);
				break;
			}
		}
		return result;
	}
}
