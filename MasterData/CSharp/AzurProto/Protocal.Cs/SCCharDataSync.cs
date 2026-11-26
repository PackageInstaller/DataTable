using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCCharDataSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__heroId;

	private uint? __pbn__typeId;

	[ProtoMember(1, Name = "hero_id")]
	public uint heroId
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

	[ProtoMember(2, Name = "type_id")]
	public uint typeId
	{
		get
		{
			return __pbn__typeId.GetValueOrDefault();
		}
		set
		{
			__pbn__typeId = value;
		}
	}

	[ProtoMember(3, Name = "record_id")]
	public uint[] recordIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroId(uint heroId)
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

	public void SetTypeId(uint typeId)
	{
		if (!ProtoPoolBase.CheckDefault(typeId))
		{
			this.typeId = typeId;
		}
	}

	public bool ShouldSerializeTypeId()
	{
		return __pbn__typeId.HasValue;
	}

	public void ResetTypeId()
	{
		__pbn__typeId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetTypeId();
		recordIds = null;
	}
}
