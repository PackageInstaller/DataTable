using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetBoxInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "box_infos")]
	public List<PetBoxBaseInfo> boxInfos { get; } = new List<PetBoxBaseInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PetBoxBaseInfo boxInfo in boxInfos)
		{
			if (boxInfo != null)
			{
				ProtoFactory.Recycle(boxInfo);
			}
		}
		boxInfos.Clear();
	}
}
