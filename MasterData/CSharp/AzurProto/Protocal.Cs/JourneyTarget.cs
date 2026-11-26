using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class JourneyTarget : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__targetId;

	private uint? __pbn__targetRewardStatus;

	[ProtoMember(1, Name = "target_id")]
	public uint targetId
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

	[ProtoMember(2, Name = "target_progress")]
	public List<ProgressVal> targetProgresses { get; } = new List<ProgressVal>();

	[ProtoMember(3, Name = "target_reward_status")]
	public uint targetRewardStatus
	{
		get
		{
			return __pbn__targetRewardStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__targetRewardStatus = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetId(uint targetId)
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

	public void SetTargetRewardStatus(uint targetRewardStatus)
	{
		if (!ProtoPoolBase.CheckDefault(targetRewardStatus))
		{
			this.targetRewardStatus = targetRewardStatus;
		}
	}

	public bool ShouldSerializeTargetRewardStatus()
	{
		return __pbn__targetRewardStatus.HasValue;
	}

	public void ResetTargetRewardStatus()
	{
		__pbn__targetRewardStatus = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetId();
		foreach (ProgressVal targetProgress in targetProgresses)
		{
			if (targetProgress != null)
			{
				ProtoFactory.Recycle(targetProgress);
			}
		}
		targetProgresses.Clear();
		ResetTargetRewardStatus();
	}
}
