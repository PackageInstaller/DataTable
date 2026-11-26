using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetChangeBC : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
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

	[ProtoMember(2, Name = "pet_attr")]
	public HeroAttrInfo petAttr { get; set; }

	[ProtoMember(3, Name = "pet_full_attr")]
	public PetAttrInfo petFullAttr { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		if (petAttr != null)
		{
			ProtoFactory.Recycle(petAttr);
			petAttr = null;
		}
		if (petFullAttr != null)
		{
			ProtoFactory.Recycle(petFullAttr);
			petFullAttr = null;
		}
	}
}
