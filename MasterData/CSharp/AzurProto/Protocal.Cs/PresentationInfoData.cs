using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PresentationInfoData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "dissolve")]
	public DissolveEntityMsg dissolve { get; set; }

	[ProtoMember(2, Name = "prefab_effect")]
	public List<SetPrefabEffectActiveMsg> prefabEffects { get; } = new List<SetPrefabEffectActiveMsg>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (dissolve != null)
		{
			ProtoFactory.Recycle(dissolve);
			dissolve = null;
		}
		foreach (SetPrefabEffectActiveMsg prefabEffect in prefabEffects)
		{
			if (prefabEffect != null)
			{
				ProtoFactory.Recycle(prefabEffect);
			}
		}
		prefabEffects.Clear();
	}
}
