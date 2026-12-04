using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class LotteryData
{
	public int lotteryCid { get; private set; }

	public int todayCount { get; private set; }

	public void Update(LotteryPOD lotteryPOD)
	{
		lotteryCid = lotteryPOD.lotteryCid;
		todayCount = lotteryPOD.todayCount;
	}
}
