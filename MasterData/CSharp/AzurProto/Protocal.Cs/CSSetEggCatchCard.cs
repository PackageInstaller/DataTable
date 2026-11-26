using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetEggCatchCard : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eggGuid;

	private uint? __pbn__catchCardId;

	[ProtoMember(1, Name = "egg_guid")]
	public uint eggGuid
	{
		get
		{
			return __pbn__eggGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__eggGuid = value;
		}
	}

	[ProtoMember(2, Name = "catch_card_id")]
	public uint catchCardId
	{
		get
		{
			return __pbn__catchCardId.GetValueOrDefault();
		}
		set
		{
			__pbn__catchCardId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEggGuid(uint eggGuid)
	{
		if (!ProtoPoolBase.CheckDefault(eggGuid))
		{
			this.eggGuid = eggGuid;
		}
	}

	public bool ShouldSerializeEggGuid()
	{
		return __pbn__eggGuid.HasValue;
	}

	public void ResetEggGuid()
	{
		__pbn__eggGuid = null;
	}

	public void SetCatchCardId(uint catchCardId)
	{
		if (!ProtoPoolBase.CheckDefault(catchCardId))
		{
			this.catchCardId = catchCardId;
		}
	}

	public bool ShouldSerializeCatchCardId()
	{
		return __pbn__catchCardId.HasValue;
	}

	public void ResetCatchCardId()
	{
		__pbn__catchCardId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEggGuid();
		ResetCatchCardId();
	}
}
