using CSnap.UIFramework;

namespace CSnap.Client;

public class InfoHintParamData : IParameterData
{
	public int id;

	public int param;

	public InfoHintParamData(int id)
	{
		this.id = id;
	}
}
