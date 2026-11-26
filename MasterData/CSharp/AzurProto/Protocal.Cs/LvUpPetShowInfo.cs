using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class LvUpPetShowInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__oldLv;

	private uint? __pbn__oldExp;

	private uint? __pbn__nowLv;

	private uint? __pbn__nowExp;

	[ProtoMember(1, Name = "pet_guid")]
	public ulong petGuid
	{
		get
		{
			return __pbn__petGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__petGuid = value;
		}
	}

	[ProtoMember(2, Name = "old_lv")]
	public uint oldLv
	{
		get
		{
			return __pbn__oldLv.GetValueOrDefault();
		}
		set
		{
			__pbn__oldLv = value;
		}
	}

	[ProtoMember(3, Name = "old_exp")]
	public uint oldExp
	{
		get
		{
			return __pbn__oldExp.GetValueOrDefault();
		}
		set
		{
			__pbn__oldExp = value;
		}
	}

	[ProtoMember(4, Name = "now_lv")]
	public uint nowLv
	{
		get
		{
			return __pbn__nowLv.GetValueOrDefault();
		}
		set
		{
			__pbn__nowLv = value;
		}
	}

	[ProtoMember(5, Name = "now_exp")]
	public uint nowExp
	{
		get
		{
			return __pbn__nowExp.GetValueOrDefault();
		}
		set
		{
			__pbn__nowExp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetGuid(ulong petGuid)
	{
		if (!ProtoPoolBase.CheckDefault(petGuid))
		{
			this.petGuid = petGuid;
		}
	}

	public bool ShouldSerializePetGuid()
	{
		return __pbn__petGuid.HasValue;
	}

	public void ResetPetGuid()
	{
		__pbn__petGuid = null;
	}

	public void SetOldLv(uint oldLv)
	{
		if (!ProtoPoolBase.CheckDefault(oldLv))
		{
			this.oldLv = oldLv;
		}
	}

	public bool ShouldSerializeOldLv()
	{
		return __pbn__oldLv.HasValue;
	}

	public void ResetOldLv()
	{
		__pbn__oldLv = null;
	}

	public void SetOldExp(uint oldExp)
	{
		if (!ProtoPoolBase.CheckDefault(oldExp))
		{
			this.oldExp = oldExp;
		}
	}

	public bool ShouldSerializeOldExp()
	{
		return __pbn__oldExp.HasValue;
	}

	public void ResetOldExp()
	{
		__pbn__oldExp = null;
	}

	public void SetNowLv(uint nowLv)
	{
		if (!ProtoPoolBase.CheckDefault(nowLv))
		{
			this.nowLv = nowLv;
		}
	}

	public bool ShouldSerializeNowLv()
	{
		return __pbn__nowLv.HasValue;
	}

	public void ResetNowLv()
	{
		__pbn__nowLv = null;
	}

	public void SetNowExp(uint nowExp)
	{
		if (!ProtoPoolBase.CheckDefault(nowExp))
		{
			this.nowExp = nowExp;
		}
	}

	public bool ShouldSerializeNowExp()
	{
		return __pbn__nowExp.HasValue;
	}

	public void ResetNowExp()
	{
		__pbn__nowExp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetOldLv();
		ResetOldExp();
		ResetNowLv();
		ResetNowExp();
	}
}
