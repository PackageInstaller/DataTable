using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCreateSummon : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private ulong? __pbn__opTime;

	private ulong? __pbn__ownerUnitId;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2, Name = "summon_info")]
	public SummonInfo summonInfo { get; set; }

	[ProtoMember(3, Name = "op_time")]
	public ulong opTime
	{
		get
		{
			return __pbn__opTime.GetValueOrDefault();
		}
		set
		{
			__pbn__opTime = value;
		}
	}

	[ProtoMember(4, Name = "owner_unit_id")]
	public ulong ownerUnitId
	{
		get
		{
			return __pbn__ownerUnitId.GetValueOrDefault();
		}
		set
		{
			__pbn__ownerUnitId = value;
		}
	}

	[ProtoMember(5, Name = "verify_info")]
	public BattleVerifyInfo verifyInfo { get; set; }

	[ProtoMember(6, Name = "cli_ctr_data")]
	public CliSummonControlData cliCtrData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public void SetOpTime(ulong opTime)
	{
		if (!ProtoPoolBase.CheckDefault(opTime))
		{
			this.opTime = opTime;
		}
	}

	public bool ShouldSerializeOpTime()
	{
		return __pbn__opTime.HasValue;
	}

	public void ResetOpTime()
	{
		__pbn__opTime = null;
	}

	public void SetOwnerUnitId(ulong ownerUnitId)
	{
		if (!ProtoPoolBase.CheckDefault(ownerUnitId))
		{
			this.ownerUnitId = ownerUnitId;
		}
	}

	public bool ShouldSerializeOwnerUnitId()
	{
		return __pbn__ownerUnitId.HasValue;
	}

	public void ResetOwnerUnitId()
	{
		__pbn__ownerUnitId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		if (summonInfo != null)
		{
			ProtoFactory.Recycle(summonInfo);
			summonInfo = null;
		}
		ResetOpTime();
		ResetOwnerUnitId();
		if (verifyInfo != null)
		{
			ProtoFactory.Recycle(verifyInfo);
			verifyInfo = null;
		}
		if (cliCtrData != null)
		{
			ProtoFactory.Recycle(cliCtrData);
			cliCtrData = null;
		}
	}
}
