using CSnap.UIFramework;

namespace CSnap.Client;

public class SubpackageModeDownloadParam : IParameterData
{
	public int modeId;

	public int extraMapId;

	public SubpackageModeDownloadParam(int Id, int mapId)
	{
		modeId = Id;
		extraMapId = mapId;
	}
}
