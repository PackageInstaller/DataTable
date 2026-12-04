using CSnap.Core;

namespace CustomGamePlay;

public class SceneBGMAudioNotifyReliable : BaseReliableMsg
{
	public string BGMName;

	public override void OnReset()
	{
		BGMName = "";
	}
}
