using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GameModeConst : BeanBase
{
	public readonly int Id;

	public readonly bool ModeEconomicSwitch;

	public readonly int ModeUPLEVELINTERVAL;

	public readonly int ModeUPLEVELEXP;

	public readonly int TimeAddCoinScoreInterval;

	public readonly int TimeAddCoinScore;

	public readonly List<int> RoundVictoryAddCoin;

	public readonly List<int> RoundFailureAddCoin;

	public readonly int KillCreditDuration;

	public readonly int BotKillCreditDuration;

	public readonly int AssistDuration;

	public readonly int RoleAssCoinScore;

	public readonly int ContinuousKillDuration;

	public readonly List<int> ContinuousKillDurationArray;

	public readonly int MaxContinuousKill;

	public readonly List<int> KillRewardExtraAdd;

	public readonly List<int> KillRewardExtraCut;

	public readonly int AssistRewardPercentage;

	public readonly List<int> PayloadControlCoin;

	public readonly int PayloadCheckpointCoin;

	public readonly List<int> DragonCoin;

	public const int __ID__ = -1616044853;

	public GameModeConst(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ModeEconomicSwitch = _buf.ReadBool();
		ModeUPLEVELINTERVAL = _buf.ReadInt();
		ModeUPLEVELEXP = _buf.ReadInt();
		TimeAddCoinScoreInterval = _buf.ReadInt();
		TimeAddCoinScore = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		RoundVictoryAddCoin = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			RoundVictoryAddCoin.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		RoundFailureAddCoin = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			RoundFailureAddCoin.Add(item2);
		}
		KillCreditDuration = _buf.ReadInt();
		BotKillCreditDuration = _buf.ReadInt();
		AssistDuration = _buf.ReadInt();
		RoleAssCoinScore = _buf.ReadInt();
		ContinuousKillDuration = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		ContinuousKillDurationArray = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			ContinuousKillDurationArray.Add(item3);
		}
		MaxContinuousKill = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		KillRewardExtraAdd = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			KillRewardExtraAdd.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		KillRewardExtraCut = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			KillRewardExtraCut.Add(item5);
		}
		AssistRewardPercentage = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		PayloadControlCoin = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			PayloadControlCoin.Add(item6);
		}
		PayloadCheckpointCoin = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		DragonCoin = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			DragonCoin.Add(item7);
		}
	}

	public static GameModeConst DeserializeGameModeConst(ByteBuf _buf)
	{
		return new GameModeConst(_buf);
	}

	public override int GetTypeId()
	{
		return -1616044853;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ModeEconomicSwitch:" + ModeEconomicSwitch + ",ModeUPLEVELINTERVAL:" + ModeUPLEVELINTERVAL + ",ModeUPLEVELEXP:" + ModeUPLEVELEXP + ",timeAddCoinScoreInterval:" + TimeAddCoinScoreInterval + ",timeAddCoinScore:" + TimeAddCoinScore + ",roundVictoryAddCoin:" + StringUtil.CollectionToString(RoundVictoryAddCoin) + ",roundFailureAddCoin:" + StringUtil.CollectionToString(RoundFailureAddCoin) + ",killCreditDuration:" + KillCreditDuration + ",botKillCreditDuration:" + BotKillCreditDuration + ",assistDuration:" + AssistDuration + ",roleAssCoinScore:" + RoleAssCoinScore + ",ContinuousKillDuration:" + ContinuousKillDuration + ",ContinuousKillDurationArray:" + StringUtil.CollectionToString(ContinuousKillDurationArray) + ",MaxContinuousKill:" + MaxContinuousKill + ",KillRewardExtraAdd:" + StringUtil.CollectionToString(KillRewardExtraAdd) + ",KillRewardExtraCut:" + StringUtil.CollectionToString(KillRewardExtraCut) + ",AssistRewardPercentage:" + AssistRewardPercentage + ",PayloadControlCoin:" + StringUtil.CollectionToString(PayloadControlCoin) + ",PayloadCheckpointCoin:" + PayloadCheckpointCoin + ",DragonCoin:" + StringUtil.CollectionToString(DragonCoin) + ",}";
	}
}
