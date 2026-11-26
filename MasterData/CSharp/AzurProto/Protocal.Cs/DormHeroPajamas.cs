using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DormHeroPajamas : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__pajamasItemid;

	[ProtoMember(1, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(2, Name = "pajamas_itemid")]
	public uint pajamasItemid
	{
		get
		{
			return __pbn__pajamasItemid.GetValueOrDefault();
		}
		set
		{
			__pbn__pajamasItemid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public void SetPajamasItemid(uint pajamasItemid)
	{
		if (!ProtoPoolBase.CheckDefault(pajamasItemid))
		{
			this.pajamasItemid = pajamasItemid;
		}
	}

	public bool ShouldSerializePajamasItemid()
	{
		return __pbn__pajamasItemid.HasValue;
	}

	public void ResetPajamasItemid()
	{
		__pbn__pajamasItemid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetPajamasItemid();
	}
}
