using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MusicGameUITask(string p1) : BaseMusicGameUITask(typeof(MusicGameUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MusicGameUILayer",
			m_layerResPath = ConstDefine.m_homeMusicGameUIPrefab,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MusicGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameUIController"),
			m_ctrlName = "MusicGameUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MusicGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameFireworksUIController"),
			m_ctrlName = "MusicGameFireworksUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MusicGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameSpineActorUIController"),
			m_ctrlName = "MusicGameSpineActorUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MusicGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGamePaperActorUIController"),
			m_ctrlName = "MusicGamePaperActorUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MusicGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MusicGameDebugUIController"),
			m_ctrlName = "MusicGameDebugUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(UIIntent p1, Action p2 = null)
	{
		string name = typeof(MusicGameUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is MusicGameUITask))
		{
			Debug.LogError($"start {name} error");
			return false;
		}
		return true;
	}

	public static bool CheckOpen(bool p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeMusicGame, p1))
		{
			BaseMusicGameUITask.Log("CheckFunctionGMTClose 'HomeMusicGame' is close", p2: true);
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeMusicGame, p1))
		{
			BaseMusicGameUITask.Log("CheckFunctionOpen 'HomeMusicGame' is not open", p2: true);
			return false;
		}
		return true;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: false);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: true);
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: true);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: false);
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
	}

	public override void Quit()
	{
		base.Quit();
	}

	public override GameFunctionType GetGameFunctionType()
	{
		return GameFunctionType.GameFunctionType_HomeMusicGame;
	}

	public override MissionType GetAchievementType()
	{
		return MissionType.MissionType_HomeMusicGame;
	}

	public override bool IsSongUnlock(int p1)
	{
		return MusicGameHelper.IsSongUnlock(p1);
	}

	public override string GetTitleText()
	{
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_MusicGameTitle2);
	}

	public override int GetEasySongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		return MusicGameHelper.GetEasySongHighestScore(p1, out p2);
	}

	public override int GetHardSongHighestScore(MusicalSongType p1, out ConfigDataMusicalSongInfo p2)
	{
		return MusicGameHelper.GetHardSongHighestScore(p1, out p2);
	}

	protected override bool CheckOnCardClick(SpringMusicCardController p1)
	{
		if (!CheckOpen(p1: true))
		{
			return false;
		}
		if (!IsSongUnlock(p1.m_songInfo.ID))
		{
			MusicGameHelper.ShowTip1();
			BaseMusicGameUITask.Log($"曲目ID'{p1.m_songInfo.ID}'还未解锁");
			return false;
		}
		return true;
	}

	public override List<ConfigDataMusicalSongInfo> GetAllSongInfosForShow()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo().Values.ToList();
	}

	public override void RefreshRedPoint()
	{
		bool p = MusicGameHelper.HasHomeMusicGameAchievementRedPoint();
		m_uiCtrl.m_achievementButtonRedPoint.SetActiveSafely(p);
	}

	public override void MarkRedPointsAsRead(List<int> p1)
	{
		MusicGameHelper.MarkHomeMusicGameUnlockAsRead(p1);
	}

	public override void HandleCompleteNetTask(MusicalEvaluateType p1)
	{
		HomeMusicGameCompleteNetTask homeMusicGameCompleteNetTask = new HomeMusicGameCompleteNetTask(new MusicGameSongPlayResult
		{
			SongId = m_curGameSong.ID,
			Score = m_scoreMgr.Score,
			BatterCount = m_scoreMgr.ComboSum,
			BlowCount = m_scoreMgr.HitSum,
			Evaluation = (int)p1
		});
		homeMusicGameCompleteNetTask.EventOnStop += (Task task) =>
		{
			HomeMusicGameCompleteNetTask homeMusicGameCompleteNetTask2 = task as HomeMusicGameCompleteNetTask;
			if (homeMusicGameCompleteNetTask2.IsNetworkError)
			{
				Debug.LogError("HomeMusicGameCompleteNetTask is null or IsNetworkError!");
				SwitchPanel(eMusicGamePanelType.SelectionPanel);
			}
			else
			{
				int result = homeMusicGameCompleteNetTask2.Result;
				Debug.Log("HomeMusicGameCompleteNetTask resultCode " + result);
				if (result == 0)
				{
					OpenResultUI(m_scoreMgr.Score, p1, homeMusicGameCompleteNetTask2.ResponseBagItems);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(result);
					SwitchPanel(eMusicGamePanelType.SelectionPanel);
				}
			}
		};
		homeMusicGameCompleteNetTask.Start();
	}

	public override void HandleGuideScript(GuideObjectBinder p1)
	{
	}
}
