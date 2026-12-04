using UnityEngine;

namespace IQIGame.Extension.Transfer;

public class TextureTransferClip : DataTransferClipBase
{
	public Texture value;

	public override TransferMixValue GetMixerValue()
	{
		return new TransferMixValue
		{
			tValue = value
		};
	}
}
