using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XYSCharacterSelectUITask(string _1) : UITask(typeof(XYSCharacterSelectUITask).Name)
{
	private enum SelectUIState
	{
		Opened,
		Closed
	}

	private enum SortBtnState
	{
		Default,
		Career,
		Property
	}

	private int m_selectHeroNum;

	private new ProjectUPlayerContext m_playerContext;

	private XYSCharacterSelectUIController m_mainController;

	private List<XYSHeroInfo> m_selectHeroInfos = new List<XYSHeroInfo>();

	private SelectUIState m_selectUIState = SelectUIState.Closed;

	private SortBtnState m_sortBtnState;

	private List<XYSHeroInfo> m_heroInfos = new List<XYSHeroInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XYSCharacterSelectUILayer",
			m_layerResPath = ConstDefine.m_XYSCharacterSelectUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XYSCharacterSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XYSCharacterSelectUIController"),
			m_ctrlName = "XYSCharacterSelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XYSCharacterSelectUITask StartUITask(UIIntentReturnable _1, Action _1 = null)
	{
		if (!(UIManager.Instance.StartUITask(_1, _1: true, _1: false, _1) is XYSCharacterSelectUITask result))
		{
			Debug.LogError("start XYSCharacterSelectUITask Error!");
			return null;
		}
		return result;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLineCtx(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void UpdateView()
	{
		if (m_selectUIState == SelectUIState.Closed)
		{
			InitSelectUIOnOpen();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_selectHeroNum = 3;
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as XYSCharacterSelectUIController;
			if (m_mainController == null)
			{
				Debug.LogError("XYSTreasureCardUIController is Null!");
			}
			else
			{
				RegisterListener();
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterListener();
	}

	private void RegisterListener()
	{
		m_mainController.SetButtonClickListener("m_confirmButton", OnConfirmBtnClick);
		m_mainController.SetButtonClickListener("m_backButton", OnBackBtnClick);
		m_mainController.EventOnHeroItemClick += OnHeroItemClick;
		m_mainController.EventOnHeroItemDetailBtnClick += OnHeroItemDetailBtnClick;
		Singleton<EventManager>.Instance._0024MNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		m_mainController.SetButtonClickListener("m_filterButton", OnSortBtnClick);
		m_mainController.SetButtonClickListener("m_closeButton", OnCloseBtnClick);
	}

	private void UnRegisterListener()
	{
		m_mainController.EventOnHeroItemClick -= OnHeroItemClick;
		m_mainController.EventOnHeroItemDetailBtnClick -= OnHeroItemDetailBtnClick;
		Singleton<EventManager>.Instance._0024pNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
	{
		Debug.Log("确认选人按钮点击");
		if (m_selectHeroInfos.Count != m_selectHeroNum)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanTowerSelectCharacter));
			return;
		}
		List<int> list = new List<int>();
		foreach (XYSHeroInfo selectHeroInfo in m_selectHeroInfos)
		{
			list.Add(selectHeroInfo.CharId);
		}
		m_selectUIState = SelectUIState.Closed;
		XuanYuanSwordTowerEvents.OnSelectCharactersConfirm(list, (bool flag) =>
		{
			if (flag)
			{
				Pause();
				UIManager.Instance.FindUITaskWithName(typeof(XuanYuanSwordMainUITask).Name).Pause();
			}
			else
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHeroItemClick(BaseHeroItemUIController _1)
	{
		Debug.Log("XYS HeroItem Click");
		XYSHeroItemUIController xYSHeroItemUIController = _1 as XYSHeroItemUIController;
		if (xYSHeroItemUIController == null)
		{
			Debug.LogError("heroController is null!");
		}
		else
		{
			SelectHeroItemUI(xYSHeroItemUIController, !xYSHeroItemUIController.m_isSelect);
		}
	}

	private void OnHeroItemDetailBtnClick(XYSHeroItemUIController _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(m_currIntent, typeof(XYSTeamDetailUITask).Name);
			uIIntentReturnable.SetParam("IsInTowerClimb", 0);
			uIIntentReturnable.SetParam("SelectCharId", _1.m_heroItemInfo.CharId);
			XYSTeamDetailUITask.StartUITask(uIIntentReturnable);
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainController.CreateCloseUIProcess(), _1: true, delegate
		{
			m_selectUIState = SelectUIState.Closed;
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainController.CreateCloseUIProcess(), _1: true, delegate
		{
			m_selectUIState = SelectUIState.Closed;
			Pause();
			UIIntent currentIntent = UIManager.Instance.FindUITaskWithName(typeof(XuanYuanSwordMainUITask).Name).CurrentIntent;
			UIManager.Instance.ReturnUITask(currentIntent);
		});
	}

	private void OnSortBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnSortBtnClick");
		if (m_sortBtnState == SortBtnState.Default)
		{
			m_sortBtnState = SortBtnState.Career;
		}
		else if (m_sortBtnState == SortBtnState.Career)
		{
			m_sortBtnState = SortBtnState.Property;
		}
		else
		{
			m_sortBtnState = SortBtnState.Default;
		}
		SortAndRefreshHeroListUI(_1: true);
	}

	private void SelectHeroItemUI(XYSHeroItemUIController _1, bool _1)
	{
		if (_1)
		{
			if (m_selectHeroInfos.Count == 3)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanTowerSelectCharacter));
				return;
			}
			if (_1.m_heroItemInfo.HeroItemState == HeroItemState.Lock)
			{
				string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ClimbTowerCharacterUnlockInfo);
				int towerId = XuanYuanSwordTowerClimbData.Instance.TowerId;
				foreach (ClimbTowerActorUnlockCondition item in ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(towerId).ActorUnlockCondition)
				{
					if (item.ActorId == _1.m_heroItemInfo.CharId)
					{
						TipWindowUITask.ShowTipWindow(string.Format(format, item.FinishCount.ToString()));
						return;
					}
				}
				Debug.LogError($"找不到towerId:{towerId.ToString()} charId:{_1.m_heroItemInfo.CharId.ToString()} 的解锁条件配置");
				return;
			}
			m_selectHeroInfos.Add(_1.m_heroItemInfo as XYSHeroInfo);
			_1.SetSelect(_1: true);
		}
		else
		{
			m_selectHeroInfos.Remove(_1.m_heroItemInfo as XYSHeroInfo);
			_1.SetSelect(_1: false);
		}
		m_mainController.SetTeamSelectNum(m_selectHeroInfos.Count, m_selectHeroNum);
	}

	private void InitSelectUIOnOpen()
	{
		m_mainController.SetTeamSelectNum(0, m_selectHeroNum);
		m_heroInfos.Clear();
		int actorPool = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(XuanYuanSwordTowerClimbData.Instance.TowerId).ActorPool;
		foreach (int filterParam in ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool).FilterParams)
		{
			IStaticActor staticActor = m_playerContext.GamePlayer._0024Lqd(XuanYuanSwordTowerClimbData.Instance.TowerId, filterParam);
			if (m_playerContext.GamePlayer._0024mqd(XuanYuanSwordTowerClimbData.Instance.TowerId, filterParam))
			{
				m_heroInfos.Add(new XYSHeroInfo(staticActor, XuanYuanSwordTowerClimbData.Instance.TowerId));
			}
			else
			{
				m_heroInfos.Add(new XYSHeroInfo(staticActor, XuanYuanSwordTowerClimbData.Instance.TowerId, HeroItemState.Lock));
			}
		}
		Debug.Log($"选人角色数量：{m_heroInfos.Count.ToString()}");
		m_sortBtnState = SortBtnState.Default;
		SortAndRefreshHeroListUI(_1: false);
		m_selectHeroInfos.Clear();
		SelectHeroDefault();
		PlayUIProcess(m_mainController.CreateShowUIProcess());
		m_selectUIState = SelectUIState.Opened;
	}

	private void SelectHeroDefault()
	{
		for (int i = 0; i < 3; i++)
		{
			SelectHeroItemUI(m_mainController.m_heroItemUIControllers.get_Item(i), _1: true);
		}
	}

	private void SortHeroList(SortBtnState _1)
	{
		Debug.Log($"SortHeroList {_1.ToString()}");
		m_sortBtnState = _1;
		m_heroInfos.Sort((XYSHeroInfo xYSHeroInfo, XYSHeroInfo xYSHeroInfo2) =>
		{
			int num = Mathf.Clamp(xYSHeroInfo.CharId - xYSHeroInfo2.CharId, -1, 1);
			int num2 = 0;
			if (xYSHeroInfo.HeroItemState == HeroItemState.Normal && xYSHeroInfo2.HeroItemState == HeroItemState.Lock)
			{
				num2 = -10;
			}
			else if (xYSHeroInfo2.HeroItemState == HeroItemState.Normal && xYSHeroInfo.HeroItemState == HeroItemState.Lock)
			{
				num2 = 10;
			}
			int num3 = -Mathf.Clamp(CharacterUtil.GetProessionSort(xYSHeroInfo.heroCareerType) - CharacterUtil.GetProessionSort(xYSHeroInfo2.heroCareerType), -1, 1);
			int num4 = -Mathf.Clamp(CharacterUtil.GetPropertySort(xYSHeroInfo.HeroProperty) - CharacterUtil.GetPropertySort(xYSHeroInfo2.HeroProperty), -1, 1);
			if (m_sortBtnState == SortBtnState.Default)
			{
				return num + num2;
			}
			return (m_sortBtnState == SortBtnState.Career) ? (num2 + num3 * 2 + num) : (num2 + num4 * 2 + num);
		});
	}

	private void SortAndRefreshHeroListUI(bool _1)
	{
		Debug.Log($"SortAndRefreshHeroListUI sortState: {m_sortBtnState.ToString()}");
		try
		{
			SortHeroList(m_sortBtnState);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
		if (_1)
		{
			m_mainController.UpdateScrollView(m_heroInfos, GetSortBtnTextBySortState(), m_selectHeroInfos);
		}
		else
		{
			m_mainController.UpdateScrollView(m_heroInfos, GetSortBtnTextBySortState());
		}
	}

	private string GetSortBtnTextBySortState()
	{
		string text = null;
		if (m_sortBtnState == SortBtnState.Default)
		{
			return ConfigDataUtils._0024KGb(StringTableId.StringTableId_Default);
		}
		if (m_sortBtnState == SortBtnState.Career)
		{
			return ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditTypeCareer);
		}
		return ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditTypeSign);
	}
}
