using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SyncDamageText : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1)]
	public List<DamageTextInfo> damageTextInfos { get; } = new List<DamageTextInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (DamageTextInfo damageTextInfo in damageTextInfos)
		{
			if (damageTextInfo != null)
			{
				ProtoFactory.Recycle(damageTextInfo);
			}
		}
		damageTextInfos.Clear();
	}
}
