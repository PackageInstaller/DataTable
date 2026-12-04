using CSnap.UIFramework;

namespace CSnap.Client;

public class NewFunctionUnLockParamData : IParameterData
{
	public int funcOpenId;

	public int uiStyle;

	public NewFunctionUnLockParamData(int funcOpenId)
	{
		this.funcOpenId = funcOpenId;
	}
}
