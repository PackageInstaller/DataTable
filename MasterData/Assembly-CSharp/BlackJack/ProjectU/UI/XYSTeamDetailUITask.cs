using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public class XYSTeamDetailUITask(string _1) : UITask(typeof(XYSTeamDetailUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		ToggleCLick,
		CharacterClick,
		TeamDetailInit
	}

	public const string SelectCharIdParamKey = "SelectCharId";

	public const string IsInTowerClimbParamKey = "IsInTowerClimb";

	private List<IStaticActor> m_liveStaticActors = new List<IStaticActor>();

	private List<IStaticActor> m_deadStaticActors = new List<IStaticActor>();

	private List<IStaticActor> m_unUseStaticActors = new List<IStaticActor>();

	private readonly List<XYSHeroInfo> m_heroItemInfos = new List<XYSHeroInfo>();

	private readonly Dictionary<int, int> m_selectHeroTreasures = new Dictionary<int, int>();

	private bool m_isInClimbTower;

	private int m_initSelectCharId;

	private new ProjectUPlayerContext m_playerContext;

	private XYSTeamDetailUIController m_mainController;

	private TeamDetailToggleType m_currentToggleType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XYSTeamDetailUILayer",
			m_layerResPath = ConstDefine.m_XYSTeamDetailUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XYSTeamDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XYSTeamDetailUIController"),
			m_ctrlName = "XYSTeamDetailUIController"
		}
	};

	private Dictionary<int, int> SelectedHeroAllTreasures
	{
		get
		{
			m_selectHeroTreasures.Clear();
			if (!m_isInClimbTower)
			{
				return m_selectHeroTreasures;
			}
			IEnumerable<KeyValuePair<int, int>> gameTreasureCards = m_playerContext.GamePlayer._0024OID(XuanYuanSwordTowerClimbData.Instance.TowerId).GetGameTreasureCards();
			int charId = m_mainController.m_currentSelectHeroItemUIController.m_heroItemInfo.CharId;
			foreach (KeyValuePair<int, int> item in gameTreasureCards)
			{
				if (ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(item.Key).CharId.Contains(charId))
				{
					m_selectHeroTreasures.Add(item.Key, item.Value);
				}
			}
			Debug.Log("爬塔法宝个数：" + gameTreasureCards.Count());
			return m_selectHeroTreasures;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XYSTeamDetailUITask StartUITask(UIIntentReturnable _1, Action _1 = null)
	{
		if (!(UIManager.Instance.StartUITask(_1, _1: true, _1: false, _1) is XYSTeamDetailUITask result))
		{
			Debug.LogError("start XYSTreasureCardUITask Error!");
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
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void ClearContextOnPause()
	{
		base.ClearContextOnPause();
		Clear();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.CharacterClick) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TeamDetailInit))
		{
			return IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ToggleCLick);
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return base.IsNeedLoadDynamicRes();
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void UpdateView()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TeamDetailInit))
		{
			m_heroItemInfos.Clear();
			m_liveStaticActors.Clear();
			m_deadStaticActors.Clear();
			m_unUseStaticActors.Clear();
			int actorPool = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(XuanYuanSwordTowerClimbData.Instance.TowerId).ActorPool;
			RepeatedField<int> filterParams = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool).FilterParams;
			if (m_isInClimbTower)
			{
				LoadInTowerActorData(filterParams);
			}
			else
			{
				LoadPreviewActorData(filterParams);
			}
			m_mainController.UpdateCharacterScrollView(m_heroItemInfos);
			if (m_isInClimbTower)
			{
				m_mainController.SetSelectHero(m_mainController.m_heroItemUIControllers.get_Item(0));
			}
			else
			{
				foreach (XYSHeroItemUIController heroItemUIController in m_mainController.m_heroItemUIControllers)
				{
					if (heroItemUIController.m_heroItemInfo.CharId == m_initSelectCharId)
					{
						m_mainController.SetSelectHero(heroItemUIController);
						break;
					}
				}
			}
			m_mainController.UpdateCharacterDetailView(m_isInClimbTower);
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.CharacterClick))
		{
			if (m_currentToggleType == TeamDetailToggleType.HeroDetail)
			{
				Debug.Log("切换角色 刷新角色详情");
				m_mainController.UpdateCharacterDetailView(m_isInClimbTower);
			}
			else
			{
				Debug.Log("切换角色 刷新法宝详情");
				m_mainController.UpdateCharacterTreasureScrollView(SelectedHeroAllTreasures);
			}
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ToggleCLick))
		{
			if (m_currentToggleType == TeamDetailToggleType.HeroDetail)
			{
				Debug.Log("切换Toggle 刷新角色详情");
				m_mainController.UpdateCharacterDetailView(m_isInClimbTower);
			}
			else
			{
				Debug.Log("切换Toggle 刷新法宝详情");
				m_mainController.UpdateCharacterTreasureScrollView(SelectedHeroAllTreasures);
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = _1 as UIIntentReturnable;
		m_isInClimbTower = uIIntentReturnable.GetStructParam<int>("IsInTowerClimb") == 1;
		m_initSelectCharId = uIIntentReturnable.GetStructParam<int>("SelectCharId");
		EnablePipelineStateMask(PipeLineStateMaskType.TeamDetailInit);
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as XYSTeamDetailUIController;
			if (m_mainController == null)
			{
				Debug.LogError("XYSTeamDetailUIController is Null!");
			}
			else
			{
				RegisterListener();
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		UnRegisterListener();
		base.ClearAllContextAndRes();
	}

	private void RegisterListener()
	{
		m_mainController.SetButtonClickListener("m_backButton", OnBackBtnClick);
		m_mainController.SetButtonClickListener("m_explainButton", OnExplainBtnClick);
		m_mainController.SetToggleValueChangedListener("m_heroDetailToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnToggleClick(TeamDetailToggleType.HeroDetail, flag);
		});
		m_mainController.SetToggleValueChangedListener("m_heroTreasureToggle", (UIControllerBase uIControllerBase, bool flag) =>
		{
			OnToggleClick(TeamDetailToggleType.Treasure, flag);
		});
		m_mainController.EventOnHeroItemClick += OnHeroItemClick;
		m_mainController.EventOnSkillItemClick += OnSkillItemClick;
		m_mainController.m_skillDescUIControllder.EventOnClose += OnSKillDescBackBtnClick;
		m_mainController.EventOnTreasureItemClick += OnTreasureItemClick;
		Singleton<EventManager>.Instance._0024MNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnRegisterListener()
	{
		m_mainController.EventOnHeroItemClick -= OnHeroItemClick;
		m_mainController.EventOnSkillItemClick -= OnSkillItemClick;
		m_mainController.m_skillDescUIControllder.EventOnClose -= OnSKillDescBackBtnClick;
		m_mainController.EventOnTreasureItemClick -= OnTreasureItemClick;
		Singleton<EventManager>.Instance._0024pNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			OnBackBtnClickInternal();
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ClimbTowerTeam);
	}

	private void OnToggleClick(TeamDetailToggleType _1, bool _1)
	{
		if (_1 && _1 != m_currentToggleType)
		{
			m_currentToggleType = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.ToggleCLick);
			StartUpdatePipeLine();
		}
	}

	private void OnHeroItemClick(BaseHeroItemUIController _1)
	{
		XYSHeroItemUIController xYSHeroItemUIController = _1 as XYSHeroItemUIController;
		if (xYSHeroItemUIController == null)
		{
			Debug.LogError("XYSHeroItemUIController is null");
		}
		else if (!xYSHeroItemUIController.m_isSelect)
		{
			SelectHeroItem(xYSHeroItemUIController);
		}
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1)
	{
		Debug.Log($"skillItemUIController click skillId: {_1.SkillId.ToString()}");
		if (_1.SkillId > 0)
		{
			m_mainController.m_skillDescUIControllder.ShowSkillDesc(_1.SkillId, _1.SkillType);
		}
	}

	private void OnSKillDescBackBtnClick()
	{
		m_mainController.m_skillDescUIControllder.SetActiveSafely(_1: false);
	}

	private void OnTreasureItemClick(UIControllerBase _1)
	{
		Debug.Log("OnTreasureItemClick");
		XYSTreasureCardItemUIController xYSTreasureCardItemUIController = _1 as XYSTreasureCardItemUIController;
		if (xYSTreasureCardItemUIController == null)
		{
			Debug.LogError("treasureItemUIController is null");
		}
		else
		{
			m_mainController.m_treasureDescUIController.UpdateView(xYSTreasureCardItemUIController.m_treasureItem);
		}
	}

	private void OnBackBtnClickInternal()
	{
		Pause();
		ReturnPrevUITask();
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	private void SelectHeroItem(XYSHeroItemUIController _1)
	{
		m_mainController.SetSelectHero(_1);
		EnablePipelineStateMask(PipeLineStateMaskType.CharacterClick);
		StartUpdatePipeLine();
	}

	private void LoadInTowerActorData(RepeatedField<int> _1)
	{
		IEnumerable<int> deadCharIds = m_playerContext.GamePlayer._0024OID(XuanYuanSwordTowerClimbData.Instance.TowerId).GetDeadCharIds();
		IEnumerable<int> formationCharIds = m_playerContext.GamePlayer._0024OID(XuanYuanSwordTowerClimbData.Instance.TowerId).GetFormationCharIds();
		foreach (int item in _1)
		{
			if (formationCharIds.Contains(item))
			{
				if (!deadCharIds.Contains(item))
				{
					m_liveStaticActors.Add(m_playerContext.GamePlayer._0024OID(XuanYuanSwordTowerClimbData.Instance.TowerId).GetStaticActor(item));
				}
				else
				{
					m_deadStaticActors.Add(m_playerContext.GamePlayer._0024OID(XuanYuanSwordTowerClimbData.Instance.TowerId).GetStaticActor(item));
				}
			}
		}
		foreach (IStaticActor liveStaticActor in m_liveStaticActors)
		{
			m_heroItemInfos.Add(new XYSHeroInfo(liveStaticActor, XuanYuanSwordTowerClimbData.Instance.TowerId));
		}
		foreach (IStaticActor deadStaticActor in m_deadStaticActors)
		{
			m_heroItemInfos.Add(new XYSHeroInfo(deadStaticActor, XuanYuanSwordTowerClimbData.Instance.TowerId, HeroItemState.Death));
		}
		foreach (IStaticActor unUseStaticActor in m_unUseStaticActors)
		{
			m_heroItemInfos.Add(new XYSHeroInfo(unUseStaticActor, XuanYuanSwordTowerClimbData.Instance.TowerId, HeroItemState.Gray));
		}
	}

	private void LoadPreviewActorData(RepeatedField<int> _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_playerContext.GamePlayer._0024Lqd(XuanYuanSwordTowerClimbData.Instance.TowerId, item);
			if (m_playerContext.GamePlayer._0024mqd(XuanYuanSwordTowerClimbData.Instance.TowerId, item))
			{
				m_heroItemInfos.Add(new XYSHeroInfo(staticActor, XuanYuanSwordTowerClimbData.Instance.TowerId));
			}
			else
			{
				m_heroItemInfos.Add(new XYSHeroInfo(staticActor, XuanYuanSwordTowerClimbData.Instance.TowerId, HeroItemState.Lock));
			}
		}
	}

	private void Clear()
	{
		m_currentToggleType = TeamDetailToggleType.HeroDetail;
		m_mainController.m_heroDetailToggle.isOn = true;
		m_mainController.m_heroTreasureToggle.isOn = false;
		m_mainController.m_treasureDescUIController.SetActiveSafely(_1: false);
		m_mainController.m_skillDescUIControllder.SetActiveSafely(_1: false);
	}
}
