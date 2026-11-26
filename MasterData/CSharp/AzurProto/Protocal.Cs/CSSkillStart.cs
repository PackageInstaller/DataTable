using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSkillStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private ulong? __pbn__opTime;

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

	[ProtoMember(2, Name = "skill")]
	public SkillInfo skill { get; set; }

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

	[ProtoMember(4, Name = "verify_info")]
	public BattleVerifyInfo verifyInfo { get; set; }

	[ProtoMember(5, Name = "ace_data_4")]
	public AceAntiData4 aceData4 { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		if (skill != null)
		{
			ProtoFactory.Recycle(skill);
			skill = null;
		}
		ResetOpTime();
		if (verifyInfo != null)
		{
			ProtoFactory.Recycle(verifyInfo);
			verifyInfo = null;
		}
		if (aceData4 != null)
		{
			ProtoFactory.Recycle(aceData4);
			aceData4 = null;
		}
	}
}
