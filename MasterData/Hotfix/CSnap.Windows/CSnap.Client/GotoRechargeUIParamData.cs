using CSnap.UIFramework;

namespace CSnap.Client;

public class GotoRechargeUIParamData : IParameterData
{
	public int diff;

	public GotoRechargeUIParamData(int diff)
	{
		this.diff = diff;
	}
}
