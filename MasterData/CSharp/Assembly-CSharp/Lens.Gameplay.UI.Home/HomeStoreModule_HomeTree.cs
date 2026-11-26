using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_HomeTree : HomeStoreModuleBase
{
	private HomeTreeData m_HomeTreeData;

	private readonly HashSet<int> m_UpgradeAudioTimerIds = new HashSet<int>();

	public override void OnInit()
	{
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
		if (data.tree == null || data.tree.stage == 0)
		{
			return;
		}
		if (m_HomeTreeData == null)
		{
			m_HomeTreeData = new HomeTreeData();
		}
		int stage = m_HomeTreeData.Stage;
		m_HomeTreeData.Populate(data.tree);
		int stage2 = m_HomeTreeData.Stage;
		if (stage != stage2)
		{
			if (m_HomeTreeData.IsShowEffect)
			{
				PlayUpgradeAudio(stage2);
			}
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeLandTreeStateChange);
		}
	}

	public override void OnClear()
	{
		foreach (int upgradeAudioTimerId in m_UpgradeAudioTimerIds)
		{
			TimerMgr.instance.Stop(upgradeAudioTimerId);
		}
		m_UpgradeAudioTimerIds.Clear();
	}

	private void PlayUpgradeAudio(int stage)
	{
		string eventName = StringTool.Format("Play_SFX_System_UI_LandscapeTree_Upgrade_0{0}", stage - 1);
		float num = Mathf.Max(0f, TDGameTable.GetDataByDefaultFloat("HOME_LANDSCAPE_TREE_SHOW_TIME", 0f));
		if (num <= 0f)
		{
			AudioManager.Play(eventName);
			return;
		}
		int timerId = 0;
		timerId = TimerMgr.instance.Once((float _) =>
		{
			m_UpgradeAudioTimerIds.Remove(timerId);
			AudioManager.Play(eventName);
		}, num, "HomeTreeUpgradeAudio");
		m_UpgradeAudioTimerIds.Add(timerId);
	}

	public HomeTreeData OnGetLandTreeStage()
	{
		return m_HomeTreeData;
	}
}
