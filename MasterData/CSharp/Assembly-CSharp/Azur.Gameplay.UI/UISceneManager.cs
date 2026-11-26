using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class UISceneManager : Singleton<UISceneManager>
{
	public enum ESceneVisibleState
	{
		None,
		Hidden,
		Visible
	}

	private static ESceneVisibleState m_mainSceneVisible = ESceneVisibleState.None;

	private static HashSet<string> m_sceneUIStack = new HashSet<string>();

	private static int s_visibleRefreshSuspendCount;

	private static bool s_visibleRefreshPending;

	private static UISceneFitConfig s_SceneFitConfig;

	public override void Initialize(Options options = null)
	{
		m_mainSceneVisible = ESceneVisibleState.None;
		m_sceneUIStack.Clear();
		s_visibleRefreshSuspendCount = 0;
		s_visibleRefreshPending = false;
	}

	public static void SuspendSceneVisibleRefresh()
	{
		s_visibleRefreshSuspendCount++;
	}

	public static void ResumeSceneVisibleRefresh()
	{
		if (s_visibleRefreshSuspendCount > 0)
		{
			s_visibleRefreshSuspendCount--;
		}
		if (s_visibleRefreshSuspendCount <= 0 && s_visibleRefreshPending)
		{
			s_visibleRefreshPending = false;
			SetSceneVisible((m_sceneUIStack.Count > 0) ? ESceneVisibleState.Hidden : ESceneVisibleState.Visible);
		}
	}

	public static void SetSceneVisible()
	{
		if (s_visibleRefreshSuspendCount > 0)
		{
			s_visibleRefreshPending = true;
			return;
		}
		ESceneVisibleState eSceneVisibleState = ((m_sceneUIStack.Count > 0) ? ESceneVisibleState.Hidden : ESceneVisibleState.Visible);
		if (!m_mainSceneVisible.Equals(eSceneVisibleState))
		{
			SetSceneVisible(eSceneVisibleState);
		}
	}

	public static void SetSceneVisible(ESceneVisibleState isVisible)
	{
		m_mainSceneVisible = isVisible;
		bool flag = isVisible.Equals(ESceneVisibleState.Visible);
		if (AzurWorld.visbleMgr != null)
		{
			SetSceneActive(flag);
		}
		if (AzurWorld.HomeMgr != null)
		{
			SetHomeRootActive(flag);
		}
		if (AzurWorld.HUDMgr != null)
		{
			AzurWorld.HUDMgr.SetAllVisible(flag);
		}
	}

	private static void SetHomeRootActive(bool isActive)
	{
		AzurWorld.HomeMgr.SetRootActive(isActive);
	}

	public static void SetSceneVisibleTag(bool isActive, string pageName)
	{
		if (isActive ? m_sceneUIStack.Add(pageName) : m_sceneUIStack.Remove(pageName))
		{
			MJLog.LogImportant("[SceneVisibility] UITag page={0}, active={1}, count={2}, cached={3}, frame={4}", pageName, isActive, m_sceneUIStack.Count, m_mainSceneVisible, Time.frameCount, ELogModule.World);
		}
	}

	public static void RefreshSceneVisibleAfterLoading()
	{
		MJLog.LogImportant("[SceneVisibility] SceneReady scene={0}, cached={1}, uiCount={2}, suspend={3}, frame={4}", WorldSceneManager.currrentSceneName, m_mainSceneVisible, m_sceneUIStack.Count, s_visibleRefreshSuspendCount, Time.frameCount, ELogModule.World);
		if (s_visibleRefreshSuspendCount > 0)
		{
			s_visibleRefreshPending = true;
		}
		else if (m_mainSceneVisible != ESceneVisibleState.None)
		{
			SetSceneVisible(m_mainSceneVisible);
		}
		AzurWorld.visbleMgr?.RefreshArtSceneVisibleAfterLoading();
	}

	public static bool GetSceneActive()
	{
		return m_mainSceneVisible != ESceneVisibleState.Hidden;
	}

	public static void SetSceneActive(bool isActive)
	{
		MJLog.LogImportant("[SceneVisibility] UIApply active={0}, cached={1}, uiCount={2}, frame={3}", isActive, m_mainSceneVisible, m_sceneUIStack.Count, Time.frameCount, ELogModule.World);
		m_mainSceneVisible = ((!isActive) ? ESceneVisibleState.Hidden : ESceneVisibleState.Visible);
		AzurWorld.Instance.SetAllNodeVisible(isActive);
		AzurWorld.visbleMgr.SetWeatherActive(isActive, VisibleConst.EWeatherHideReason.UIHide);
		AzurWorld.visbleMgr.UISetArtSceneVisible(isActive, bOpenPlantStreaming: true);
	}

	public static void SetSceneActiveForTimeline(bool isActive)
	{
		Transform transform = CommonUtil.FindTransformByName(LuaUtility.GetRootNode().transform, "[Prefabs]");
		if (!transform.IsNull())
		{
			transform.gameObject.SetActive(isActive);
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	private static (float minAspect, float horizontalShift) GetSceneFitParams(EUISceneType sceneType)
	{
		if (s_SceneFitConfig == null)
		{
			string address = "Program/UIConfig/UISceneFitConfig.asset";
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ScriptableObject>(address, EAssetOperationModule.UI);
			if (!assetOperation.Success)
			{
				return (minAspect: 1.7777778f, horizontalShift: 0f);
			}
			s_SceneFitConfig = assetOperation.GetAsset<ScriptableObject>() as UISceneFitConfig;
			assetOperation.Dispose();
		}
		if (s_SceneFitConfig != null)
		{
			return s_SceneFitConfig.GetEntryParams(sceneType);
		}
		return (minAspect: 1.7777778f, horizontalShift: 0f);
	}

	private static float GetCriticalAspect()
	{
		if (s_SceneFitConfig == null)
		{
			string address = "Program/UIConfig/UISceneFitConfig.asset";
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ScriptableObject>(address, EAssetOperationModule.UI);
			if (!assetOperation.Success)
			{
				return 1.3333334f;
			}
			s_SceneFitConfig = assetOperation.GetAsset<ScriptableObject>() as UISceneFitConfig;
			assetOperation.Dispose();
		}
		if (s_SceneFitConfig != null)
		{
			return s_SceneFitConfig.GetCriticalAspect();
		}
		return 1.3333334f;
	}

	public static void SetUISceneEntryType(EUISceneType sceneType)
	{
		float criticalAspect = GetCriticalAspect();
		if (!((float)Screen.width / (float)Screen.height >= criticalAspect))
		{
			var (aspect, shift) = GetSceneFitParams(sceneType);
			CameraManager.SetCameraFitForNarrowScreen(aspect, shift);
		}
	}
}
