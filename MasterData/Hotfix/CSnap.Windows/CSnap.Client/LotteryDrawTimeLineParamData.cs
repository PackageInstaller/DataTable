using CSnap.UIFramework;

namespace CSnap.Client;

public class LotteryDrawTimeLineParamData : IParameterData
{
	public bool isMainReward;

	public LotteryDrawTimeLineParamData(bool isMainReward)
	{
		this.isMainReward = isMainReward;
	}
}
