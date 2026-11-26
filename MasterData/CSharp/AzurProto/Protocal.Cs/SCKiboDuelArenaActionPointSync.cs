using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaActionPointSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__currentPoints;

	private int? __pbn__maxPoints;

	private ulong? __pbn__nextRecoverTime;

	[ProtoMember(1, Name = "current_points")]
	public int currentPoints
	{
		get
		{
			return __pbn__currentPoints.GetValueOrDefault();
		}
		set
		{
			__pbn__currentPoints = value;
		}
	}

	[ProtoMember(2, Name = "max_points")]
	public int maxPoints
	{
		get
		{
			return __pbn__maxPoints.GetValueOrDefault();
		}
		set
		{
			__pbn__maxPoints = value;
		}
	}

	[ProtoMember(3, Name = "next_recover_time")]
	public ulong nextRecoverTime
	{
		get
		{
			return __pbn__nextRecoverTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextRecoverTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurrentPoints(int currentPoints)
	{
		if (!ProtoPoolBase.CheckDefault(currentPoints))
		{
			this.currentPoints = currentPoints;
		}
	}

	public bool ShouldSerializeCurrentPoints()
	{
		return __pbn__currentPoints.HasValue;
	}

	public void ResetCurrentPoints()
	{
		__pbn__currentPoints = null;
	}

	public void SetMaxPoints(int maxPoints)
	{
		if (!ProtoPoolBase.CheckDefault(maxPoints))
		{
			this.maxPoints = maxPoints;
		}
	}

	public bool ShouldSerializeMaxPoints()
	{
		return __pbn__maxPoints.HasValue;
	}

	public void ResetMaxPoints()
	{
		__pbn__maxPoints = null;
	}

	public void SetNextRecoverTime(ulong nextRecoverTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextRecoverTime))
		{
			this.nextRecoverTime = nextRecoverTime;
		}
	}

	public bool ShouldSerializeNextRecoverTime()
	{
		return __pbn__nextRecoverTime.HasValue;
	}

	public void ResetNextRecoverTime()
	{
		__pbn__nextRecoverTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurrentPoints();
		ResetMaxPoints();
		ResetNextRecoverTime();
	}
}
