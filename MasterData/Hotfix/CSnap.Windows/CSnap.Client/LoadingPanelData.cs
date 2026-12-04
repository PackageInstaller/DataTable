using CSnap.UIFramework;

namespace CSnap.Client;

public class LoadingPanelData : IParameterData
{
	public float value;

	public LoadingPanelData(float param)
	{
		value = param;
	}
}
