using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBatchControlOwnerChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "add_data")]
	public List<SCControlChangeByAdd> addDatas { get; } = new List<SCControlChangeByAdd>();

	[ProtoMember(2, Name = "del_data")]
	public List<SCControlChangeByDel> delDatas { get; } = new List<SCControlChangeByDel>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SCControlChangeByAdd addData in addDatas)
		{
			if (addData != null)
			{
				ProtoFactory.Recycle(addData);
			}
		}
		addDatas.Clear();
		foreach (SCControlChangeByDel delData in delDatas)
		{
			if (delData != null)
			{
				ProtoFactory.Recycle(delData);
			}
		}
		delDatas.Clear();
	}
}
