using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TravelBookOpenUITask(string _1) : UITask(typeof(TravelBookOpenUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelBookOpenUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeTravelBookOpenUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelBookOpenUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelBookOpenUIController"),
			m_ctrlName = "TravelBookOpenUIController"
		}
	};

	private TravelBookOpenUIController m_uiCtrl;

	private TravelBookOpenUIParam m_data;

	private TravelHomeBuilding m_travelBuilding;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(TravelBookOpenUIParam _1)
	{
		string name = typeof(TravelBookOpenUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is TravelBookOpenUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1)
	{
		Debug.Log($"[TravelBookOpenUITask] {_1}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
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
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as TravelBookOpenUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnReward", OnFullCollectionRewardButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshViews();
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		Quit();
	}

	private void OnFullCollectionRewardButtonClick(UIControllerBase _1)
	{
		HomeTravelNoteFullCollectionRewardNetTask homeTravelNoteFullCollectionRewardNetTask = new HomeTravelNoteFullCollectionRewardNetTask(m_data.BookVO.ID);
		homeTravelNoteFullCollectionRewardNetTask.EventOnStop += (Task task) =>
		{
			HomeTravelNoteFullCollectionRewardNetTask homeTravelNoteFullCollectionRewardNetTask2 = task as HomeTravelNoteFullCollectionRewardNetTask;
			if (homeTravelNoteFullCollectionRewardNetTask2.IsNetworkError)
			{
				Log("HomeTravelNoteFullCollectionRewardNetTask IsNetworkError!");
			}
			else
			{
				int result = homeTravelNoteFullCollectionRewardNetTask2.Result;
				switch (result)
				{
				case 0:
					ShowRewardUITask.StartUITask(homeTravelNoteFullCollectionRewardNetTask2.RespBagItems);
					UpdateView();
					Singleton<EventManager>.Instance._0024RNb(EventID.HomeTravel_RefreshRedPoint);
					break;
				default:
					CommonUtility.ShowErrorCodeStringInfo(result);
					break;
				case 10849:
					break;
				}
			}
		};
		homeTravelNoteFullCollectionRewardNetTask.Start();
	}

	private void OnAchievementRewardButtonClick(UIControllerBase _1)
	{
		ConfigDataHomeTravelAchievementInfo achievementVO = (_1 as TravelBookAchievementCard).m_achievementVO;
		if (m_playerContext.GamePlayer._0024RwD(achievementVO.ID, out var _2))
		{
			HomeTravelAchievementRewardNetTask homeTravelAchievementRewardNetTask = new HomeTravelAchievementRewardNetTask(m_data.BookVO.ID, achievementVO.ID);
			homeTravelAchievementRewardNetTask.EventOnStop += (Task task) =>
			{
				HomeTravelAchievementRewardNetTask homeTravelAchievementRewardNetTask2 = task as HomeTravelAchievementRewardNetTask;
				if (homeTravelAchievementRewardNetTask2.IsNetworkError)
				{
					Log("HomeTravelAchievementRewardNetTask IsNetworkError!");
				}
				else
				{
					int result = homeTravelAchievementRewardNetTask2.Result;
					if (result == 0)
					{
						ShowRewardUITask.StartUITask(homeTravelAchievementRewardNetTask2.RespBagItems);
						UpdateView();
						Singleton<EventManager>.Instance._0024RNb(EventID.HomeTravel_RefreshRedPoint);
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(result);
					}
				}
			};
			homeTravelAchievementRewardNetTask.Start();
		}
		else if (_2 != 10853)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	private void InitData(UIIntentCustom _1)
	{
		m_data = _1.GetClassParam<TravelBookOpenUIParam>("data");
		m_travelBuilding = m_playerContext.GamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
	}

	public void Quit()
	{
		Stop();
		ReturnPrevUITask();
	}

	public void RefreshViews()
	{
		ConfigDataHomeTravelNoteInfo bookVO = m_data.BookVO;
		HomeTravelNoteInfo note = m_travelBuilding.GetNote(bookVO.ID);
		List<HomeTravelNoteAchievementInfo> achievementInfosByNoteId = m_travelBuilding.GetAchievementInfosByNoteId(bookVO.ID);
		int achievementCount = bookVO.GetAchievementCount();
		int count = achievementInfosByNoteId.Count;
		bool flag = achievementCount > 0 && count >= achievementCount;
		bool flag2 = note?.IsReceiveReward ?? false;
		m_uiCtrl.SetProgressText(bookVO.GetLocName(), count, achievementCount);
		m_uiCtrl.SetInfo(bookVO, flag, flag2);
		RefreshAchievements();
	}

	public void RefreshAchievements()
	{
		ConfigDataHomeTravelNoteInfo bookVO = m_data.BookVO;
		List<ConfigDataHomeTravelAchievementInfo> achievementVOs = bookVO.GetAchievementVOs();
		achievementVOs.Sort(SortAchievements);
		int count = achievementVOs.Count;
		for (int i = 0; i < count; i++)
		{
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = achievementVOs.get_Item(i);
			HomeTravelNoteAchievementInfo achievementInfo = m_travelBuilding.GetAchievementInfo(configDataHomeTravelAchievementInfo.ID);
			bool flag = achievementInfo?.IsComplete ?? false;
			bool flag2 = achievementInfo?.IsReceiveReward ?? false;
			TravelBookAchievementCard travelBookAchievementCard = (m_uiCtrl.Cards.IsIndexValid(i) ? m_uiCtrl.Cards.get_Item(i) : m_uiCtrl.CreateAchievementCard());
			travelBookAchievementCard.m_achievementVO = configDataHomeTravelAchievementInfo;
			travelBookAchievementCard.SetActive(_1: true);
			travelBookAchievementCard.SetStyle(flag, flag2);
			travelBookAchievementCard.SetTitle(configDataHomeTravelAchievementInfo.GetLocTitle());
			if (flag)
			{
				travelBookAchievementCard.SetContent(configDataHomeTravelAchievementInfo.GetLocDesc(), achievementInfo.CharacterId, achievementInfo.CompleteTime);
			}
			else
			{
				travelBookAchievementCard.SetContent(string.Empty, -1, DateTime.MinValue);
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataHomeTravelAchievementInfo.Reward, out var );
			if ( != null && .Count > 1)
			{
				Debug.LogWarning($"游记'{bookVO.ID} {ConfigDataUtils._0024kGb(bookVO.NameLoc)}'的成就'{configDataHomeTravelAchievementInfo.ID} {ConfigDataUtils._0024kGb(configDataHomeTravelAchievementInfo.TitleLoc)}'奖励有{.Count}个，但只能显示1个");
			}
			travelBookAchievementCard.SetRewardInfo();
			travelBookAchievementCard.SetButtonClickListener("m_btnReward", OnAchievementRewardButtonClick);
		}
		for (int j = count; j < m_uiCtrl.Cards.Count; j++)
		{
			m_uiCtrl.Cards.get_Item(j).SetActive(_1: false);
		}
	}

	public int SortAchievements(ConfigDataHomeTravelAchievementInfo _1, ConfigDataHomeTravelAchievementInfo _1)
	{
		HomeTravelNoteAchievementInfo achievementInfo = m_travelBuilding.GetAchievementInfo(_1.ID);
		HomeTravelNoteAchievementInfo achievementInfo2 = m_travelBuilding.GetAchievementInfo(_1.ID);
		int num = ((achievementInfo != null && achievementInfo.IsComplete) ? 1 : 0);
		int num2 = ((achievementInfo2 != null && achievementInfo2.IsComplete) ? 1 : 0);
		if (num != num2)
		{
			return -num.CompareTo(num2);
		}
		int num3 = ((achievementInfo != null && achievementInfo.IsReceiveReward) ? 1 : 0);
		int num4 = ((achievementInfo2 != null && achievementInfo2.IsReceiveReward) ? 1 : 0);
		if (num3 != num4)
		{
			return num3.CompareTo(num4);
		}
		DateTime dateTime = achievementInfo?.CompleteTime ?? DateTime.MinValue;
		DateTime dateTime2 = achievementInfo2?.CompleteTime ?? DateTime.MinValue;
		if (dateTime != dateTime2)
		{
			return -dateTime.CompareTo(dateTime2);
		}
		return _1.ID.CompareTo(_1.ID);
	}
}
