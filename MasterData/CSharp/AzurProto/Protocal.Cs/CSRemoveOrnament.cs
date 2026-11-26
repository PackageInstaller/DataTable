using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRemoveOrnament : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__type;

	private bool? __pbn__removeAll;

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

	[ProtoMember(2, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(3, Name = "remove_all")]
	public bool removeAll
	{
		get
		{
			return __pbn__removeAll == true;
		}
		set
		{
			__pbn__removeAll = value;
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

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetRemoveAll(bool removeAll)
	{
		if (!ProtoPoolBase.CheckDefault(removeAll))
		{
			this.removeAll = removeAll;
		}
	}

	public bool ShouldSerializeRemoveAll()
	{
		return __pbn__removeAll.HasValue;
	}

	public void ResetRemoveAll()
	{
		__pbn__removeAll = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetType();
		ResetRemoveAll();
	}
}
