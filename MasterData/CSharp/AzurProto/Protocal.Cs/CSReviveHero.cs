using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSReviveHero : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroUuid;

	private uint? __pbn__reviveVal;

	[ProtoMember(1, Name = "hero_uuid")]
	public ulong heroUuid
	{
		get
		{
			return __pbn__heroUuid.GetValueOrDefault();
		}
		set
		{
			__pbn__heroUuid = value;
		}
	}

	[ProtoMember(2, Name = "revive_val")]
	public uint reviveVal
	{
		get
		{
			return __pbn__reviveVal.GetValueOrDefault();
		}
		set
		{
			__pbn__reviveVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroUuid(ulong heroUuid)
	{
		if (!ProtoPoolBase.CheckDefault(heroUuid))
		{
			this.heroUuid = heroUuid;
		}
	}

	public bool ShouldSerializeHeroUuid()
	{
		return __pbn__heroUuid.HasValue;
	}

	public void ResetHeroUuid()
	{
		__pbn__heroUuid = null;
	}

	public void SetReviveVal(uint reviveVal)
	{
		if (!ProtoPoolBase.CheckDefault(reviveVal))
		{
			this.reviveVal = reviveVal;
		}
	}

	public bool ShouldSerializeReviveVal()
	{
		return __pbn__reviveVal.HasValue;
	}

	public void ResetReviveVal()
	{
		__pbn__reviveVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroUuid();
		ResetReviveVal();
	}
}
