using UnityEngine;

namespace IQIGame.Extension.Transfer;

public class VectorTransferClip : DataTransferClipBase
{
	public Vector4 value;

	public override TransferMixValue GetMixerValue()
	{
		return new TransferMixValue
		{
			vValue = value
		};
	}
}
