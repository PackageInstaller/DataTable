namespace IQIGame.Extension.Transfer;

public class FloatTransferClip : DataTransferClipBase
{
	public float value;

	public override TransferMixValue GetMixerValue()
	{
		return new TransferMixValue
		{
			fValue = value
		};
	}
}
