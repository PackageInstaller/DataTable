using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UD_LotteryReward : UIBaseData
{
	public List<LotteryCardPOD> rewards { get; private set; }

	public override void OnPoolReset()
	{
		rewards = null;
	}

	public static UD_LotteryReward Create(List<LotteryCardPOD> rewards)
	{
		UD_LotteryReward uD_LotteryReward = ClassPool<UD_LotteryReward>.Get();
		uD_LotteryReward.rewards = rewards;
		return uD_LotteryReward;
	}
}
