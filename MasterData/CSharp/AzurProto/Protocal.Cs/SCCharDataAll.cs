using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCCharDataAll : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "heros_char_data")]
	public List<SCCharDataRsp> herosCharDatas { get; } = new List<SCCharDataRsp>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SCCharDataRsp herosCharData in herosCharDatas)
		{
			if (herosCharData != null)
			{
				ProtoFactory.Recycle(herosCharData);
			}
		}
		herosCharDatas.Clear();
	}
}
