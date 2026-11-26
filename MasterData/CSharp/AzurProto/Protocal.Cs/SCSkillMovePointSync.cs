using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCSkillMovePointSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private bool? __pbn__clear;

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

	[ProtoMember(2, Name = "skill_move_points")]
	public List<SkillMovePoint> skillMovePoints { get; } = new List<SkillMovePoint>();

	[ProtoMember(3, Name = "clear")]
	public bool clear
	{
		get
		{
			return __pbn__clear == true;
		}
		set
		{
			__pbn__clear = value;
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

	public void SetClear(bool clear)
	{
		if (!ProtoPoolBase.CheckDefault(clear))
		{
			this.clear = clear;
		}
	}

	public bool ShouldSerializeClear()
	{
		return __pbn__clear.HasValue;
	}

	public void ResetClear()
	{
		__pbn__clear = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		foreach (SkillMovePoint skillMovePoint in skillMovePoints)
		{
			if (skillMovePoint != null)
			{
				ProtoFactory.Recycle(skillMovePoint);
			}
		}
		skillMovePoints.Clear();
		ResetClear();
	}
}
