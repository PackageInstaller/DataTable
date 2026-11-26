using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChargeHp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curHp;

	private uint? __pbn__addHp;

	private ulong? __pbn__heroId;

	[ProtoMember(1, Name = "cur_hp")]
	public uint curHp
	{
		get
		{
			return __pbn__curHp.GetValueOrDefault();
		}
		set
		{
			__pbn__curHp = value;
		}
	}

	[ProtoMember(2, Name = "add_hp")]
	public uint addHp
	{
		get
		{
			return __pbn__addHp.GetValueOrDefault();
		}
		set
		{
			__pbn__addHp = value;
		}
	}

	[ProtoMember(3, Name = "hero_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurHp(uint curHp)
	{
		if (!ProtoPoolBase.CheckDefault(curHp))
		{
			this.curHp = curHp;
		}
	}

	public bool ShouldSerializeCurHp()
	{
		return __pbn__curHp.HasValue;
	}

	public void ResetCurHp()
	{
		__pbn__curHp = null;
	}

	public void SetAddHp(uint addHp)
	{
		if (!ProtoPoolBase.CheckDefault(addHp))
		{
			this.addHp = addHp;
		}
	}

	public bool ShouldSerializeAddHp()
	{
		return __pbn__addHp.HasValue;
	}

	public void ResetAddHp()
	{
		__pbn__addHp = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurHp();
		ResetAddHp();
		ResetHeroId();
	}
}
