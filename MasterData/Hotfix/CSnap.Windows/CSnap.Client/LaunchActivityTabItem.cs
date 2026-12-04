using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityTabItem : AUIItemView
{
	private MonoLaunchActivityTabItem _monoData;

	private ModelActivity _modelActivity;

	private ModelActivitySign _modelActivitySign;

	private ModelTask _modelTask;

	private ModelShop _modelShop;

	private ModelCardCollect _modelCardCollect;

	private ModelAchievementActivity _modelAchievementActivity;

	[SerializeField]
	private int _actId;

	private ActivityPlay _palyType;

	private UIButton _uiButton;

	protected override void OnOpen()
	{
		if (_uiButton == null)
		{
			_uiButton = GetComponent<UIButton>();
		}
		_uiButton.onClick.AddListener(OnBtnClick);
	}

	protected override void OnClose()
	{
		_uiButton.onClick.RemoveListener(OnBtnClick);
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLaunchActivityTabItem>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelCardCollect == null)
		{
			_modelCardCollect = ModelFacade4Lobby.GetModel<ModelCardCollect>();
		}
		if (_modelAchievementActivity == null)
		{
			_modelAchievementActivity = ModelFacade4Lobby.GetModel<ModelAchievementActivity>();
		}
	}

	public void SetData(int actId, ActivityPlay play)
	{
		_actId = actId;
		_palyType = play;
		BindUI();
		RefreshUI();
	}

	private void RefreshUI()
	{
		UIUtils.SetActive(_monoData.txtStage.gameObject, _palyType == ActivityPlay.CardCollect);
		UIUtils.SetActive(_monoData.goRedDot, flag: false);
		List<int> fatherAndChildByPlay = _modelActivity.GetFatherAndChildByPlay(_actId, _palyType);
		if (fatherAndChildByPlay.Count <= 0)
		{
			return;
		}
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(fatherAndChildByPlay.get_Item(0));
		_monoData.txtEnter.SetTBText(actTableInfo.TitleId);
		if (_palyType == ActivityPlay.CardCollect)
		{
			int stateByActID = _modelCardCollect.GetStateByActID(fatherAndChildByPlay.get_Item(0));
			if (stateByActID > 0)
			{
				OpenServerCelebration openServerCelebration = PbConfigManager.GetTables().TbOpenServerCelebration.Get(stateByActID);
				_monoData.txtStage.SetTBText(openServerCelebration.Name);
			}
		}
		switch (_palyType)
		{
		case ActivityPlay.Task:
		{
			bool flag = false;
			foreach (int item in fatherAndChildByPlay)
			{
				if (_modelTask.GetActivityTaskRedDot(item) > 0)
				{
					flag = true;
					break;
				}
			}
			UIUtils.SetActive(_monoData.goRedDot, flag);
			UIUtils.SetActive(_monoData.goCompleted, flag: false);
			break;
		}
		case ActivityPlay.Shop:
		{
			int actId4 = fatherAndChildByPlay.get_Item(0);
			int activityShopId = _modelShop.GetActivityShopId(actId4, ShopUIStyle.Normal);
			UIUtils.SetActive(_monoData.goCompleted, _modelShop.IsCompleted(activityShopId));
			UIUtils.SetActive(_monoData.goRedDot, flag: false);
			break;
		}
		case ActivityPlay.Sign:
		{
			int actId3 = fatherAndChildByPlay.get_Item(0);
			UIUtils.SetActive(_monoData.goRedDot, _modelActivitySign.GetRedDot(actId3) > 0);
			UIUtils.SetActive(_monoData.goCompleted, _modelActivitySign.IsCompleted(actId3));
			break;
		}
		case ActivityPlay.CardCollect:
		{
			int actId2 = fatherAndChildByPlay.get_Item(0);
			UIUtils.SetActive(_monoData.goRedDot, _modelCardCollect.GetRedDot(actId2) > 0);
			UIUtils.SetActive(_monoData.goCompleted, flag: false);
			break;
		}
		case ActivityPlay.ExclusiveProps:
		{
			int actId = fatherAndChildByPlay.get_Item(0);
			UIUtils.SetActive(_monoData.goRedDot, _modelAchievementActivity.GetRedDot(actId) > 0);
			UIUtils.SetActive(_monoData.goCompleted, _modelAchievementActivity.IsCompleted(actId));
			break;
		}
		case ActivityPlay.Rank:
		case ActivityPlay.OnlineReward:
		case ActivityPlay.BP:
		case ActivityPlay.Subscribe:
			break;
		}
	}

	private void OnBtnClick()
	{
		if (_actId == 0)
		{
			return;
		}
		switch (_palyType)
		{
		case ActivityPlay.Task:
			if (_modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Task).Count == 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityTaskWindowController", new ActivityParamData(_actId));
			}
			break;
		case ActivityPlay.Shop:
			if (_modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Shop).Count == 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityStoreWindowController", new ActivityParamData(_actId));
			}
			break;
		case ActivityPlay.Sign:
		{
			ActivityParamData param = new ActivityParamData(_actId);
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivitySignWindowController", param);
			break;
		}
		case ActivityPlay.CardCollect:
		{
			List<int> allStageList = ModelFacade4Lobby.GetModel<ModelCardCollect>().GetAllStageList(_actId);
			if (allStageList != null && allStageList.Count >= 3)
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityCardCollectWindowController", new ActivityParamData(_actId));
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
			}
			break;
		}
		case ActivityPlay.ExclusiveProps:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LaunchActivityOPWindowController", new ActivityParamData(_actId));
			break;
		case ActivityPlay.Rank:
		case ActivityPlay.OnlineReward:
		case ActivityPlay.BP:
		case ActivityPlay.Subscribe:
			break;
		}
	}
}
