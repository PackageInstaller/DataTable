using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetDuelAreaInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__exp;

	private uint? __pbn__lvl;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "exp")]
	public uint exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	[ProtoMember(3, Name = "lvl")]
	public uint lvl
	{
		get
		{
			return __pbn__lvl.GetValueOrDefault();
		}
		set
		{
			__pbn__lvl = value;
		}
	}

	[ProtoMember(4, Name = "got_lvl_reward")]
	public uint[] gotLvlRewards { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetExp(uint exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public void SetLvl(uint lvl)
	{
		if (!ProtoPoolBase.CheckDefault(lvl))
		{
			this.lvl = lvl;
		}
	}

	public bool ShouldSerializeLvl()
	{
		return __pbn__lvl.HasValue;
	}

	public void ResetLvl()
	{
		__pbn__lvl = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetExp();
		ResetLvl();
		gotLvlRewards = null;
	}
}
