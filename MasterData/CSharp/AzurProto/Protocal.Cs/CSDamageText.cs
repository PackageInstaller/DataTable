using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSDamageText : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__attackUid;

	[ProtoMember(1)]
	public List<DamageTextInfo> damageTextInfos { get; } = new List<DamageTextInfo>();

	[ProtoMember(2, Name = "attack_uid")]
	public ulong attackUid
	{
		get
		{
			return __pbn__attackUid.GetValueOrDefault();
		}
		set
		{
			__pbn__attackUid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttackUid(ulong attackUid)
	{
		if (!ProtoPoolBase.CheckDefault(attackUid))
		{
			this.attackUid = attackUid;
		}
	}

	public bool ShouldSerializeAttackUid()
	{
		return __pbn__attackUid.HasValue;
	}

	public void ResetAttackUid()
	{
		__pbn__attackUid = null;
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
		ResetAttackUid();
	}
}
