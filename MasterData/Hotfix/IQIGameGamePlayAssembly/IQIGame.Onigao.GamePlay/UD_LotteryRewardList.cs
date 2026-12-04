using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UD_LotteryRewardList : UIBaseData
{
	public List<LotteryCardPOD> results { get; private set; }

	public override void OnPoolReset()
	{
		results = null;
	}

	public static UD_LotteryRewardList Create(List<LotteryCardPOD> results)
	{
		UD_LotteryRewardList uD_LotteryRewardList = ClassPool<UD_LotteryRewardList>.Get();
		uD_LotteryRewardList.results = results;
		return uD_LotteryRewardList;
	}

	public void Put2Pool()
	{
		ClassPool<UD_LotteryRewardList>.Put(this);
	}
}
