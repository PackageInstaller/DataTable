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

public class MusicGameUITask(string _1) : BaseMusicGameUITask(typeof(MusicGameUITask).Name)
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

	public static bool StartTask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(MusicGameUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is MusicGameUITask))
		{
			Debug.LogError($"start {name} error");
			return false;
		}
		return true;
	}

	public static bool CheckOpen(bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeMusicGame, _1))
		{
			BaseMusicGameUITask.Log("CheckFunctionGMTClose 'HomeMusicGame' is close", _1: true);
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeMusicGame, _1))
		{
			BaseMusicGameUITask.Log("CheckFunctionOpen 'HomeMusicGame' is not open", _1: true);
			return false;
		}
		return true;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, _1: false);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, _1: true);
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, _1: true);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, _1: false);
		return base.OnResume(_1, _1);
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

	public override void OnCardSelect(SpringMusicCardController _1, bool _1)
	{
		base.OnCardSelect(_1, _1);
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

	public override bool IsSongUnlock(int _1)
	{
		return MusicGameHelper.IsSongUnlock(_1);
	}

	public override string GetTitleText()
	{
		return ConfigDataUtils._0024KGb(StringTableId.StringTableId_MusicGameTitle2);
	}

	public override int GetEasySongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1)
	{
		return MusicGameHelper.GetEasySongHighestScore(_1, out _1);
	}

	public override int GetHardSongHighestScore(MusicalSongType _1, out ConfigDataMusicalSongInfo _1)
	{
		return MusicGameHelper.GetHardSongHighestScore(_1, out _1);
	}

	protected override bool CheckOnCardClick(SpringMusicCardController _1)
	{
		if (!CheckOpen(_1: true))
		{
			return false;
		}
		if (!IsSongUnlock(_1.m_songInfo.ID))
		{
			MusicGameHelper.ShowTip1();
			BaseMusicGameUITask.Log($"曲目ID'{_1.m_songInfo.ID}'还未解锁");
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
		bool flag = MusicGameHelper.HasHomeMusicGameAchievementRedPoint();
		m_uiCtrl.m_achievementButtonRedPoint.SetActiveSafely(flag);
	}

	public override void MarkRedPointsAsRead(List<int> _1)
	{
		MusicGameHelper.MarkHomeMusicGameUnlockAsRead(_1);
	}

	public override void HandleCompleteNetTask(MusicalEvaluateType _1)
	{
		HomeMusicGameCompleteNetTask homeMusicGameCompleteNetTask = new HomeMusicGameCompleteNetTask(new MusicGameSongPlayResult
		{
			SongId = m_curGameSong.ID,
			Score = m_scoreMgr.Score,
			BatterCount = m_scoreMgr.ComboSum,
			BlowCount = m_scoreMgr.HitSum,
			Evaluation = (int)_1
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
					OpenResultUI(m_scoreMgr.Score, _1, homeMusicGameCompleteNetTask2.ResponseBagItems);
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

	public override void HandleGuideScript(GuideObjectBinder _1)
	{
	}
}
