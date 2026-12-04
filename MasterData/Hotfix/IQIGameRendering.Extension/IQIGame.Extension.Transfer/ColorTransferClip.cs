using UnityEngine;

namespace IQIGame.Extension.Transfer;

public class ColorTransferClip : DataTransferClipBase
{
	public Color value = Color.white;

	public override TransferMixValue GetMixerValue()
	{
		return new TransferMixValue
		{
			cValue = value
		};
	}
}
