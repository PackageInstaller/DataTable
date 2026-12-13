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

	public void UpdateInfo(ConfigDataGuildExpeditionBossInfo _1)
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		bool flag = BossInfo != _1;
		BossInfo = _1;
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
			UpdateConditionState(_1: true);
		}
		m_memberPool.ReleaseAll();
		m_slotList.Clear();
		for (int i = 0; i < _1.CharacterCount; i++)
		{
			DelegateActorSlotUIController delegateActorSlotUIController = m_memberPool.FetchComponent<DelegateActorSlotUIController>();
			delegateActorSlotUIController.SetCooperateSlot(_1: false);
			delegateActorSlotUIController.SetEmpty();
			m_slotList.Add(delegateActorSlotUIController);
		}
		m_tempIntList.Clear();
		foreach (IStaticActor item in projectUPlayerContext.GamePlayer._0024AhD())
		{
			m_tempIntList.Add(item._0024QeC());
		}
		m_actorListCtrl.UpdateView(m_tempIntList);
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, false, true);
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
		UpdateConditionState(_1: true);
	}

	private void UpdateConditionState(bool _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || BossInfo == null)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		int num2 = 0;
		if (_1)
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
				num += item._0024GfC();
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
			num2 = projectUPlayerContext.GamePlayer._0024EtD(BossInfo.ID, m_actorListCtrl.SelectActorIdList);
			num2 -= num;
		}
		m_teamBtn.interactable = flag;
		m_teamBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "chuzhan" : "chuzhanGray");
		m_reachGroup.SetActiveSafely(flag);
		m_nessValueTxt.text = num.ToString();
		m_addValueTxt.text = "+" + num2;
	}

	private int GetConditionCountAfterSelect(DelegateConditionInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		List<IStaticActor> charList = DelegateUIUtility.GetCharList(m_actorListCtrl.SelectActorIdList);
		int num = 0;
		foreach (IStaticActor item in charList)
		{
			num += _1.GetCount(item);
		}
		return num;
	}

	private int OnOnCalcActorConditionFit(int _1, bool _1)
	{
		return 0;
	}

	private void ActionAfterSortActorByCondition(List<int> _1)
	{
		m_recommendActorList.Clear();
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		for (int num = m_addConditionInfos.Count - 1; num >= 0; num--)
		{
			if (m_addConditionInfos.get_Item(num) is DelegateBoolConditionInfo delegateBoolConditionInfo)
			{
				for (int i = 0; i < _1.Count; i++)
				{
					int num2 = _1.get_Item(i);
					IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(num2);
					if (delegateBoolConditionInfo.Check(staticActor) && i != 0)
					{
						_1.RemoveAt(i);
						_1.Insert(0, num2);
						m_recommendActorList.Add(num2);
						break;
					}
				}
			}
		}
	}

	private bool SetRecommendState(int _1)
	{
		if (m_actorListCtrl.m_sortType != ESortType.Condition)
		{
			return false;
		}
		return m_recommendActorList.Contains(_1);
	}

	private void OnHandleActorClick(int _1, bool _1)
	{
		bool flag = false;
		foreach (DelegateActorSlotUIController slot in m_slotList)
		{
			if (_1)
			{
				if (!slot.isEmpty && slot.actorId == _1)
				{
					slot.SetEmpty();
					flag = true;
					break;
				}
			}
			else if (!slot.isCooperate && slot.isEmpty)
			{
				slot.SetActor(_1);
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_actorListCtrl.SelectActor(_1, !_1);
			UpdateConditionState(_1: false);
		}
	}

	private void OnSortBtnClick()
	{
		ESortType sortType = m_actorListCtrl.m_sortType;
		m_actorListCtrl.m_sortType = ((sortType == ESortType.Condition) ? ESortType.BattlePowerUp : ESortType.Condition);
	}

	private void OnMemberItemInit(GameObjectPool.PoolObjHolder _1)
	{
		DelegateActorSlotUIController delegateActorSlotUIController = GameObjectUtility.AddControllerToGameObject<DelegateActorSlotUIController>(_1.obj);
		delegateActorSlotUIController.AddClickCbToIcon(ActorSlotClickCb);
		_1.AddComponent(delegateActorSlotUIController);
	}

	private void ActorSlotClickCb(int _1)
	{
		OnHandleActorClick(_1, _1: true);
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
