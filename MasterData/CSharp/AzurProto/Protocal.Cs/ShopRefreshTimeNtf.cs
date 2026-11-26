using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ShopRefreshTimeNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "data")]
	public List<ShopInfo> datas { get; } = new List<ShopInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ShopInfo data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
	}
}
