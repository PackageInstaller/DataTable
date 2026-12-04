using CSnap.UIFramework;

namespace CSnap.Client;

public class BDRoleInfoPanelData : IParameterData
{
	public int roleId;

	public BDRoleInfoPanelData(int roleId)
	{
		this.roleId = roleId;
	}
}
