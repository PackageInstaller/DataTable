using CSnap.UIFramework;

namespace Model;

public class ActivityParamData : IParameterData
{
	public int actId;

	public int param;

	public ActivityParamData(int actId)
	{
		this.actId = actId;
	}
}
