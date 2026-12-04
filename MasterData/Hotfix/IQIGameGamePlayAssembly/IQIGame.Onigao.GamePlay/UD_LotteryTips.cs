using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_LotteryTips : UIBaseData
{
	public int lotteryCid { get; private set; }

	public override void OnPoolReset()
	{
		lotteryCid = 0;
	}

	public static UD_LotteryTips Create(int lotteryCid)
	{
		UD_LotteryTips uD_LotteryTips = ClassPool<UD_LotteryTips>.Get();
		uD_LotteryTips.lotteryCid = lotteryCid;
		return uD_LotteryTips;
	}
}
