using CSnap.UIFramework;

namespace CSnap.Client;

public class WaitPanelParamData : IParameterData
{
	public WaitPanelType type;

	public int CountdownTime;

	public WaitTriggerTypes triggerType;

	public WaitPanelParamData(WaitPanelType wtype, WaitTriggerTypes tType, int countdownTime = 30)
	{
		type = wtype;
		CountdownTime = countdownTime;
		triggerType = tType;
	}

	public WaitPanelParamData(WaitPanelType wtype, int countdownTime = 30)
	{
		type = wtype;
		CountdownTime = countdownTime;
	}
}
