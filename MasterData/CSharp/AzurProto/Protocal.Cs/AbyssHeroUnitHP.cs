using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AbyssHeroUnitHP : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__index;

	private uint? __pbn__hp;

	private uint? __pbn__petHp;

	[ProtoMember(1, Name = "index")]
	public uint index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(2, Name = "hero")]
	public CSWearPet hero { get; set; }

	[ProtoMember(3, Name = "hp")]
	public uint hp
	{
		get
		{
			return __pbn__hp.GetValueOrDefault();
		}
		set
		{
			__pbn__hp = value;
		}
	}

	[ProtoMember(4, Name = "pet_hp")]
	public uint petHp
	{
		get
		{
			return __pbn__petHp.GetValueOrDefault();
		}
		set
		{
			__pbn__petHp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIndex(uint index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public void SetHp(uint hp)
	{
		if (!ProtoPoolBase.CheckDefault(hp))
		{
			this.hp = hp;
		}
	}

	public bool ShouldSerializeHp()
	{
		return __pbn__hp.HasValue;
	}

	public void ResetHp()
	{
		__pbn__hp = null;
	}

	public void SetPetHp(uint petHp)
	{
		if (!ProtoPoolBase.CheckDefault(petHp))
		{
			this.petHp = petHp;
		}
	}

	public bool ShouldSerializePetHp()
	{
		return __pbn__petHp.HasValue;
	}

	public void ResetPetHp()
	{
		__pbn__petHp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIndex();
		if (hero != null)
		{
			ProtoFactory.Recycle(hero);
			hero = null;
		}
		ResetHp();
		ResetPetHp();
	}
}
