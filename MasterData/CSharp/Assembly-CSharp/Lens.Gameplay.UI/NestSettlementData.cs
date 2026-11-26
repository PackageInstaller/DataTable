using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class NestSettlementData : UIOptions
{
	public bool IsMulti;

	public float UseTime;

	public ulong MvpPlayerId;

	public int CommonCoinReward;

	public int MvpCoinReward;

	public int LeaderCoinReward;

	public int CurrentLimit;

	public int MaxLimit;

	public List<CommonItem> EntrustRewards = new List<CommonItem>();

	public List<NestSettlementPlayerData> PlayerData;

	public Action EndAction;

	public override void OnReset()
	{
		base.OnReset();
		IsMulti = false;
		UseTime = 0f;
		CommonCoinReward = 0;
		MvpCoinReward = 0;
		LeaderCoinReward = 0;
		CurrentLimit = 0;
		MaxLimit = 0;
		EntrustRewards.Clear();
	}
}
