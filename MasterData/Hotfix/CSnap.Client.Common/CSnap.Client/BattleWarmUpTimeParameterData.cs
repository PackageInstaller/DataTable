using CSnap.UIFramework;

namespace CSnap.Client;

public class BattleWarmUpTimeParameterData : IParameterData
{
	public float endTime;

	public float totalTime;

	public BattleWarmUpTimeParameterData(float endTime, float totalTime)
	{
		this.endTime = endTime;
		this.totalTime = totalTime;
	}
}
