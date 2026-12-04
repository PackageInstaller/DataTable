using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_LotteryHistory : UIBaseData
{
	public int lotteryCid { get; private set; }

	public override void OnPoolReset()
	{
		lotteryCid = 0;
	}

	public static UD_LotteryHistory Create(int lotteryCid)
	{
		UD_LotteryHistory uD_LotteryHistory = ClassPool<UD_LotteryHistory>.Get();
		uD_LotteryHistory.lotteryCid = lotteryCid;
		return uD_LotteryHistory;
	}
}
