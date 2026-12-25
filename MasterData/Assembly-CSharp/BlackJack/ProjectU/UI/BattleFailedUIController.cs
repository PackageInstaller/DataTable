using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFailedUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBgBtn;

	[AutoBind("./Detail/ButtonGroup/RetreatButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/ButtonGroup/AgainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_againBtn;

	[AutoBind("./Detail/ButtonGroup/RecordButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_historyBtn;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CanvasGroup m_btnGroup;

	[AutoBind("./Detail/Fx", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_fxStateCtrl;

	[AutoBind("./Detail/TipsTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_tipsGroupOld;

	[AutoBind("./Detail/TipsTextGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_tipBtn;

	public Action actionOnAgainBtnClicked;

	public Action actionOnCharCultivationClick;

	private bool m_canClick;

	private bool m_isHideReturn;

	private BattleResultDataCollection m_collection;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_againBtn.onClick.AddListener(OnAgainBtnClicked);
		m_returnBgBtn.onClick.AddListener(OnReturnBgBtnClicked);
		m_tipBtn.onClick.AddListener(OnTipBtnClicked);
		m_historyBtn.onClick.AddListener(OnHistoryBtnClick);
		gameObject.SetActive(value: false);
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		m_canClick = true;
		AudioPlayUtility.PlayBackGroundMusic("BGM_Combat_Lose_0");
		m_fxStateCtrl.SetToUIStateExtra("Show");
		if (m_collection.battleType == BattleType.BattleType_ArenaAttack || m_collection.battleType == BattleType.BattleType_GuildBattlePveHero || m_collection.battleType == BattleType.BattleType_GuildBattlePveMonster || m_collection.battleType == BattleType.BattleType_GuildBattleAttack || m_collection.battleType == BattleType.BattleType_SelfBuildSect_DefenceTest)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag3) =>
			{
				PlayClose(End);
			});
			m_btnGroup.SetActiveSafely(p2: false);
		}
		else
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
		m_isHideReturn = m_collection.battleType == BattleType.BattleType_PeakArena || m_collection.battleType == BattleType.BattleType_PeakArenaPlus || m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld || m_collection.battleType == BattleType.BattleType_PeakArenaLobby || m_collection.battleType == BattleType.BattleType_FastMatchingArena || m_collection.battleType == BattleType.BattleType_SelfBuildSect;
		bool flag = m_collection.battleType == BattleType.BattleType_SouShenNormal || m_collection.battleType == BattleType.BattleType_SouShenBoss || m_collection.battleType == BattleType.BattleType_SouShenMonsterRefiner || m_collection.battleType == BattleType.BattleType_SouShenPVPFast || m_collection.battleType == BattleType.BattleType_XiyouBoss || m_collection.battleType == BattleType.BattleType_XiyouStory || m_collection.battleType == BattleType.BattleType_XiyouStoryBoss;
		m_againBtn.SetActiveSafely(m_collection.needShowRetry);
		m_returnBtn.SetActiveSafely(!m_isHideReturn);
		bool flag2 = GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterEvaluate, out var _) && m_collection.actorInfoList.Count > 0;
		m_tipBtn.SetActiveSafely(flag2 && !flag);
		m_tipsGroupOld.SetActiveSafely(!flag2 && !flag);
		m_historyBtn.SetActiveSafely(IsShowHistoryBtn(m_collection));
	}

	public void Show(BattleResultDataCollection p1)
	{
		m_collection = p1;
	}

	private void OnReturnBgBtnClicked()
	{
		if (m_isHideReturn && m_canClick)
		{
			m_canClick = false;
			PlayClose(End);
		}
	}

	private void OnReturnBtnClicked()
	{
		if (!m_isHideReturn && !((double)m_btnGroup.alpha < 0.01) && m_canClick)
		{
			m_canClick = false;
			PlayClose(End);
		}
	}

	private void OnAgainBtnClicked()
	{
		if (!((double)m_btnGroup.alpha < 0.01) && m_canClick)
		{
			m_canClick = false;
			if (actionOnAgainBtnClicked != null)
			{
				actionOnAgainBtnClicked();
			}
		}
	}

	private void OnTipBtnClicked()
	{
		List<int> charIdList = new List<int>();
		m_collection.actorInfoList.ForEach((BattleResultDataCollection.ActorResultInfo p1) =>
		{
			charIdList.Add(p1.id);
		});
		CharacterEvaluateUITask.StartTask(null, charIdList, actionOnCharCultivationClick);
	}

	private void OnHistoryBtnClick()
	{
		if (!IsShowHistoryBtn(m_collection))
		{
			m_historyBtn.SetActiveSafely(p2: false);
			return;
		}
		List<int> charIdList = new List<int>();
		m_collection.actorInfoList.ForEach((BattleResultDataCollection.ActorResultInfo p1) =>
		{
			charIdList.Add(p1.id);
		});
		BattleHistoryUITask.ReqAndStartTask(null, m_collection.battleType, m_collection.battleConfigId, charIdList);
	}

	private bool IsShowHistoryBtn(BattleResultDataCollection p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (BattleStaticVar.isTeamUpMode)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataBattleRecordSaveRuleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleRecordSaveRuleInfo())
		{
			if (item.Value.BattleType == p1.battleType)
			{
				return item.Value.MaxSaveCount > 0;
			}
		}
		return false;
	}

	public void ResetClickState()
	{
		m_canClick = true;
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}
}
