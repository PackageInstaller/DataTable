using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMoveOrnament : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroId;

	private uint? __pbn__ornamentGuid;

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

	[ProtoMember(2, Name = "ornament_guid")]
	public uint ornamentGuid
	{
		get
		{
			return __pbn__ornamentGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__ornamentGuid = value;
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

	public void SetOrnamentGuid(uint ornamentGuid)
	{
		if (!ProtoPoolBase.CheckDefault(ornamentGuid))
		{
			this.ornamentGuid = ornamentGuid;
		}
	}

	public bool ShouldSerializeOrnamentGuid()
	{
		return __pbn__ornamentGuid.HasValue;
	}

	public void ResetOrnamentGuid()
	{
		__pbn__ornamentGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroId();
		ResetOrnamentGuid();
	}
}
