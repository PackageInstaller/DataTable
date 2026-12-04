using CSnap.UIFramework;

namespace Model;

public class StoreScoreParamData : IParameterData
{
	public int type;

	public StoreScoreParamData(int type)
	{
		this.type = type;
	}
}
