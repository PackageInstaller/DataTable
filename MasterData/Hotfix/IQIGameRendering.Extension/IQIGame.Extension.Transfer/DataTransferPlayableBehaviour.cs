using System;
using UnityEngine.Playables;

namespace IQIGame.Extension.Transfer;

[Serializable]
public class DataTransferPlayableBehaviour : PlayableBehaviour
{
	public TransferMixValue MixValue { get; private set; }

	public void SetMixer(TransferMixValue value)
	{
		MixValue = value;
	}
}
