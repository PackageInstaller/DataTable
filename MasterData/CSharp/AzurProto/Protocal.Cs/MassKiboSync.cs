using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MassKiboSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "records")]
	public List<MassKiboRecord> records { get; } = new List<MassKiboRecord>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MassKiboRecord record in records)
		{
			if (record != null)
			{
				ProtoFactory.Recycle(record);
			}
		}
		records.Clear();
	}
}
