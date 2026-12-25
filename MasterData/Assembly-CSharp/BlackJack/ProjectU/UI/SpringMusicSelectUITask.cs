using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SpringMusicSelectUITask(string p1) : BaseMusicGameUITask(typeof(SpringMusicSelectUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SpringMusicSelectUILayer",
			m_layerResPath = ConstDefine.m_springMusicSelectUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SpringMusicSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameUIController"),
			m_ctrlName = "MusicGameUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SpringMusicSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameFireworksUIController"),
			m_ctrlName = "MusicGameFireworksUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SpringMusicSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameSpineActorUIController"),
			m_ctrlName = "MusicGameSpineActorUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SpringMusicSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGamePaperActorUIController"),
			m_ctrlName = "MusicGamePaperActorUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SpringMusicSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameDebugUIController"),
			m_ctrlName = "MusicGameDebugUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(UIIntent p1, Action p2 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SpringLionDance))
		{
			Debug.Log("“狮舞醒春”功能已被GMT锁住");
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SpringFestivalLionDance))
		{
			Debug.Log("“狮舞醒春”功能不满足条件");
			return false;
		}
		if (!FestivalUtility.CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance))
		{
			Debug.Log("“狮舞醒春”活动未开启");
			return false;
		}
		string name = typeof(SpringMusicSelectUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is SpringMusicSelectUITask))
		{
			Debug.LogError($"start {name} error");
			return false;
		}
		return true;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		base.UpdateView();
	}

	protected override void OnTick()
	{
		base.OnTick();
	}

	protected override void OnDevKeyUp()
	{
		base.OnDevKeyUp();
	}

	public override void OnCardSelect(SpringMusicCardController p1, bool p2)
	{
		base.OnCardSelect(p1, p2);
		ConfigDataMusicalSongInfo songInfo = p1.m_songInfo;
		if (p2)
		{
			string text = string.Empty;
			ILBSpringFestivalLionDanceOperationalActivityBase lionDanceActivity = SpringMusicDataHelper.GetLionDanceActivity();
			if (lionDanceActivity != null)
			{
				text = MusicGameUIUtils.GetSongUnlockTimeFormatText(lionDanceActivity._0024BKe(songInfo.ID));
			}
			m_uiCtrl.m_txtTopUnlockTime.text = text;
		}
	}

	public override void Quit()
	{
		base.Quit();
		Singleton<EventManager>.Instance._0024bOb(EventID.SpringFestival_RedPointUpdate);
	}

	public override GameFunctionType GetGameFunctionType()
	{
		return GameFunctionType.GameFunctionType_SpringFestivalLionDance;
	}

	public override MissionType GetAchievementType()
	{
		return MissionType.MissionType_SpringFestivalLionDance;
	}

	public override string GetTitleText()
	{
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_MusicGameTitle1);
	}

	public override bool IsSongUnlock(int p1)
	{
		return SpringMusicDataHelper.IsUnlockSong(p1);
	}

	public override int GetEasySongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		return SpringMusicDataHelper.GetEasySongHighestScore(p1, out p2);
	}

	public override int GetHardSongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		return SpringMusicDataHelper.GetHardSongHighestScore(p1, out p2);
	}

	protected override bool CheckOnCardClick(SpringMusicCardController p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SpringLionDance))
		{
			Debug.Log("“狮舞醒春”功能已被GMT锁住");
			return false;
		}
		ILBSpringFestivalLionDanceOperationalActivityBase lionDanceActivity = SpringMusicDataHelper.GetLionDanceActivity();
		if (!SpringMusicDataHelper.IsLionDanceActivityInTimeRange(lionDanceActivity))
		{
			Debug.Log("“狮舞醒春”活动未开启，无法进入");
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			return false;
		}
		if (!SpringMusicDataHelper.IsUnlockSong(p1.m_songInfo.ID) || !p1.m_isUnlock)
		{
			string text = string.Empty;
			if (lionDanceActivity != null)
			{
				text = MusicGameUIUtils.GetSongUnlockTimeFormatText(lionDanceActivity._0024BKe(p1.m_songInfo.ID));
				TipWindowUITask.ShowTipWindow(text);
			}
			BaseMusicGameUITask.Log($"曲目ID'{p1.m_songInfo.ID}'还未解锁 {text}");
			return false;
		}
		return true;
	}

	public override List<ConfigDataMusicalSongInfo> GetAllSongInfosForShow()
	{
		return SpringMusicDataHelper.GetAllSongInfos();
	}

	public override void RefreshRedPoint()
	{
		bool flag = SpringMusicDataHelper.HasLionDanceAchievementRedPoint();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_LIONDANCE_ACHIEVEMENT, flag ? 1 : 0);
	}

	public override void MarkRedPointsAsRead(List<int> p1)
	{
		SpringMusicDataHelper.MarkUnlockSongAsRead(p1);
	}

	public override void HandleCompleteNetTask(MusicalEvaluateType p1)
	{
		SpringMusicCompleteNetTask springMusicCompleteNetTask = new SpringMusicCompleteNetTask(m_curGameSong.ID, m_scoreMgr.Score, m_scoreMgr.ComboSum, m_scoreMgr.HitSum, p1);
		springMusicCompleteNetTask.EventOnStop += (Task task) =>
		{
			SpringMusicCompleteNetTask springMusicCompleteNetTask2 = task as SpringMusicCompleteNetTask;
			if (springMusicCompleteNetTask2.IsNetworkError)
			{
				Debug.LogError("SpringMusicCompleteNetTask is null or IsNetworkError!");
				SwitchPanel(eMusicGamePanelType.SelectionPanel);
			}
			else
			{
				int result = springMusicCompleteNetTask2.Result;
				Debug.Log("SpringMusicCompleteNetTask resultCode " + result);
				if (result == 0)
				{
					OpenResultUI(m_scoreMgr.Score, p1, springMusicCompleteNetTask2.ResponseBagItems);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(result);
					SwitchPanel(eMusicGamePanelType.SelectionPanel);
				}
			}
		};
		springMusicCompleteNetTask.Start();
	}

	public override void HandleGuideScript(GuideObjectBinder p1)
	{
	}
}
