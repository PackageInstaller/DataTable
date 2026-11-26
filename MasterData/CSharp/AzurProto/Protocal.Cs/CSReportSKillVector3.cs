using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSReportSKillVector3 : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tarId;

	private bool? __pbn__clear;

	[ProtoMember(1, Name = "skill_move_points")]
	public List<SkillMovePoint> skillMovePoints { get; } = new List<SkillMovePoint>();

	[ProtoMember(2, Name = "tar_id")]
	public ulong tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
		}
	}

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

	public void SetTarId(ulong tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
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
		foreach (SkillMovePoint skillMovePoint in skillMovePoints)
		{
			if (skillMovePoint != null)
			{
				ProtoFactory.Recycle(skillMovePoint);
			}
		}
		skillMovePoints.Clear();
		ResetTarId();
		ResetClear();
	}
}
