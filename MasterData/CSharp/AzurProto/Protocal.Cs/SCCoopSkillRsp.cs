using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCCoopSkillRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private bool? __pbn__success;

	private ulong? __pbn__targetId;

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

	[ProtoMember(2, Name = "success")]
	public bool success
	{
		get
		{
			return __pbn__success == true;
		}
		set
		{
			__pbn__success = value;
		}
	}

	[ProtoMember(3, Name = "pass_unit_units")]
	public List<CSCoopSkillUnit> passUnitUnits { get; } = new List<CSCoopSkillUnit>();

	[ProtoMember(4, Name = "target_id")]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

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

	public void SetSuccess(bool success)
	{
		if (!ProtoPoolBase.CheckDefault(success))
		{
			this.success = success;
		}
	}

	public bool ShouldSerializeSuccess()
	{
		return __pbn__success.HasValue;
	}

	public void ResetSuccess()
	{
		__pbn__success = null;
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetSuccess();
		foreach (CSCoopSkillUnit passUnitUnit in passUnitUnits)
		{
			if (passUnitUnit != null)
			{
				ProtoFactory.Recycle(passUnitUnit);
			}
		}
		passUnitUnits.Clear();
		ResetTargetId();
	}
}
