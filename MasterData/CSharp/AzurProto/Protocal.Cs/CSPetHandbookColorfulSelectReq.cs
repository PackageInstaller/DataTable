using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetHandbookColorfulSelectReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__petId;

	private uint? __pbn__colorfulId;

	[ProtoMember(1, Name = "pet_id")]
	public uint petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(2, Name = "colorful_id")]
	public uint colorfulId
	{
		get
		{
			return __pbn__colorfulId.GetValueOrDefault();
		}
		set
		{
			__pbn__colorfulId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetId(uint petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetColorfulId(uint colorfulId)
	{
		if (!ProtoPoolBase.CheckDefault(colorfulId))
		{
			this.colorfulId = colorfulId;
		}
	}

	public bool ShouldSerializeColorfulId()
	{
		return __pbn__colorfulId.HasValue;
	}

	public void ResetColorfulId()
	{
		__pbn__colorfulId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetId();
		ResetColorfulId();
	}
}
