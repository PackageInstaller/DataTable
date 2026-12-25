using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class ActivityEntryUITaskBase : UITask
{
	protected CampTimeLinePlayer m_timeLinePlayer = new CampTimeLinePlayer();

	protected int m_entryId;

	protected ConfigDataActivitySceneEntryInfo m_entryCharInfo;

	protected ActivityEntrySceneControllerBase m_sceneCtrl;

	protected UnitySceneLayer m_unitySceneLayer;

	protected ActivityEntryUITaskBase(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		PlayBGM();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		PlayBGM();
		return base.OnResume(p1, p2);
	}

	protected virtual void PlayBGM()
	{
		if (m_entryCharInfo != null)
		{
			AudioPlayUtility.PlayBackGroundMusic(m_entryCharInfo.BGMusic);
		}
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.ActivityEntryBase);
		}
		base.OnStop();
	}

	public virtual void ShowScene(bool p1)
	{
		if (m_unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(p1);
			}
		}
		if (p1)
		{
			if (m_sceneCtrl != null)
			{
				m_sceneCtrl.RefreshActor();
			}
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		m_timeLinePlayer.Update(null);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void StartLoadStaticRes()
	{
		base.StartLoadStaticRes();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
	}

	protected override void OnLoadStaticResCompleted()
	{
		base.OnLoadStaticResCompleted();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void PostUpdateView()
	{
	}

	protected virtual void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_entryId = p1.GetStructParam<int>("EntryId");
			m_entryCharInfo = ConfigDataLoader.Instance.GetConfigDataActivitySceneEntryInfo(m_entryId);
		}
	}
}
