using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCClientQueryObjInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "data_list")]
	public List<ClientQueryData> dataLists { get; } = new List<ClientQueryData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ClientQueryData dataList in dataLists)
		{
			if (dataList != null)
			{
				ProtoFactory.Recycle(dataList);
			}
		}
		dataLists.Clear();
	}
}
