using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditSelectActorUIController : UIControllerBase
{
	private List<int> m_tempIntList = new List<int>();

	private List<int> m_recommendActorList = new List<int>();

	private DelegateActorListUIController m_actorListCtrl;

	private List<DelegateActorSlotUIController> m_slotList = new List<DelegateActorSlotUIController>();

	private DelegateConditionInfo m_nessCondition;

	private List<DelegateConditionInfo> m_addConditionInfos = new List<DelegateConditionInfo>();

	private GameObjectPool<GuildExpeditSelectConditionUIController> m_conditionPool;

	private GuildExpeditSelectConditionUIController m_nessConditionCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./Margin/HeroListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroListPanel;

	[AutoBind("./Margin/TeamGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObjectPool m_memberPool;

	[AutoBind("./TopRoot/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TopRoot/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./DelegationDetailPanel/InfoGroup/ReachGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_reachGroup;

	[AutoBind("./DelegationDetailPanel/InfoGroup/ConditionGroup1/ConditionItem1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nessConditionObj;

	[AutoBind("./DelegationDetailPanel/ConditionGroup/ConditionGroup1/ConditionItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addConditionItem;

	[AutoBind("./DelegationDetailPanel/ConditionGroup/ConditionGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addConditionGroup;

	[AutoBind("./DelegationDetailPanel/RewardGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nessValueTxt;

	[AutoBind("./DelegationDetailPanel/RewardGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addValueTxt;

	[AutoBind("./TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamBtn;

	[AutoBind("./Margin/HeroListPanel/UpOrDownButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_upDownBtn;

	[AutoBind("./Margin/HeroListPanel/UpOrDownButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upDownBtnStateCtrl;

	public ConfigDataGuildExpeditionBossInfo BossInfo { get; private set; }

	public event Action EventOnCloseBtnClick;

	public event Action<ConfigDataGuildExpeditionBossInfo, List<int>> EventOnStartExpedit;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.OnClick.AddListener(OnCloseBtnClick);
		m_teamBtn.onClick.AddListener(OnTeamBtnClick);
		m_upDownBtn.OnClick.AddListener(OnUpDownBtnClick);
		m_actorListCtrl = GameObjectUtility.AddControllerToGameObject<DelegateActorListUIController>(m_heroListPanel);
		DelegateActorListUIController actorListCtrl = m_actorListCtrl;
		actorListCtrl.funcOnCalcActorConditionFit = (Func<int, bool, int>)Delegate.Combine(actorListCtrl.funcOnCalcActorConditionFit, new Func<int, bool, int>(OnOnCalcActorConditionFit));
		m_actorListCtrl.actionAfterSortByCondition = ActionAfterSortActorByCondition;
		DelegateActorListUIController actorListCtrl2 = m_actorListCtrl;
		actorListCtrl2.actionOnHandleActorClick = (Action<int, bool>)Delegate.Combine(actorListCtrl2.actionOnHandleActorClick, new Action<int, bool>(OnHandleActorClick));
		m_actorListCtrl.actionOnSortBtnClick = OnSortBtnClick;
		m_actorListCtrl.funcOnSetRecommendState = SetRecommendState;
		m_actorListCtrl.m_sortType = ESortType.Condition;
		m_memberPool.Init(OnMemberItemInit);
		m_conditionPool = new GameObjectPool<GuildExpeditSelectConditionUIController>();
		m_conditionPool.Setup(m_addConditionItem, m_addConditionGroup);
		m_nessConditionCtrl = m_nessConditionObj.gameObject.AddComponent<GuildExpeditSelectConditionUIController>();
	}

	public void UpdateInfo(ConfigDataGuildExpeditionBossInfo p1)
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: true);
		bool flag = BossInfo != p1;
		BossInfo = p1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (flag)
		{
			ChangeConditionInfo();
		}
		else
		{
			UpdateConditionState(p1: true);
		}
		m_memberPool.ReleaseAll();
		m_slotList.Clear();
		for (int i = 0; i < p1.CharacterCount; i++)
		{
			DelegateActorSlotUIController delegateActorSlotUIController = m_memberPool.FetchComponent<DelegateActorSlotUIController>();
			delegateActorSlotUIController.SetCooperateSlot(p1: false);
			delegateActorSlotUIController.SetEmpty();
			m_slotList.Add(delegateActorSlotUIController);
		}
		m_tempIntList.Clear();
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024SnD())
		{
			m_tempIntList.Add(item._0024IJC());
		}
		m_actorListCtrl.UpdateView(m_tempIntList);
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: false);
	}

	private void ChangeConditionInfo()
	{
		if (BossInfo == null)
		{
			return;
		}
		m_addConditionInfos.Clear();
		m_nessCondition = new CharacterUseCountConditionInfo();
		m_nessCondition.InitParamInfoList();
		m_nessCondition.AnalyzeParams(BossInfo.CharacterCount, 0);
		foreach (ExpeditionCondInfo cond in BossInfo.CondList)
		{
			DelegateConditionInfo delegateConditionInfo = null;
			switch (cond.CondType)
			{
			case GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower:
				delegateConditionInfo = new CharacterFightDelegateConditionInfo();
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Career:
				delegateConditionInfo = new CharacterCareerDelegateConditionInfo();
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Sign:
				delegateConditionInfo = new CharacterActorSignDelegateConditionInfo();
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter:
				delegateConditionInfo = new ParticularCharacterDelegateConditionInfo();
				break;
			}
			if (delegateConditionInfo != null)
			{
				delegateConditionInfo.InitParamInfoList();
				delegateConditionInfo.AnalyzeParams(cond.P1, 0);
				m_addConditionInfos.Add(delegateConditionInfo);
			}
		}
		m_conditionPool.Deactive();
		foreach (DelegateConditionInfo addConditionInfo in m_addConditionInfos)
		{
			_ = addConditionInfo;
			m_conditionPool.Allocate(out var _);
		}
		UpdateConditionState(p1: true);
	}

	private void UpdateConditionState(bool p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || BossInfo == null)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		int num2 = 0;
		if (p1)
		{
			m_nessConditionCtrl.UpdateText(m_nessCondition.GetProgressStr(0, BossInfo.CharacterCount));
			List<GuildExpeditSelectConditionUIController> list = m_conditionPool.GetList();
			for (int i = 0; i < m_addConditionInfos.Count; i++)
			{
				GuildExpeditSelectConditionUIController guildExpeditSelectConditionUIController = ((list.Count > i) ? list.get_Item(i) : null);
				if (null != guildExpeditSelectConditionUIController)
				{
					guildExpeditSelectConditionUIController.UpdateText(m_addConditionInfos.get_Item(i).GetProgressStr(0, 1));
				}
			}
		}
		else
		{
			List<IStaticActor> charList = DelegateUIUtility.GetCharList(m_actorListCtrl.SelectActorIdList);
			int conditionCountAfterSelect = GetConditionCountAfterSelect(m_nessCondition);
			m_nessConditionCtrl.UpdateText(m_nessCondition.GetProgressStr(conditionCountAfterSelect, BossInfo.CharacterCount), conditionCountAfterSelect >= BossInfo.CharacterCount);
			flag = conditionCountAfterSelect >= BossInfo.CharacterCount;
			foreach (IStaticActor item in charList)
			{
				num += item._0024AKC();
			}
			List<GuildExpeditSelectConditionUIController> list2 = m_conditionPool.GetList();
			for (int j = 0; j < m_addConditionInfos.Count; j++)
			{
				GuildExpeditSelectConditionUIController guildExpeditSelectConditionUIController2 = ((list2.Count > j) ? list2.get_Item(j) : null);
				if (null != guildExpeditSelectConditionUIController2)
				{
					conditionCountAfterSelect = GetConditionCountAfterSelect(m_addConditionInfos.get_Item(j));
					guildExpeditSelectConditionUIController2.UpdateText(m_addConditionInfos.get_Item(j).GetProgressStr(conditionCountAfterSelect, 1), conditionCountAfterSelect >= 1);
				}
			}
			num2 = projectUPlayerContext.GamePlayer._0024yzD(BossInfo.ID, m_actorListCtrl.SelectActorIdList);
			num2 -= num;
		}
		m_teamBtn.interactable = flag;
		m_teamBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "chuzhan" : "chuzhanGray");
		m_reachGroup.SetActiveSafely(flag);
		m_nessValueTxt.text = num.ToString();
		m_addValueTxt.text = "+" + num2;
	}

	private int GetConditionCountAfterSelect(DelegateConditionInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		List<IStaticActor> charList = DelegateUIUtility.GetCharList(m_actorListCtrl.SelectActorIdList);
		int num = 0;
		foreach (IStaticActor item in charList)
		{
			num += p1.GetCount(item);
		}
		return num;
	}

	private int OnOnCalcActorConditionFit(int p1, bool p2)
	{
		return 0;
	}

	private void ActionAfterSortActorByCondition(List<int> p1)
	{
		m_recommendActorList.Clear();
		if (p1.IsNullOrEmpty())
		{
			return;
		}
		for (int num = m_addConditionInfos.Count - 1; num >= 0; num--)
		{
			if (m_addConditionInfos.get_Item(num) is DelegateBoolConditionInfo delegateBoolConditionInfo)
			{
				for (int i = 0; i < p1.Count; i++)
				{
					int num2 = p1.get_Item(i);
					IStaticActor p2 = GameStaticVar.gamePlayer._0024snD(num2);
					if (delegateBoolConditionInfo.Check(p2) && i != 0)
					{
						p1.RemoveAt(i);
						p1.Insert(0, num2);
						m_recommendActorList.Add(num2);
						break;
					}
				}
			}
		}
	}

	private bool SetRecommendState(int p1)
	{
		if (m_actorListCtrl.m_sortType != ESortType.Condition)
		{
			return false;
		}
		return m_recommendActorList.Contains(p1);
	}

	private void OnHandleActorClick(int p1, bool p2)
	{
		bool flag = false;
		foreach (DelegateActorSlotUIController slot in m_slotList)
		{
			if (p2)
			{
				if (!slot.isEmpty && slot.actorId == p1)
				{
					slot.SetEmpty();
					flag = true;
					break;
				}
			}
			else if (!slot.isCooperate && slot.isEmpty)
			{
				slot.SetActor(p1);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_actorListCtrl.SelectActor(p1, !p2);
			UpdateConditionState(p1: false);
		}
	}

	private void OnSortBtnClick()
	{
		ESortType sortType = m_actorListCtrl.m_sortType;
		m_actorListCtrl.m_sortType = ((sortType == ESortType.Condition) ? ESortType.BattlePowerUp : ESortType.Condition);
	}

	private void OnMemberItemInit(GameObjectPool.PoolObjHolder p1)
	{
		DelegateActorSlotUIController delegateActorSlotUIController = GameObjectUtility.AddControllerToGameObject<DelegateActorSlotUIController>(p1.obj);
		delegateActorSlotUIController.AddClickCbToIcon(ActorSlotClickCb);
		p1.AddComponent(delegateActorSlotUIController);
	}

	private void ActorSlotClickCb(int p1)
	{
		OnHandleActorClick(p1, p2: true);
	}

	private void OnCloseBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}

	private void OnTeamBtnClick()
	{
		if (EventOnStartExpedit != null)
		{
			EventOnStartExpedit(BossInfo, m_actorListCtrl.SelectActorIdList);
		}
	}

	private void OnUpDownBtnClick()
	{
	}
}
