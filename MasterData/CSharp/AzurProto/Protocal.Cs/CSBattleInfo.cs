using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBattleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__opTime;

	private ulong? __pbn__opTick;

	[ProtoMember(1, Name = "op_time")]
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

	[ProtoMember(2, Name = "op_tick")]
	public ulong opTick
	{
		get
		{
			return __pbn__opTick.GetValueOrDefault();
		}
		set
		{
			__pbn__opTick = value;
		}
	}

	[ProtoMember(3, Name = "element_info")]
	public BufChgInfo elementInfo { get; set; }

	[ProtoMember(4, Name = "hurt_info")]
	public HurtInfo hurtInfo { get; set; }

	[ProtoMember(5, Name = "skill_info")]
	public BattleSkillInfo skillInfo { get; set; }

	[ProtoMember(6, Name = "entity_info")]
	public BattleEntityInfo entityInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetOpTick(ulong opTick)
	{
		if (!ProtoPoolBase.CheckDefault(opTick))
		{
			this.opTick = opTick;
		}
	}

	public bool ShouldSerializeOpTick()
	{
		return __pbn__opTick.HasValue;
	}

	public void ResetOpTick()
	{
		__pbn__opTick = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOpTime();
		ResetOpTick();
		if (elementInfo != null)
		{
			ProtoFactory.Recycle(elementInfo);
			elementInfo = null;
		}
		if (hurtInfo != null)
		{
			ProtoFactory.Recycle(hurtInfo);
			hurtInfo = null;
		}
		if (skillInfo != null)
		{
			ProtoFactory.Recycle(skillInfo);
			skillInfo = null;
		}
		if (entityInfo != null)
		{
			ProtoFactory.Recycle(entityInfo);
			entityInfo = null;
		}
	}
}
