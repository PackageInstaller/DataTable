using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace IQIGame.Extension.Transfer;

public class MaterialTransferClip : DataTransferClipBase
{
	public Material value;

	public MaterialTransferTrack parentTrack;

	[SerializeField]
	private List<MaterialProps> modifyProperties;

	public override TransferMixValue GetMixerValue()
	{
		return new TransferMixValue
		{
			usingMaterial = value,
			materialProperties = modifyProperties?.ToList()
		};
	}
}
