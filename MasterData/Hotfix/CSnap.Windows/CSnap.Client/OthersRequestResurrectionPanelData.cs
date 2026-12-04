using CSnap.UIFramework;

namespace CSnap.Client;

public class OthersRequestResurrectionPanelData : IParameterData
{
	public uint roleId;

	public uint rescuedNeedIconNum;

	public OthersRequestResurrectionPanelData(uint id, uint num)
	{
		roleId = id;
		rescuedNeedIconNum = num;
	}
}
