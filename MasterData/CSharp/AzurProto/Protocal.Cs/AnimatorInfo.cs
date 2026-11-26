using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AnimatorInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetId;

	private float? __pbn__speed;

	[ProtoMember(1)]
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

	[ProtoMember(2, Name = "speed")]
	public float speed
	{
		get
		{
			return __pbn__speed.GetValueOrDefault();
		}
		set
		{
			__pbn__speed = value;
		}
	}

	[ProtoMember(3, Name = "stateInfo")]
	public List<AnimatorStateInfo> stateInfoes { get; } = new List<AnimatorStateInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetSpeed(float speed)
	{
		if (!ProtoPoolBase.CheckDefault(speed))
		{
			this.speed = speed;
		}
	}

	public bool ShouldSerializeSpeed()
	{
		return __pbn__speed.HasValue;
	}

	public void ResetSpeed()
	{
		__pbn__speed = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetId();
		ResetSpeed();
		foreach (AnimatorStateInfo stateInfo in stateInfoes)
		{
			if (stateInfo != null)
			{
				ProtoFactory.Recycle(stateInfo);
			}
		}
		stateInfoes.Clear();
	}
}
