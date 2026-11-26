using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class NestCoopEndSettlement
{
	private NestSettlementData m_endSettlementData;

	public void StartSettlement(NestCoopEndSettlementType type, Action action = null)
	{
		switch (type)
		{
		case NestCoopEndSettlementType.BattleSuccess:
			ShowCompleteUI(2f, action);
			break;
		case NestCoopEndSettlementType.Failed:
			ShowFailedUI(ExitNestCoop, ExitNestStatistics, NestCoopEndSettlementType.Failed);
			break;
		case NestCoopEndSettlementType.FailedOutTime:
			ShowFailedUI(ExitNestCoop, ExitNestStatistics, NestCoopEndSettlementType.FailedOutTime);
			break;
		case NestCoopEndSettlementType.Success:
			ShowEndUI();
			break;
		case NestCoopEndSettlementType.CloseBattleSuccess:
			CloseCompleteUI();
			break;
		}
	}

	public void InitUIEndSettlementData(NestSettlementData data)
	{
		if (m_endSettlementData != null)
		{
			m_endSettlementData.OnReset();
		}
		m_endSettlementData = data;
	}

	public void StartLike(ulong playerId)
	{
		VarList.Get().AddULong(playerId);
	}

	public void Dispose()
	{
		if (m_endSettlementData != null)
		{
			m_endSettlementData.OnReset();
		}
		AzurWorld.SettlementMgr.Cancel();
	}

	public void LikeChanged(ulong playerId)
	{
	}

	private void ShowCompleteUI(float endTime, Action onComplete)
	{
		SettlementCompletedData settlementCompletedData = ClassManager.Get<SettlementCompletedData>();
		settlementCompletedData.EndTime = endTime;
		settlementCompletedData.OnClose = onComplete;
		settlementCompletedData.IsAutoClose = true;
		GameAudioManager.PlaySound("Set_State_GamePlay_Nest_Battle_Win");
		UIManager.Close(UIPageName.pageCommonTip);
		UIManager.Open<PageSettlementCompleted>(settlementCompletedData);
	}

	private void CloseCompleteUI()
	{
		UIManager.Close("PageSettlementCompleted", null, null, igNoreAnim: true);
	}

	private void ShowEndUI()
	{
		UIManager.Open<PageNestSettlement>(m_endSettlementData);
	}

	private void ShowFailedUI(Action Exit, Action openUI, NestCoopEndSettlementType type)
	{
		PageFailureNestCoopParams pageFailureNestCoopParams = new PageFailureNestCoopParams();
		pageFailureNestCoopParams.OnQuitButtonClicked = Exit;
		pageFailureNestCoopParams.OnStatButtonClicked = openUI;
		if (m_endSettlementData != null)
		{
			pageFailureNestCoopParams.PlayerData = m_endSettlementData.PlayerData;
		}
		AzurWorld.KiBoDuelSceneMgr.IsBattleExit = true;
		AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.NestCoopFail, ESettleCondition.SkillEnd, pageFailureNestCoopParams);
	}

	private void ExitNestCoop()
	{
		AzurWorld.NestCoopMgr.QuitNestCoop();
	}

	private void ExitNestStatistics()
	{
		UIManager.Open<PageNestCoopStatistics>();
	}
}
