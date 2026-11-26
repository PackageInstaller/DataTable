using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class NestSettlementEndData : IClass
{
	public ulong PlayerId;

	public int Score;

	public int TeamScore;

	public List<CommonItem> PassRewards = new List<CommonItem>();

	public List<CommonItem> CaptainRewards = new List<CommonItem>();

	public List<CommonItem> MvpRewards = new List<CommonItem>();

	public List<CommonItem> ExtraRewards = new List<CommonItem>();

	public ECatchType CatchType;

	public PetData petData;

	public bool IsNpc;

	public bool IsSetData;

	public int CurrentData;

	public ulong MvpPlayerId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void CopyFrom(NestSettlementEndData data)
	{
		PlayerId = data.PlayerId;
		Score = data.Score;
		TeamScore = data.TeamScore;
		PassRewards.Clear();
		CaptainRewards.Clear();
		MvpRewards.Clear();
		CaptainRewards.AddRange(data.CaptainRewards);
		PassRewards.AddRange(data.PassRewards);
		MvpRewards.AddRange(data.MvpRewards);
		ExtraRewards.AddRange(data.ExtraRewards);
		petData = data.petData;
		CatchType = data.CatchType;
		IsNpc = data.IsNpc;
		IsSetData = data.IsSetData;
		CurrentData = data.CurrentData;
		MvpPlayerId = data.MvpPlayerId;
	}

	public void OnReset()
	{
		PlayerId = 0uL;
		Score = 0;
		TeamScore = 0;
		PassRewards.Clear();
		CaptainRewards.Clear();
		MvpRewards.Clear();
		ExtraRewards.Clear();
		CatchType = ECatchType.NoCatch;
		IsNpc = false;
		IsSetData = false;
		MvpPlayerId = 0uL;
	}
}
