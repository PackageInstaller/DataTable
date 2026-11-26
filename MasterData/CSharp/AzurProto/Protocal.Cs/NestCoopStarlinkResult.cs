using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopStarlinkResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__playerId;

	private NestCoopStarlinkStatus? __pbn__result;

	private uint? __pbn__petCatchItem;

	[ProtoMember(1, Name = "player_id")]
	public int playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(2, Name = "result")]
	[DefaultValue(NestCoopStarlinkStatus.NcslsNone)]
	public NestCoopStarlinkStatus result
	{
		get
		{
			return __pbn__result.GetValueOrDefault();
		}
		set
		{
			__pbn__result = value;
		}
	}

	[ProtoMember(3, Name = "pet_info")]
	public PetbaseInfo petInfo { get; set; }

	[ProtoMember(4, Name = "pet_catch_item")]
	public uint petCatchItem
	{
		get
		{
			return __pbn__petCatchItem.GetValueOrDefault();
		}
		set
		{
			__pbn__petCatchItem = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(int playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetResult(NestCoopStarlinkStatus result)
	{
		if (!ProtoPoolBase.CheckDefault(in result))
		{
			this.result = result;
		}
	}

	public bool ShouldSerializeResult()
	{
		return __pbn__result.HasValue;
	}

	public void ResetResult()
	{
		__pbn__result = null;
	}

	public void SetPetCatchItem(uint petCatchItem)
	{
		if (!ProtoPoolBase.CheckDefault(petCatchItem))
		{
			this.petCatchItem = petCatchItem;
		}
	}

	public bool ShouldSerializePetCatchItem()
	{
		return __pbn__petCatchItem.HasValue;
	}

	public void ResetPetCatchItem()
	{
		__pbn__petCatchItem = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetResult();
		if (petInfo != null)
		{
			ProtoFactory.Recycle(petInfo);
			petInfo = null;
		}
		ResetPetCatchItem();
	}
}
