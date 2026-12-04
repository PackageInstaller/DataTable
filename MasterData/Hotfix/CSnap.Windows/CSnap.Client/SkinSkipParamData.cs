using CSnap.UIFramework;

namespace CSnap.Client;

public class SkinSkipParamData : IParameterData
{
	public int _uiType;

	public SkinSkipParamData(int uiType)
	{
		_uiType = uiType;
	}
}
