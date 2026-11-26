using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCInQueue : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__queuePos;

	private float? __pbn__queueSpeed;

	[ProtoMember(1, Name = "queue_pos")]
	public uint queuePos
	{
		get
		{
			return __pbn__queuePos.GetValueOrDefault();
		}
		set
		{
			__pbn__queuePos = value;
		}
	}

	[ProtoMember(2, Name = "queue_speed")]
	public float queueSpeed
	{
		get
		{
			return __pbn__queueSpeed.GetValueOrDefault();
		}
		set
		{
			__pbn__queueSpeed = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetQueuePos(uint queuePos)
	{
		if (!ProtoPoolBase.CheckDefault(queuePos))
		{
			this.queuePos = queuePos;
		}
	}

	public bool ShouldSerializeQueuePos()
	{
		return __pbn__queuePos.HasValue;
	}

	public void ResetQueuePos()
	{
		__pbn__queuePos = null;
	}

	public void SetQueueSpeed(float queueSpeed)
	{
		if (!ProtoPoolBase.CheckDefault(queueSpeed))
		{
			this.queueSpeed = queueSpeed;
		}
	}

	public bool ShouldSerializeQueueSpeed()
	{
		return __pbn__queueSpeed.HasValue;
	}

	public void ResetQueueSpeed()
	{
		__pbn__queueSpeed = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetQueuePos();
		ResetQueueSpeed();
	}
}
