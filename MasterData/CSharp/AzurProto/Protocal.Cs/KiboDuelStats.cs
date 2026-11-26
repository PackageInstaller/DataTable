using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelStats : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "damage_record")]
	public List<KiboDuelDamagRecord> damageRecords { get; } = new List<KiboDuelDamagRecord>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboDuelDamagRecord damageRecord in damageRecords)
		{
			if (damageRecord != null)
			{
				ProtoFactory.Recycle(damageRecord);
			}
		}
		damageRecords.Clear();
	}
}
