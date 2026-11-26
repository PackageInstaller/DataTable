using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysInsideSinglePause")]
public class pageAbbysInsideSinglePause : Page, IEscSystem, IUISystem
{
	protected const string BTN_EXIT_CLICK = "BtnExitClick";

	protected const string BTN_RESTART_CLICK = "BtnRestartClick";

	protected const string TXT_CUR_LEVEL_TIME = "txt_curLevelTime";

	protected const string TXT_ALL_LEVEL_TIME = "txt_allLevelTime";

	protected const string LLIST_SLOT = "llist_slot";

	protected const string BTN_NEXT_CLICK = "BtnNextClick";

	protected const string BTN_CHANGE_TEAM = "BtnChangeTeam";

	protected LButtonBinderWrap<UnityAction> m_btnExitClick;

	protected LButtonBinderWrap<UnityAction> m_btnRestartClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurLevelTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAllLevelTime;

	protected LListBinderModuleWrap<cellAbbysSettlementRole> m_llistSlot;

	protected LButtonBinderWrap<UnityAction> m_btnNextClick;

	protected LButtonBinderWrap<UnityAction> m_btnChangeTeam;

	private const ETimePauseTypeFlag ABYSS_PAUSE_FLAG = ETimePauseTypeFlag.SpecialUI;

	private AbbysStore m_abbysStore;

	private bool m_isBattlePaused;

	private readonly List<FormationHero> m_formationHeroes = new List<FormationHero>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnExitClick = new LButtonBinderWrap<UnityAction>("BtnExitClick", bind);
		m_btnRestartClick = new LButtonBinderWrap<UnityAction>("BtnRestartClick", bind);
		m_txtCurLevelTime = new LTextMeshProUGUIBinderWrap<string>("txt_curLevelTime", bind);
		m_txtAllLevelTime = new LTextMeshProUGUIBinderWrap<string>("txt_allLevelTime", bind);
		m_llistSlot = new LListBinderModuleWrap<cellAbbysSettlementRole>("llist_slot", bind, this);
		m_btnNextClick = new LButtonBinderWrap<UnityAction>("BtnNextClick", bind);
		m_btnChangeTeam = new LButtonBinderWrap<UnityAction>("BtnChangeTeam", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_llistSlot.Dispose();
	}

	public override void Created()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_llistSlot.SetOnAddAction(RefreshCell);
		m_btnExitClick.Add = OnExitClick;
		m_btnRestartClick.Add = OnRestartClick;
		m_btnNextClick.Add = OnResumeClick;
		m_btnChangeTeam.Add = ONChangeTeamClick;
	}

	private void OnExitClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
		}
		else if (IsCurrentAbyssFirstRoom())
		{
			QuitAbyssChallenge();
		}
		else
		{
			ShowAbyssQuitConfirmTip();
		}
	}

	private bool IsCurrentAbyssFirstRoom()
	{
		return !m_abbysStore.HasInterRoomProgress();
	}

	private void ShowAbyssQuitConfirmTip()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_abyys_exitConfirm_title");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_abyys_exitConfirm_desc");
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_abyys_exitConfirm_save");
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_abyys_exitConfirm_leave");
		pageCommonTipParams.confirmCallback = QuitAbyssChallenge;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void QuitAbyssChallenge()
	{
		m_abbysStore.PrepareAbyssQuitUIRestoreData();
		m_abbysStore.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
		});
	}

	private void OnRestartClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		StoreManager.GetStore<AbbysStore>().ReqAbyssChallengeRetry((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
			AzurWorld.playerMgr.myPlayerUnitAdapter.RevivePlayerUnit();
		});
	}

	private void OnResumeClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
		}
		else
		{
			UIManager.Close(name);
		}
	}

	private void ONChangeTeamClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_abyss_team_reset_title");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_abyss_team_reset_desc");
		pageCommonTipParams.confirmCallback = OnConfirmChangeTeam;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnConfirmChangeTeam()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
		}
		else
		{
			OpenAbyssReconfigurePreparation();
		}
	}

	private void QuitAbyssChallengeForRotationUpdate()
	{
		m_abbysStore.PrepareAbyssQuitUIRestoreData(forceMain: true, showRotationResetNotice: true);
		m_abbysStore.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			if (errorCode <= 0)
			{
				UIManager.Close(name);
			}
		});
	}

	private void OpenAbyssReconfigurePreparation()
	{
		TDAbbysLevel curFightLevelCfg = m_abbysStore.curFightLevelCfg;
		if (!(curFightLevelCfg == null) && curFightLevelCfg.id != 0)
		{
			int level = m_abbysStore.OnGetCurLevelIndex(curFightLevelCfg) + 1;
			UIManager.Close(name);
			UIManager.Open("pageAbbysLevelPreparation", new ArgsCellAbbysLevelOptions
			{
				levelCfg = curFightLevelCfg,
				level = level,
				IsAbyssReconfigure = true
			});
		}
	}

	private void RefreshCell(GameObject obj, int index, bool flag, cellAbbysSettlementRole cell)
	{
		if (index < m_formationHeroes.Count)
		{
			FormationHero formationHero = m_formationHeroes.get_Item(index);
			ulong valueOrDefault = (formationHero?.createData?.heroGuid).GetValueOrDefault();
			if (valueOrDefault != 0L && TryGetAbyssSlotGuids(formationHero, index, out var heroGuid, out var petGuid))
			{
				bool isHeroDead = IsHeroDead(valueOrDefault, formationHero.heroEntityId);
				bool isPetDead = IsPetDead(formationHero.petEntityId);
				cell.RefreshUI(heroGuid, petGuid, isHeroDead, isPetDead);
			}
		}
	}

	private bool TryGetAbyssSlotGuids(FormationHero formationHero, int index, out ulong heroGuid, out ulong petGuid)
	{
		heroGuid = (formationHero?.createData?.heroGuid).GetValueOrDefault();
		petGuid = (formationHero?.createData?.petGuid).GetValueOrDefault();
		return heroGuid != 0;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		PauseAbyssBattle();
		RefreshAbyssPauseTime();
		RefreshFormationHeroList();
		m_llistSlot.Count = m_formationHeroes.Count;
	}

	private void RefreshFormationHeroList()
	{
		m_formationHeroes.Clear();
		Dictionary<int, FormationHero> dictionary = AzurWorld.playerMgr?.myPlayerData?.formationHeroes;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, FormationHero> item in dictionary)
		{
			if (item.Key >= 0)
			{
				FormationHero value = item.Value;
				if ((value?.createData?.heroGuid).GetValueOrDefault() != 0L)
				{
					m_formationHeroes.Add(value);
				}
			}
		}
		m_formationHeroes.Sort((FormationHero left, FormationHero right) => left.index.CompareTo(right.index));
	}

	public override void OnHide()
	{
		base.OnHide();
		ResumeAbyssBattle();
	}

	public override void OnClose()
	{
		base.OnClose();
		ResumeAbyssBattle();
	}

	private void PauseAbyssBattle()
	{
		if (!m_isBattlePaused && AzurWorld.WorldElapseMgr != null)
		{
			AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.SpecialUI);
			m_isBattlePaused = true;
		}
	}

	private void ResumeAbyssBattle()
	{
		if (m_isBattlePaused && AzurWorld.WorldElapseMgr != null)
		{
			AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.SpecialUI);
			m_isBattlePaused = false;
		}
	}

	private void RefreshAbyssPauseTime()
	{
		int currentLevelCostTime = GetCurrentLevelCostTime();
		m_txtCurLevelTime.Value = m_abbysStore.SecondsToMinuteSecondString(currentLevelCostTime);
		m_txtAllLevelTime.Value = m_abbysStore.SecondsToMinuteSecondString(GetAllLevelCostTime(currentLevelCostTime));
	}

	private int GetCurrentLevelCostTime()
	{
		BasePlayTimer timer = AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Abyss);
		if (timer == null)
		{
			return 0;
		}
		return Mathf.Max(0, (int)(timer.runningTimeMS / 1000));
	}

	private int GetAllLevelCostTime(int curLevelTime)
	{
		return Mathf.Max(0, (int)AzurWorld.abyssMgr.abyssGlobalData.totalBattleTime) + curLevelTime;
	}

	private bool IsHeroDead(ulong heroGuid, int heroEntityId)
	{
		if (heroGuid == 0L)
		{
			return false;
		}
		EntityService entityService = AzurWorld.service?.entity;
		if (entityService != null && entityService.TryGetEntitySyncBlock(heroGuid, out var syncBlock) && syncBlock.GetHp(out var _hp))
		{
			return _hp <= 0;
		}
		AliveEntity aliveEntity = ((heroEntityId != 0) ? EntityManager.GetHero(heroEntityId) : EntityManager.GetAliveEntityByUUID(heroGuid))?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			return aliveEntity.data.aliveProperty.hp <= 0f;
		}
		return false;
	}

	private bool IsPetDead(int petEntityId)
	{
		PetEntity petEntity = EntityManager.GetPetEntity(petEntityId)?.GetEntity<PetEntity>();
		if (petEntity != null)
		{
			return petEntity.data.aliveState == EEntityAliveState.Reborn;
		}
		return false;
	}

	public void OnEsc()
	{
		OnResumeClick();
	}
}
