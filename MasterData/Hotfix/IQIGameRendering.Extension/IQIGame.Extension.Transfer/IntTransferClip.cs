namespace IQIGame.Extension.Transfer;

public class IntTransferClip : DataTransferClipBase
{
	public int value;

	public override TransferMixValue GetMixerValue()
	{
		return new TransferMixValue
		{
			iValue = value
		};
	}
}
