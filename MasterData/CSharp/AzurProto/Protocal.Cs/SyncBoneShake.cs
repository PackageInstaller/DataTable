using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncBoneShake : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1)]
	public List<BoneShake> boneShakes { get; } = new List<BoneShake>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BoneShake boneShake in boneShakes)
		{
			if (boneShake != null)
			{
				ProtoFactory.Recycle(boneShake);
			}
		}
		boneShakes.Clear();
	}
}
