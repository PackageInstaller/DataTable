using CSnap.Core;

namespace CustomGamePlay;

public class SceneAMBAudioNotifyReliable : BaseReliableMsg
{
	public string AMBName;

	public override void OnReset()
	{
		AMBName = "";
	}
}
