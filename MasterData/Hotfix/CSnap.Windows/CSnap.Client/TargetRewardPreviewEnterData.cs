using CSnap.UIFramework;

namespace CSnap.Client;

public class TargetRewardPreviewEnterData : IParameterData
{
	public bool PVPMode;

	public TargetRewardPreviewEnterData(bool pvpMode)
	{
		PVPMode = pvpMode;
	}
}
