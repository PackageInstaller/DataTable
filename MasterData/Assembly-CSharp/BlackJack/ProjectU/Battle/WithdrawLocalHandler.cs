using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class WithdrawLocalHandler : Singleton<WithdrawLocalHandler>
{
	private int m_withdrawUsedEncodeTimes;

	private int WithdrawMaxTimes
	{
		get
		{
			if (BattleStaticVar.mainBattle != null && BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
			{
				return 99;
			}
			return GameStaticVar.gamePlayer._0024NZd();
		}
	}

	private string WithdrawUsedTimesKey
	{
		get
		{
			if (GameStaticVar.gamePlayer != null)
			{
				return "BlackJack_" + GameStaticVar.gamePlayer._0024ojD();
			}
			return "BlackJack_P1";
		}
	}

	public void InitWithdrawTimes()
	{
		m_withdrawUsedEncodeTimes = CommonUtility.EncodeChar(0);
		Write();
	}

	public void UpdateWithdrawTimes()
	{
		Read();
	}

	public void UseWithdraw()
	{
		int num = CommonUtility.DecodeChar(m_withdrawUsedEncodeTimes);
		m_withdrawUsedEncodeTimes = CommonUtility.EncodeChar(num + 1);
		Write();
	}

	public string GetCanWithdrawTimes()
	{
		return (WithdrawMaxTimes - CommonUtility.DecodeChar(m_withdrawUsedEncodeTimes)).ToString();
	}

	public bool CanWithdraw()
	{
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_Regret, out var _))
		{
			return false;
		}
		return WithdrawMaxTimes - CommonUtility.DecodeChar(m_withdrawUsedEncodeTimes) > 0;
	}

	public bool CanShowWithdrawButton()
	{
		if (!Singleton<BattleManager>.Instance.isReportReplay && BattleStaticVar.battleType != BattleType.BattleType_ArenaAttack && BattleStaticVar.battleType != BattleType.BattleType_PeakArena && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaPlus && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaOldWorld && BattleStaticVar.battleType != BattleType.BattleType_FastMatchingArena && BattleStaticVar.battleType != BattleType.BattleType_GuildBattleAttack && BattleStaticVar.battleType != BattleType.BattleType_SelfBuildSect && BattleStaticVar.battleType != BattleType.BattleType_SelfBuildSect_DefenceTest)
		{
			return !BattleStaticVar.isOnlineBattle;
		}
		return false;
	}

	private void Read()
	{
		m_withdrawUsedEncodeTimes = PlayerPrefs.GetInt(WithdrawUsedTimesKey);
		int num = CommonUtility.DecodeChar(m_withdrawUsedEncodeTimes);
		if (num < 0 || num > WithdrawMaxTimes)
		{
			m_withdrawUsedEncodeTimes = CommonUtility.EncodeChar(WithdrawMaxTimes);
			Write();
		}
	}

	private void Write()
	{
		PlayerPrefs.SetInt(WithdrawUsedTimesKey, m_withdrawUsedEncodeTimes);
		PlayerPrefs.Save();
	}
}
