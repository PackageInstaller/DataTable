using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CommonTimeConf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "data_list")]
	public List<CommonTimeId> dataLists { get; } = new List<CommonTimeId>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CommonTimeId dataList in dataLists)
		{
			if (dataList != null)
			{
				ProtoFactory.Recycle(dataList);
			}
		}
		dataLists.Clear();
	}
}
