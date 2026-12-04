using CSnap.UIFramework;

namespace CSnap.Client;

public class UIRoleControllerData : IParameterData
{
	public int roleId;

	public UIRoleControllerData(int id)
	{
		roleId = id;
	}
}
