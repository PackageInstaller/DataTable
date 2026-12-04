using CSnap.Core;

namespace CustomGamePlay;

public class SendCreateChainLightningRequest : BaseReliableMsg
{
	public FChainLightningModelInitParam FChainLightningModelInitParam;

	public override void OnReset()
	{
		FChainLightningModelInitParam = default;
	}
}
