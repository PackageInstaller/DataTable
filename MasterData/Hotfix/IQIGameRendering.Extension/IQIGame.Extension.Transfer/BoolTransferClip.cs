namespace IQIGame.Extension.Transfer;

public class BoolTransferClip : DataTransferClipBase
{
	public bool value;

	public override TransferMixValue GetMixerValue()
	{
		return new TransferMixValue
		{
			bValue = value
		};
	}
}
