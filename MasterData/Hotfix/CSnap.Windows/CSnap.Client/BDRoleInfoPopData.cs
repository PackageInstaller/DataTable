using CSnap.UIFramework;

namespace CSnap.Client;

public class BDRoleInfoPopData : IParameterData
{
	public int skillPassiveSetId;

	public BDRoleInfoPopData(int skillPassiveSetId)
	{
		this.skillPassiveSetId = skillPassiveSetId;
	}
}
