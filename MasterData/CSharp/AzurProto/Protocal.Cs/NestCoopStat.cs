using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopStat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "damage_record")]
	public List<NestCoopDamagRecord> damageRecords { get; } = new List<NestCoopDamagRecord>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NestCoopDamagRecord damageRecord in damageRecords)
		{
			if (damageRecord != null)
			{
				ProtoFactory.Recycle(damageRecord);
			}
		}
		damageRecords.Clear();
	}
}
