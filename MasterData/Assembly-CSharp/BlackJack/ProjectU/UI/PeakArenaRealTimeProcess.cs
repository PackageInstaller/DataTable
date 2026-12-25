using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaRealTimeProcess : PeakArenaProcessBase
{
	private class ProcessStateMachine
	{
		private PeakArenaRealTimeProcess m_processContext;

		public PeakArenaStage prevStage { get; private set; }

		public PeakArenaStage currentStage { get; private set; }

		public ProcessStateMachine(PeakArenaRealTimeProcess p1)
		{
			prevStage = (currentStage = PeakArenaStage.None);
			m_processContext = p1;
		}

		public void ChangeStageTo(PeakArenaStage p1)
		{
			Debug.Log("[processCtrl]切换阶段至：" + p1);
			m_processContext.isActionDone = false;
			prevStage = currentStage;
			currentStage = p1;
			if (m_processContext.onStageChangeTo != null)
			{
				m_processContext.onStageChangeTo(p1);
			}
		}
	}

	private static float Time_DecideFirstHand = 20f;

	private static float Time_AdjustHero = 30f;

	private static float Time_BanPick = 20f;

	private static float Time_BattleReady = 3f;

	private static float Time_Spare = 10f;

	private static float Time_BeginAdd = 10f;

	private static float Time_AudienceDelayEnter = 30f;

	private static float Time_BattleFormation = 120f;

	private ProcessStateMachine m_stateMachine;

	public override PeakArenaStage prevStage => m_stateMachine.prevStage;

	public override PeakArenaStage currentStage => m_stateMachine.currentStage;

	public PeakArenaRealTimeProcess()
	{
		m_stateMachine = new ProcessStateMachine(this);
		m_bluePlayer = new PeakArenaPlayerData();
		m_redPlayer = new PeakArenaPlayerData();
		Init();
	}

	private void Init()
	{
		isTimerOn = false;
		isActionDone = true;
		InitConfigParam();
		InitBanPickSteps();
	}

	private void InitConfigParam()
	{
		Time_DecideFirstHand = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaPlayOffChoseFirst);
		Time_AdjustHero = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaPlayOffChangeBox);
		Time_BanPick = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaBanPickInputTimeOut);
		Time_Spare = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaBanPickPublicInputTimeOut);
		Time_AudienceDelayEnter = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaObserveWaitTime);
		Time_BattleFormation = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PlayerControllerFormationTimeOut);
	}

	private void InitBanPickSteps()
	{
		int p = 0;
		BattleBase battleBase = (Singleton<BattleManager>.HasInstance ? Singleton<BattleManager>.Instance.mainBattle : null);
		if (BattleStaticVar.battleType == BattleType.BattleType_PeakArenaLobby && battleBase != null)
		{
			p = battleBase._0024iEC(GameInitParamType.PVPLobby_BanpicGroupId);
		}
		List<ConfigDataPeakArenaBanpickSequence> list = new List<ConfigDataPeakArenaBanpickSequence>(ConfigDataPeakArenaBanpickSequence.GetSequences(BattleStaticVar.battleType, p));
		m_banPickSteps = new PeakArenaBanPickData[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			m_banPickSteps[i].isFirstHand = list.get_Item(i).BanpickOperator == BanpickOperatorType.BanpickOperatorType_FirstHand;
			m_banPickSteps[i].isPickOperation = list.get_Item(i).BanpickType == BanpickType.BanpickType_Pick;
			m_banPickSteps[i].operateNum = list.get_Item(i).BanpickCount;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int j = 0; j < m_banPickSteps.Length; j++)
		{
			if (m_banPickSteps[j].isFirstHand)
			{
				if (m_banPickSteps[j].isPickOperation)
				{
					num += m_banPickSteps[j].operateNum;
				}
				else
				{
					num2 += m_banPickSteps[j].operateNum;
				}
			}
			else if (m_banPickSteps[j].isPickOperation)
			{
				num3 += m_banPickSteps[j].operateNum;
			}
			else
			{
				num4 += m_banPickSteps[j].operateNum;
			}
		}
		Debug.Log($"[processCtrl]禁选共计：{m_banPickSteps.Length}步");
		Debug.Log($"[processCtrl]蓝方选 = {num}, 禁 = {num2}");
		Debug.Log($"[processCtrl]红方选 = {num3}, 禁 = {num4}");
		if (num != 5)
		{
			Debug.LogErrorFormat("[processCtrl]蓝方选英雄数不对，num = {0}", num);
		}
		if (num3 != 5)
		{
			Debug.LogErrorFormat("[processCtrl]红方选英雄数不对，num = {0}", num3);
		}
		if (!m_banPickSteps[m_banPickSteps.Length - 1].isPickOperation)
		{
			Debug.LogError("[processCtrl]最后一次不需要禁操作");
		}
	}

	public override void Clear()
	{
		m_bluePlayer.Clear();
		m_redPlayer.Clear();
	}

	public void Update(float p1)
	{
		TickTimer(p1, p2: true);
	}

	private void TickTimer(float p1, bool p2)
	{
		if (!isTimerOn)
		{
			return;
		}
		if (timer > p1)
		{
			timer -= p1;
			if (currentStage == PeakArenaStage.BluePlayerBanHero || currentStage == PeakArenaStage.BluePlayerChooseHero)
			{
				spareTimer = m_bluePlayer.spareTime;
			}
			else if (currentStage == PeakArenaStage.RedPlayerBanHero || currentStage == PeakArenaStage.RedPlayerChooseHero)
			{
				spareTimer = m_redPlayer.spareTime;
			}
			else
			{
				spareTimer = 0f;
			}
		}
		else
		{
			float num = p1 - timer;
			timer = 0f;
			if (currentStage == PeakArenaStage.BluePlayerBanHero || currentStage == PeakArenaStage.BluePlayerChooseHero)
			{
				if (m_bluePlayer.spareTime > num)
				{
					m_bluePlayer.spareTime -= num;
					spareTimer = m_bluePlayer.spareTime;
				}
				else
				{
					m_bluePlayer.spareTime = 0f;
					spareTimer = m_bluePlayer.spareTime;
					TimeOut(p2);
				}
			}
			else if (currentStage == PeakArenaStage.RedPlayerBanHero || currentStage == PeakArenaStage.RedPlayerChooseHero)
			{
				if (m_redPlayer.spareTime > num)
				{
					m_redPlayer.spareTime -= num;
					spareTimer = m_redPlayer.spareTime;
				}
				else
				{
					m_redPlayer.spareTime = 0f;
					spareTimer = m_redPlayer.spareTime;
					TimeOut(p2);
				}
			}
			else
			{
				spareTimer = 0f;
				TimeOut(p2);
			}
		}
		if (onTimerTick != null)
		{
			onTimerTick(currentStage);
		}
	}

	private void TimeOut(bool p1)
	{
		isTimerOn = false;
		if (p1 && onTimeOut != null)
		{
			onTimeOut(currentStage);
		}
	}

	public void InitPlayers(string p1, int p2, string p3, int p4)
	{
		firstHandPlayer = PeakArenaPlayerType.Blue;
		m_bluePlayer.Clear();
		m_bluePlayer.playerId = p1;
		m_bluePlayer.playerType = PeakArenaPlayerType.Blue;
		for (int i = 0; i < Mathf.Max(p2, PeakArenaDefine.TeamHeroNum); i++)
		{
			PeakArenaHeroData peakArenaHeroData = new PeakArenaHeroData(i + 1, i >= PeakArenaDefine.TeamHeroNum, p3: false);
			m_bluePlayer.allHeroDic.set_Item(peakArenaHeroData.heroHashKey, peakArenaHeroData);
			if (i < PeakArenaDefine.TeamHeroNum)
			{
				m_bluePlayer.presentHeros.Add(peakArenaHeroData);
			}
		}
		m_redPlayer.Clear();
		m_redPlayer.playerId = p3;
		m_redPlayer.playerType = PeakArenaPlayerType.Red;
		for (int j = 0; j < Mathf.Max(p4, PeakArenaDefine.TeamHeroNum); j++)
		{
			PeakArenaHeroData peakArenaHeroData2 = new PeakArenaHeroData(j + 1, j < PeakArenaDefine.TeamHeroNum, p3: false);
			m_redPlayer.allHeroDic.set_Item(peakArenaHeroData2.heroHashKey, peakArenaHeroData2);
			if (j < PeakArenaDefine.TeamHeroNum)
			{
				m_redPlayer.presentHeros.Add(peakArenaHeroData2);
			}
		}
		if (p1 == Singleton<PeakArenaManager>.Instance.userId)
		{
			myRole = PeakArenaRoleType.Blue;
		}
		else if (p3 == Singleton<PeakArenaManager>.Instance.userId)
		{
			myRole = PeakArenaRoleType.Red;
		}
		else
		{
			myRole = PeakArenaRoleType.Audience;
		}
		Debug.Log("[processCtrl]blue=" + p1 + ", red=" + p3);
	}

	public void InitPlayersFromGameContext()
	{
		IClientGameSession clientGameSession = GameStaticVar.gamePlayer._0024SUd();
		BattleBase battleBase = clientGameSession?._0024eJd();
		Battle4PeakArena battle4PeakArena = battleBase as Battle4PeakArena;
		FormationPlayerInfo formationPlayerInfo = battleBase?._0024vyC(ControllerId.ControllerId_AttackPlayer0);
		FormationPlayerInfo formationPlayerInfo2 = battleBase?._0024vyC(ControllerId.ControllerId_DefendPlayer0);
		GameSessionControllerInfo gameSessionControllerInfo = clientGameSession?._0024Ckd(formationPlayerInfo?.UserId)._0024ekd();
		if (formationPlayerInfo != null)
		{
			if (gameSessionControllerInfo?.ExtraInfo is RawPeakArenaExtraInfo rawPeakArenaExtraInfo)
			{
				formationPlayerInfo.AchieveTagIds = rawPeakArenaExtraInfo.AchieveTagIds;
			}
			else if (gameSessionControllerInfo?.ExtraInfo is RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo)
			{
				formationPlayerInfo.AchieveTagIds = rawPeakArenaLobbyExtraInfo.AchieveTagIds;
			}
		}
		GameSessionControllerInfo gameSessionControllerInfo2 = clientGameSession?._0024Ckd(formationPlayerInfo2?.UserId)._0024ekd();
		if (formationPlayerInfo2 != null)
		{
			if (gameSessionControllerInfo2?.ExtraInfo is RawPeakArenaExtraInfo rawPeakArenaExtraInfo2)
			{
				formationPlayerInfo2.AchieveTagIds = rawPeakArenaExtraInfo2.AchieveTagIds;
			}
			else if (gameSessionControllerInfo2?.ExtraInfo is RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo2)
			{
				formationPlayerInfo2.AchieveTagIds = rawPeakArenaLobbyExtraInfo2.AchieveTagIds;
			}
		}
		string text = ((battleBase != null) ? battleBase._0024PyA() : string.Empty);
		Debug.Log("[processCtrl]FirstHandInBattle=" + text);
		if (battle4PeakArena == null)
		{
			Debug.LogError("[processCtrl]battleBase as Battle4PeakArena == null");
		}
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		List<CharInstanceInfo> list2 = new List<CharInstanceInfo>();
		List<CharInstanceInfo> list3 = new List<CharInstanceInfo>();
		m_bluePlayer.Clear();
		m_bluePlayer.playerId = ((formationPlayerInfo != null) ? formationPlayerInfo.UserId : "blue");
		m_bluePlayer.playerType = PeakArenaPlayerType.Blue;
		m_bluePlayer.winNum = ((battle4PeakArena != null) ? GameStaticVar.gamePlayer._0024pZd(battle4PeakArena._0024fZA(), m_bluePlayer.playerId) : 0);
		m_bluePlayer.playerInfo = formationPlayerInfo;
		GetPlayerInitialTeam(m_bluePlayer.playerId, list, list2, list3);
		for (int i = 0; i < list.Count; i++)
		{
			CharInstanceInfo charInstanceInfo = list.get_Item(i);
			PeakArenaHeroData peakArenaHeroData = new PeakArenaHeroData(charInstanceInfo.m_charId, p2: false, p3: false);
			peakArenaHeroData.charInfo = charInstanceInfo;
			m_bluePlayer.allHeroDic.set_Item(peakArenaHeroData.heroHashKey, peakArenaHeroData);
			m_bluePlayer.presentHeros.Add(peakArenaHeroData);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			CharInstanceInfo charInstanceInfo2 = list2.get_Item(j);
			PeakArenaHeroData peakArenaHeroData2 = new PeakArenaHeroData(charInstanceInfo2.m_charId, p2: false, p3: true);
			peakArenaHeroData2.charInfo = charInstanceInfo2;
			m_bluePlayer.allHeroDic.set_Item(peakArenaHeroData2.heroHashKey, peakArenaHeroData2);
			m_bluePlayer.presentHeros.Add(peakArenaHeroData2);
		}
		for (int k = 0; k < list3.Count; k++)
		{
			CharInstanceInfo charInstanceInfo3 = list3.get_Item(k);
			PeakArenaHeroData peakArenaHeroData3 = new PeakArenaHeroData(charInstanceInfo3.m_charId, p2: true, p3: false);
			peakArenaHeroData3.charInfo = charInstanceInfo3;
			m_bluePlayer.allHeroDic.set_Item(peakArenaHeroData3.heroHashKey, peakArenaHeroData3);
		}
		m_redPlayer.Clear();
		m_redPlayer.playerId = ((formationPlayerInfo2 != null) ? formationPlayerInfo2.UserId : "red");
		m_redPlayer.playerType = PeakArenaPlayerType.Red;
		m_redPlayer.winNum = ((battle4PeakArena != null) ? GameStaticVar.gamePlayer._0024pZd(battle4PeakArena._0024fZA(), m_redPlayer.playerId) : 0);
		m_redPlayer.playerInfo = formationPlayerInfo2;
		GetPlayerInitialTeam(m_redPlayer.playerId, list, list2, list3);
		for (int l = 0; l < list.Count; l++)
		{
			CharInstanceInfo charInstanceInfo4 = list.get_Item(l);
			PeakArenaHeroData peakArenaHeroData4 = new PeakArenaHeroData(charInstanceInfo4.m_charId, p2: false, p3: false);
			peakArenaHeroData4.charInfo = charInstanceInfo4;
			m_redPlayer.allHeroDic.set_Item(peakArenaHeroData4.heroHashKey, peakArenaHeroData4);
			m_redPlayer.presentHeros.Add(peakArenaHeroData4);
		}
		for (int m = 0; m < list2.Count; m++)
		{
			CharInstanceInfo charInstanceInfo5 = list2.get_Item(m);
			PeakArenaHeroData peakArenaHeroData5 = new PeakArenaHeroData(charInstanceInfo5.m_charId, p2: false, p3: true);
			peakArenaHeroData5.charInfo = charInstanceInfo5;
			m_redPlayer.allHeroDic.set_Item(peakArenaHeroData5.heroHashKey, peakArenaHeroData5);
			m_redPlayer.presentHeros.Add(peakArenaHeroData5);
		}
		for (int n = 0; n < list3.Count; n++)
		{
			CharInstanceInfo charInstanceInfo6 = list3.get_Item(n);
			PeakArenaHeroData peakArenaHeroData6 = new PeakArenaHeroData(charInstanceInfo6.m_charId, p2: true, p3: false);
			peakArenaHeroData6.charInfo = charInstanceInfo6;
			m_redPlayer.allHeroDic.set_Item(peakArenaHeroData6.heroHashKey, peakArenaHeroData6);
		}
		firstHandPlayer = ((!(text == m_bluePlayer.playerId)) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		Debug.Log($"[processCtrl]blue={m_bluePlayer.playerId},red={m_redPlayer.playerId},firstHand={firstHandPlayer},blueWin={m_bluePlayer.winNum},redWin={m_redPlayer.winNum},blueHeroCount={m_bluePlayer.allHeroDic.Count},redHeroCount={m_redPlayer.allHeroDic.Count}");
		if (m_bluePlayer.playerId == Singleton<PeakArenaManager>.Instance.userId)
		{
			myRole = PeakArenaRoleType.Blue;
		}
		else if (m_redPlayer.playerId == Singleton<PeakArenaManager>.Instance.userId)
		{
			myRole = PeakArenaRoleType.Red;
		}
		else
		{
			myRole = PeakArenaRoleType.Audience;
		}
		if (winRule == PeakArenaWinRule.ThreeRound && currentRound > 1 && battleBase != null)
		{
			string text2 = battleBase._0024GyC();
			if (m_bluePlayer.playerId == text2)
			{
				whoDecideFirstHand = PeakArenaPlayerType.Blue;
			}
			else if (m_redPlayer.playerId == text2)
			{
				whoDecideFirstHand = PeakArenaPlayerType.Red;
			}
			else
			{
				Debug.LogErrorFormat("[processCtrl]先后手行动方出错，ServerActionUserId={0}", text2);
				whoDecideFirstHand = (PeakArenaPlayerType)(-1);
			}
		}
		else
		{
			whoDecideFirstHand = (PeakArenaPlayerType)(-1);
		}
		Debug.Log($"[processCtrl]winRule={winRule},round={currentRound},whoDecideFirstHand={whoDecideFirstHand},myRole={myRole}");
	}

	private void GetPlayerInitialTeam(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
		if (p2 == null || p3 == null || p4 == null)
		{
			return;
		}
		p2.Clear();
		p3.Clear();
		p4.Clear();
		GameStaticVar.gamePlayer._0024jZd(p1, p2, p3, p4);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		GameStaticVar.gamePlayer._0024JZd(p1, list, list2, list3);
		if (p2.Count + p3.Count + p4.Count != list.Count + list2.Count + list3.Count)
		{
			Debug.LogErrorFormat("[processCtrl]当前队伍人数与其初始队伍人数不一致，userid={0},当前队伍自己英雄={1},佣兵={2},备用={3};初始队伍自己英雄={4},佣兵={5},备用={6}", p1, p2.Count, p3.Count, p4.Count, list.Count, list2.Count, list3.Count);
		}
		int count = p2.Count;
		int count2 = p3.Count;
		int count3 = p4.Count;
		List<CharInstanceInfo> list4 = new List<CharInstanceInfo>();
		list4.AddRange(p2);
		list4.AddRange(p3);
		list4.AddRange(p4);
		p2.Clear();
		p3.Clear();
		p4.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list4.Count; j++)
			{
				if (list4.get_Item(j).m_charId == list.get_Item(i))
				{
					p2.Add(list4.get_Item(j));
					break;
				}
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			for (int l = 0; l < list4.Count; l++)
			{
				if (list4.get_Item(l).m_charId == list2.get_Item(k))
				{
					p3.Add(list4.get_Item(l));
					break;
				}
			}
		}
		for (int m = 0; m < list3.Count; m++)
		{
			for (int n = 0; n < list4.Count; n++)
			{
				if (list4.get_Item(n).m_charId == list3.get_Item(m))
				{
					p4.Add(list4.get_Item(n));
					break;
				}
			}
		}
		if (count + count2 != p2.Count + p3.Count || count3 != p4.Count)
		{
			Debug.LogErrorFormat("[processCtrl]求解后获取的初始队伍与当前队伍人数不符，userid={0},当前队伍自己英雄={1},佣兵={2},备用={3};初始队伍自己英雄={4},佣兵={5},备用={6};取用当前队伍.", p1, count, count2, count3, p2.Count, p3.Count, p4.Count);
			p2.Clear();
			p3.Clear();
			p4.Clear();
			GameStaticVar.gamePlayer._0024jZd(p1, p2, p3, p4);
		}
	}

	private void ResetPlayers()
	{
		m_bluePlayer.spareTime = Time_Spare;
		m_redPlayer.spareTime = Time_Spare;
	}

	private void ClearPlayers()
	{
		m_bluePlayer.Clear();
		m_redPlayer.Clear();
	}

	public void SetFirstHand(PeakArenaPlayerType p1)
	{
		Debug.Log($"[processCtrl]设置先手方:{p1}");
		firstHandPlayer = p1;
	}

	public void SetAdjustHeros(List<long> p1, List<long> p2)
	{
		Debug.Log($"[processCtrl]写入调整队伍,newBlueHeroCount={p1?.Count ?? 0},newRedHeroCount={p2?.Count ?? 0}");
		m_bluePlayer.changeInHeros.Clear();
		m_bluePlayer.changeOutHeros.Clear();
		m_redPlayer.changeInHeros.Clear();
		m_redPlayer.changeOutHeros.Clear();
		if (p1 != null && p1.Count == PeakArenaDefine.TeamHeroNum)
		{
			m_bluePlayer.isChangeHerosDone = true;
			bool flag = true;
			for (int i = 0; i < p1.Count; i++)
			{
				if (!m_bluePlayer.allHeroDic.ContainsKey(p1.get_Item(i)) || p1.IndexOf(p1.get_Item(i), i + 1) >= 0)
				{
					Debug.LogError("[processCtrl]蓝方队伍调整失败，因为换上了不存在的英雄，或新队伍中存在重复的英雄");
					flag = false;
					break;
				}
			}
			if (flag)
			{
				m_bluePlayer.changeInHeros.AddRange(p1);
				m_bluePlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
				{
					m_bluePlayer.changeOutHeros.Add(peakArenaHeroData.heroHashKey);
				});
				for (int num = m_bluePlayer.changeInHeros.Count - 1; num >= 0; num--)
				{
					int num2 = m_bluePlayer.changeOutHeros.IndexOf(m_bluePlayer.changeInHeros.get_Item(num));
					if (num2 >= 0)
					{
						m_bluePlayer.changeInHeros.RemoveAt(num);
						m_bluePlayer.changeOutHeros.RemoveAt(num2);
					}
				}
				if (m_bluePlayer.changeInHeros.Count == m_bluePlayer.changeOutHeros.Count)
				{
					m_bluePlayer.presentHeros.Clear();
					for (int num3 = 0; num3 < p1.Count; num3++)
					{
						m_bluePlayer.presentHeros.Add(m_bluePlayer.allHeroDic.get_Item(p1.get_Item(num3)));
					}
					Debug.Log("[processCtrl]蓝方调整成功");
					Debug.Log("[processCtrl]换上");
					for (int num4 = 0; num4 < m_bluePlayer.changeInHeros.Count; num4++)
					{
						Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_bluePlayer.changeInHeros.get_Item(num4))}, isMercenary={PeakArenaHeroData.IsMercenary(m_bluePlayer.changeInHeros.get_Item(num4))}");
					}
					Debug.Log("[processCtrl]换下");
					for (int num5 = 0; num5 < m_bluePlayer.changeOutHeros.Count; num5++)
					{
						Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_bluePlayer.changeOutHeros.get_Item(num5))}, isMercenary={PeakArenaHeroData.IsMercenary(m_bluePlayer.changeOutHeros.get_Item(num5))}");
					}
				}
				else
				{
					Debug.LogError("[processCtrl]蓝方队伍调整失败，因为换上与换下人数不相等");
					m_bluePlayer.changeInHeros.Clear();
					m_bluePlayer.changeOutHeros.Clear();
				}
			}
		}
		else
		{
			Debug.Log("[processCtrl]蓝方不作调整");
		}
		if (p2 != null && p2.Count == PeakArenaDefine.TeamHeroNum)
		{
			m_redPlayer.isChangeHerosDone = true;
			bool flag2 = true;
			for (int num6 = 0; num6 < p2.Count; num6++)
			{
				if (!m_redPlayer.allHeroDic.ContainsKey(p2.get_Item(num6)) || p2.IndexOf(p2.get_Item(num6), num6 + 1) >= 0)
				{
					Debug.LogError("[processCtrl]红方队伍调整失败，因为换上了不存在的英雄，或新队伍中存在重复的英雄");
					flag2 = false;
					break;
				}
			}
			if (!flag2)
			{
				return;
			}
			m_redPlayer.changeInHeros.AddRange(p2);
			m_redPlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
			{
				m_redPlayer.changeOutHeros.Add(peakArenaHeroData.heroHashKey);
			});
			for (int num7 = m_redPlayer.changeInHeros.Count - 1; num7 >= 0; num7--)
			{
				int num8 = m_redPlayer.changeOutHeros.IndexOf(m_redPlayer.changeInHeros.get_Item(num7));
				if (num8 >= 0)
				{
					m_redPlayer.changeInHeros.RemoveAt(num7);
					m_redPlayer.changeOutHeros.RemoveAt(num8);
				}
			}
			if (m_redPlayer.changeInHeros.Count == m_redPlayer.changeOutHeros.Count)
			{
				m_redPlayer.presentHeros.Clear();
				for (int num9 = 0; num9 < p2.Count; num9++)
				{
					m_redPlayer.presentHeros.Add(m_redPlayer.allHeroDic.get_Item(p2.get_Item(num9)));
				}
				Debug.Log("[processCtrl]红方调整成功");
				Debug.Log("[processCtrl]换上");
				for (int num10 = 0; num10 < m_redPlayer.changeInHeros.Count; num10++)
				{
					Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_redPlayer.changeInHeros.get_Item(num10))}, isMercenary={PeakArenaHeroData.IsMercenary(m_redPlayer.changeInHeros.get_Item(num10))}");
				}
				Debug.Log("[processCtrl]换下");
				for (int num11 = 0; num11 < m_redPlayer.changeOutHeros.Count; num11++)
				{
					Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_redPlayer.changeOutHeros.get_Item(num11))}, isMercenary={PeakArenaHeroData.IsMercenary(m_redPlayer.changeOutHeros.get_Item(num11))}");
				}
			}
			else
			{
				Debug.LogError("[processCtrl]红方队伍调整失败，因为换上与换下人数不相等");
				m_redPlayer.changeInHeros.Clear();
				m_redPlayer.changeOutHeros.Clear();
			}
		}
		else
		{
			Debug.Log("[processCtrl]红方不作调整");
		}
	}

	public void SetAdjustHeros(PeakArenaPlayerType p1, List<int> p2)
	{
		Debug.Log($"[processCtrl]写入调整队伍,行动方={p1},newHeroCount={p2?.Count ?? 0}");
		if (p1 == PeakArenaPlayerType.Blue)
		{
			if (m_bluePlayer.isChangeHerosDone)
			{
				Debug.LogWarning("[processCtrl]写入调整队伍, 蓝方重复写入，本次忽略");
			}
			else
			{
				m_bluePlayer.changeInHeros.Clear();
				m_bluePlayer.changeOutHeros.Clear();
				if (p2 != null && p2.Count == PeakArenaDefine.TeamHeroNum)
				{
					bool flag = true;
					List<long> list = new List<long>(PeakArenaDefine.TeamHeroNum);
					for (int i = 0; i < p2.Count; i++)
					{
						if (p2.IndexOf(p2.get_Item(i), i + 1) >= 0)
						{
							Debug.LogErrorFormat("[processCtrl]蓝方队伍调整失败，因为新队伍中存在重复的英雄:{0}", p2.get_Item(i));
							flag = false;
							break;
						}
						bool flag2 = false;
						foreach (PeakArenaHeroData value in m_bluePlayer.allHeroDic.Values)
						{
							if (value.heroId == p2.get_Item(i))
							{
								flag2 = true;
								list.Add(value.heroHashKey);
								break;
							}
						}
						if (!flag2)
						{
							Debug.LogErrorFormat("[processCtrl]蓝方队伍调整失败，因为换上了不存在的英雄:{0}", p2.get_Item(i));
							flag = false;
							break;
						}
					}
					if (flag)
					{
						m_bluePlayer.changeInHeros.AddRange(list);
						m_bluePlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
						{
							m_bluePlayer.changeOutHeros.Add(peakArenaHeroData.heroHashKey);
						});
						for (int num = m_bluePlayer.changeInHeros.Count - 1; num >= 0; num--)
						{
							int num2 = m_bluePlayer.changeOutHeros.IndexOf(m_bluePlayer.changeInHeros.get_Item(num));
							if (num2 >= 0)
							{
								m_bluePlayer.changeInHeros.RemoveAt(num);
								m_bluePlayer.changeOutHeros.RemoveAt(num2);
							}
						}
						if (m_bluePlayer.changeInHeros.Count == m_bluePlayer.changeOutHeros.Count)
						{
							m_bluePlayer.presentHeros.Clear();
							for (int num3 = 0; num3 < list.Count; num3++)
							{
								m_bluePlayer.presentHeros.Add(m_bluePlayer.allHeroDic.get_Item(list.get_Item(num3)));
							}
							Debug.Log("[processCtrl]蓝方调整成功");
							Debug.Log("[processCtrl]换上");
							for (int num4 = 0; num4 < m_bluePlayer.changeInHeros.Count; num4++)
							{
								Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_bluePlayer.changeInHeros.get_Item(num4))}, isMercenary={PeakArenaHeroData.IsMercenary(m_bluePlayer.changeInHeros.get_Item(num4))}");
							}
							Debug.Log("[processCtrl]换下");
							for (int num5 = 0; num5 < m_bluePlayer.changeOutHeros.Count; num5++)
							{
								Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_bluePlayer.changeOutHeros.get_Item(num5))}, isMercenary={PeakArenaHeroData.IsMercenary(m_bluePlayer.changeOutHeros.get_Item(num5))}");
							}
						}
						else
						{
							Debug.LogError("[processCtrl]蓝方队伍调整失败，因为换上与换下人数不相等");
							m_bluePlayer.changeInHeros.Clear();
							m_bluePlayer.changeOutHeros.Clear();
						}
					}
				}
				else
				{
					Debug.Log("[processCtrl]蓝方不作调整");
				}
				m_bluePlayer.isChangeHerosDone = true;
				if (myRole == PeakArenaRoleType.Blue && !isActionDone)
				{
					ActionDone(PeakArenaStage.AdjustHero);
				}
			}
		}
		if (p1 == PeakArenaPlayerType.Red)
		{
			if (m_redPlayer.isChangeHerosDone)
			{
				Debug.LogWarning("[processCtrl]写入调整队伍, 红方重复写入，本次忽略");
			}
			else
			{
				m_redPlayer.changeInHeros.Clear();
				m_redPlayer.changeOutHeros.Clear();
				if (p2 != null && p2.Count == PeakArenaDefine.TeamHeroNum)
				{
					bool flag3 = true;
					List<long> list2 = new List<long>(PeakArenaDefine.TeamHeroNum);
					for (int num6 = 0; num6 < p2.Count; num6++)
					{
						if (p2.IndexOf(p2.get_Item(num6), num6 + 1) >= 0)
						{
							Debug.LogErrorFormat("[processCtrl]红方队伍调整失败，因为新队伍中存在重复的英雄:{0}", p2.get_Item(num6));
							flag3 = false;
							break;
						}
						bool flag4 = false;
						foreach (PeakArenaHeroData value2 in m_redPlayer.allHeroDic.Values)
						{
							if (value2.heroId == p2.get_Item(num6))
							{
								flag4 = true;
								list2.Add(value2.heroHashKey);
								break;
							}
						}
						if (!flag4)
						{
							Debug.LogErrorFormat("[processCtrl]红方队伍调整失败，因为换上了不存在的英雄:{0}", p2.get_Item(num6));
							flag3 = false;
							break;
						}
					}
					if (flag3)
					{
						m_redPlayer.changeInHeros.AddRange(list2);
						m_redPlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
						{
							m_redPlayer.changeOutHeros.Add(peakArenaHeroData.heroHashKey);
						});
						for (int num7 = m_redPlayer.changeInHeros.Count - 1; num7 >= 0; num7--)
						{
							int num8 = m_redPlayer.changeOutHeros.IndexOf(m_redPlayer.changeInHeros.get_Item(num7));
							if (num8 >= 0)
							{
								m_redPlayer.changeInHeros.RemoveAt(num7);
								m_redPlayer.changeOutHeros.RemoveAt(num8);
							}
						}
						if (m_redPlayer.changeInHeros.Count == m_redPlayer.changeOutHeros.Count)
						{
							m_redPlayer.presentHeros.Clear();
							for (int num9 = 0; num9 < list2.Count; num9++)
							{
								m_redPlayer.presentHeros.Add(m_redPlayer.allHeroDic.get_Item(list2.get_Item(num9)));
							}
							Debug.Log("[processCtrl]红方调整成功");
							Debug.Log("[processCtrl]换上");
							for (int num10 = 0; num10 < m_redPlayer.changeInHeros.Count; num10++)
							{
								Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_redPlayer.changeInHeros.get_Item(num10))}, isMercenary={PeakArenaHeroData.IsMercenary(m_redPlayer.changeInHeros.get_Item(num10))}");
							}
							Debug.Log("[processCtrl]换下");
							for (int num11 = 0; num11 < m_redPlayer.changeOutHeros.Count; num11++)
							{
								Debug.Log($"[processCtrl]heroid={PeakArenaHeroData.GetHeroId(m_redPlayer.changeOutHeros.get_Item(num11))}, isMercenary={PeakArenaHeroData.IsMercenary(m_redPlayer.changeOutHeros.get_Item(num11))}");
							}
						}
						else
						{
							Debug.LogError("[processCtrl]红方队伍调整失败，因为换上与换下人数不相等");
							m_redPlayer.changeInHeros.Clear();
							m_redPlayer.changeOutHeros.Clear();
						}
					}
				}
				else
				{
					Debug.Log("[processCtrl]红方不作调整");
				}
				m_redPlayer.isChangeHerosDone = true;
				if (myRole == PeakArenaRoleType.Red && !isActionDone)
				{
					ActionDone(PeakArenaStage.AdjustHero);
				}
			}
		}
		Debug.Log($"[processCtrl]写入调整队伍结束，blueDone={m_bluePlayer.isChangeHerosDone},redDone={m_redPlayer.isChangeHerosDone}");
	}

	public void AddBanHeros(string p1, List<int> p2)
	{
		if (p2 != null && p2.Count >= 1)
		{
			((m_bluePlayer.playerId == p1) ? m_bluePlayer : m_redPlayer).banOpponent.AddRange(p2);
			Debug.Log($"[processCtrl]AddBanHeros,actionPlayerId={p1},heroCount={p2.Count}");
		}
	}

	public void AddPickHeros(string p1, List<int> p2)
	{
		if (p2 == null || p2.Count < 1)
		{
			Debug.LogError("[processCtrl]Pick Hero Error. empty list. target=" + p1);
			return;
		}
		Debug.Log($"[processCtrl]AddPickHeros,actionPlayerId={p1},heroCount={p2.Count}");
		PeakArenaPlayerData peakArenaPlayerData = ((m_bluePlayer.playerId == p1) ? m_bluePlayer : m_redPlayer);
		for (int i = 0; i < p2.Count; i++)
		{
			if (!peakArenaPlayerData.chooseHeros.Contains(p2.get_Item(i)))
			{
				peakArenaPlayerData.chooseHeros.Add(p2.get_Item(i));
			}
		}
	}

	public void ActionDone(PeakArenaStage p1)
	{
		if (p1 == currentStage)
		{
			isActionDone = true;
			if (onLocalActionDone != null)
			{
				onLocalActionDone(p1);
			}
		}
		Debug.Log($"[processCtrl]行动完成：{p1}, currentStage={currentStage}, isDone={isActionDone}");
	}

	public void RecoverTimerFromGameContext(long p1)
	{
		Debug.Log($"[processCtrl]开始矫正计时器 Stage:{currentStage}");
		IClientGameSession clientGameSession = GameStaticVar.gamePlayer._0024SUd();
		if (clientGameSession == null)
		{
			return;
		}
		BattleBase battleBase = clientGameSession._0024eJd();
		if (battleBase != null)
		{
			m_bluePlayer.spareTime = (float)battleBase._0024KyA(ControllerId.ControllerId_AttackPlayer0) / 1000f;
			m_redPlayer.spareTime = (float)battleBase._0024KyA(ControllerId.ControllerId_DefendPlayer0) / 1000f;
			Debug.Log($"[processCtrl]服务器同步备用时间剩余，蓝方={m_bluePlayer.spareTime}s,红方={m_redPlayer.spareTime}s");
			DateTime dateTime = new DateTime(p1);
			float num = (float)(GameStaticVar.playerContext.GetCurrServerTime() - dateTime).TotalSeconds;
			Debug.Log($"[processCtrl]PrevActionTime={dateTime}, ElapsedTime={num}");
			switch (currentStage)
			{
			case PeakArenaStage.DecideFirstHand:
				timer = Time_DecideFirstHand + Time_BeginAdd;
				isTimerOn = true;
				TickTimer(num, p2: false);
				break;
			case PeakArenaStage.AdjustHero:
				timer = Time_AdjustHero;
				isTimerOn = true;
				TickTimer(num, p2: false);
				break;
			case PeakArenaStage.BluePlayerBanHero:
			case PeakArenaStage.BluePlayerChooseHero:
			case PeakArenaStage.RedPlayerBanHero:
			case PeakArenaStage.RedPlayerChooseHero:
				timer = ((m_currentBanPickStep == 0 && currentRound <= 1) ? (Time_BanPick + Time_BeginAdd) : Time_BanPick);
				isTimerOn = true;
				TickTimer(num, p2: false);
				break;
			case PeakArenaStage.BattleReady:
				timer = ((myRole == PeakArenaRoleType.Audience) ? Time_BattleFormation : Time_BattleReady);
				isTimerOn = true;
				TickTimer(num, p2: false);
				break;
			case PeakArenaStage.Matching:
			case PeakArenaStage.BattleRound:
			case PeakArenaStage.Battling:
				break;
			}
		}
	}

	public void ResetToBegin()
	{
		timer = 0f;
		isTimerOn = false;
		spareTimer = 0f;
		m_currentBanPickStep = -1;
		ClearPlayers();
		if (Singleton<PeakArenaManager>.Instance.isComparePlus)
		{
			Time_BanPick = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PlayOffBanPickInputTimeOut);
			Time_Spare = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PlayOffBanPickPublicInputTimeOut);
		}
		else if (Singleton<PeakArenaManager>.Instance.isComparePlayOff)
		{
			Time_BanPick = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PlayOffBanPickInputTimeOut);
			Time_Spare = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PlayOffBanPickPublicInputTimeOut);
		}
		else if (Singleton<PeakArenaManager>.Instance.isComparePractice)
		{
			Time_BanPick = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaBattleInviteBanPickInputTimeOut);
			Time_Spare = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaBattleInviteBanPickPublicInputTimeOut);
		}
		else
		{
			Time_BanPick = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaBanPickInputTimeOut);
			Time_Spare = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PeakArenaBanPickPublicInputTimeOut);
		}
		m_stateMachine.ChangeStageTo(PeakArenaStage.None);
	}

	public void BeginMatching()
	{
		ResetToBegin();
		m_stateMachine.ChangeStageTo(PeakArenaStage.Matching);
	}

	public void BeginWithDecideFirstHand(string p1, int p2, string p3, int p4)
	{
		ResetToBegin();
		InitPlayers(p1, p2, p3, p4);
		ResetPlayers();
		DecideFirstHand();
	}

	public void BeginWithBanPick(string p1, int p2, string p3, int p4)
	{
		ResetToBegin();
		InitPlayers(p1, p2, p3, p4);
		ResetPlayers();
		BeginBanPick();
	}

	public void BeginWithDecideFirstHand()
	{
		ResetToBegin();
		InitPlayersFromGameContext();
		ResetPlayers();
		DecideFirstHand();
	}

	public void BeginWithBanPick()
	{
		ResetToBegin();
		InitPlayersFromGameContext();
		ResetPlayers();
		BeginBanPick();
	}

	public void NextStage()
	{
		switch (currentStage)
		{
		case PeakArenaStage.Matching:
			DecideFirstHand();
			break;
		case PeakArenaStage.DecideFirstHand:
			PlayerAdjustHero();
			break;
		case PeakArenaStage.AdjustHero:
			BeginBanPick();
			break;
		case PeakArenaStage.BluePlayerBanHero:
		case PeakArenaStage.BluePlayerChooseHero:
		case PeakArenaStage.RedPlayerBanHero:
		case PeakArenaStage.RedPlayerChooseHero:
			NextBanPickStep();
			break;
		case PeakArenaStage.BattleReady:
			BeginBattle();
			break;
		}
	}

	private void DecideFirstHand()
	{
		timer = Time_DecideFirstHand + Time_BeginAdd;
		isTimerOn = true;
		m_stateMachine.ChangeStageTo(PeakArenaStage.DecideFirstHand);
	}

	private void PlayerAdjustHero()
	{
		timer = Time_AdjustHero;
		isTimerOn = true;
		m_stateMachine.ChangeStageTo(PeakArenaStage.AdjustHero);
	}

	private void BeginBanPick()
	{
		blueNeedHeroNum = 0;
		blueCanBanHeroNum = 0;
		redNeedHeroNum = 0;
		redCanBanHeroNum = 0;
		currentStepBanNum = 0;
		currentStepPickNum = 0;
		m_currentBanPickStep = -1;
		NextBanPickStep();
	}

	private void NextBanPickStep()
	{
		m_currentBanPickStep++;
		if (m_currentBanPickStep >= m_banPickSteps.Length)
		{
			PrepareBattle();
			return;
		}
		timer = ((m_currentBanPickStep == 0 && currentRound <= 1) ? (Time_BanPick + Time_BeginAdd) : Time_BanPick);
		isTimerOn = true;
		PeakArenaBanPickData peakArenaBanPickData = m_banPickSteps[m_currentBanPickStep];
		currentStepBanNum = ((!peakArenaBanPickData.isPickOperation) ? peakArenaBanPickData.operateNum : 0);
		currentStepPickNum = (peakArenaBanPickData.isPickOperation ? peakArenaBanPickData.operateNum : 0);
		if (peakArenaBanPickData.isFirstHand)
		{
			if (peakArenaBanPickData.isPickOperation)
			{
				if (firstHandPlayer == PeakArenaPlayerType.Blue)
				{
					blueNeedHeroNum += peakArenaBanPickData.operateNum;
					m_stateMachine.ChangeStageTo(PeakArenaStage.BluePlayerChooseHero);
				}
				else
				{
					redNeedHeroNum += peakArenaBanPickData.operateNum;
					m_stateMachine.ChangeStageTo(PeakArenaStage.RedPlayerChooseHero);
				}
			}
			else if (firstHandPlayer == PeakArenaPlayerType.Blue)
			{
				blueCanBanHeroNum += peakArenaBanPickData.operateNum;
				m_stateMachine.ChangeStageTo(PeakArenaStage.BluePlayerBanHero);
			}
			else
			{
				redCanBanHeroNum += peakArenaBanPickData.operateNum;
				m_stateMachine.ChangeStageTo(PeakArenaStage.RedPlayerBanHero);
			}
		}
		else if (peakArenaBanPickData.isPickOperation)
		{
			if (firstHandPlayer == PeakArenaPlayerType.Blue)
			{
				redNeedHeroNum += peakArenaBanPickData.operateNum;
				m_stateMachine.ChangeStageTo(PeakArenaStage.RedPlayerChooseHero);
			}
			else
			{
				blueNeedHeroNum += peakArenaBanPickData.operateNum;
				m_stateMachine.ChangeStageTo(PeakArenaStage.BluePlayerChooseHero);
			}
		}
		else if (firstHandPlayer == PeakArenaPlayerType.Blue)
		{
			redCanBanHeroNum += peakArenaBanPickData.operateNum;
			m_stateMachine.ChangeStageTo(PeakArenaStage.RedPlayerBanHero);
		}
		else
		{
			blueCanBanHeroNum += peakArenaBanPickData.operateNum;
			m_stateMachine.ChangeStageTo(PeakArenaStage.BluePlayerBanHero);
		}
	}

	private void PrepareBattle()
	{
		timer = ((myRole == PeakArenaRoleType.Audience) ? Time_BattleFormation : Time_BattleReady);
		isTimerOn = true;
		m_stateMachine.ChangeStageTo(PeakArenaStage.BattleReady);
	}

	private void BeginBattle()
	{
		timer = 0f;
		isTimerOn = false;
		m_stateMachine.ChangeStageTo(PeakArenaStage.Battling);
	}
}
