using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rotationId;

	private uint? __pbn__rotationModeEndTime;

	private uint? __pbn__maxRotation3starCount;

	private bool? __pbn__inheritNotifyFlag;

	private uint? __pbn__rotationRemindMailSentRotationId;

	private AbyssModeType? __pbn__lastChallengeMode;

	[ProtoMember(1, Name = "newer_mode_info")]
	public List<AbyssLevelInfo> newerModeInfoes { get; } = new List<AbyssLevelInfo>();

	[ProtoMember(2, Name = "newer_star_reward_info")]
	public AbyssStarRewardInfo newerStarRewardInfo { get; set; }

	[ProtoMember(3, Name = "persistent_mode_info")]
	public List<AbyssLevelInfo> persistentModeInfoes { get; } = new List<AbyssLevelInfo>();

	[ProtoMember(4, Name = "persistent_star_reward_info")]
	public AbyssStarRewardInfo persistentStarRewardInfo { get; set; }

	[ProtoMember(5, Name = "rotation_mode_info")]
	public List<AbyssLevelInfo> rotationModeInfoes { get; } = new List<AbyssLevelInfo>();

	[ProtoMember(6, Name = "rotation_star_reward_info")]
	public AbyssStarRewardInfo rotationStarRewardInfo { get; set; }

	[ProtoMember(7, Name = "rotation_id")]
	public uint rotationId
	{
		get
		{
			return __pbn__rotationId.GetValueOrDefault();
		}
		set
		{
			__pbn__rotationId = value;
		}
	}

	[ProtoMember(8, Name = "rotation_mode_end_time")]
	public uint rotationModeEndTime
	{
		get
		{
			return __pbn__rotationModeEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__rotationModeEndTime = value;
		}
	}

	[ProtoMember(9, Name = "max_rotation_3star_count")]
	public uint maxRotation3starCount
	{
		get
		{
			return __pbn__maxRotation3starCount.GetValueOrDefault();
		}
		set
		{
			__pbn__maxRotation3starCount = value;
		}
	}

	[ProtoMember(10, Name = "inherit_notify_flag")]
	public bool inheritNotifyFlag
	{
		get
		{
			return __pbn__inheritNotifyFlag == true;
		}
		set
		{
			__pbn__inheritNotifyFlag = value;
		}
	}

	[ProtoMember(11, Name = "last_rotation_heros")]
	public List<AbyssChallengeNode> lastRotationHeros { get; } = new List<AbyssChallengeNode>();

	[ProtoMember(12, Name = "rotation_remind_mail_sent_rotation_id")]
	public uint rotationRemindMailSentRotationId
	{
		get
		{
			return __pbn__rotationRemindMailSentRotationId.GetValueOrDefault();
		}
		set
		{
			__pbn__rotationRemindMailSentRotationId = value;
		}
	}

	[ProtoMember(13, Name = "last_challenge_mode")]
	[DefaultValue(AbyssModeType.AbyssModeNull)]
	public AbyssModeType lastChallengeMode
	{
		get
		{
			return __pbn__lastChallengeMode.GetValueOrDefault();
		}
		set
		{
			__pbn__lastChallengeMode = value;
		}
	}

	[ProtoMember(14, Name = "pending_rotation_formation")]
	public List<AbyssRotationFormation> pendingRotationFormations { get; } = new List<AbyssRotationFormation>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRotationId(uint rotationId)
	{
		if (!ProtoPoolBase.CheckDefault(rotationId))
		{
			this.rotationId = rotationId;
		}
	}

	public bool ShouldSerializeRotationId()
	{
		return __pbn__rotationId.HasValue;
	}

	public void ResetRotationId()
	{
		__pbn__rotationId = null;
	}

	public void SetRotationModeEndTime(uint rotationModeEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(rotationModeEndTime))
		{
			this.rotationModeEndTime = rotationModeEndTime;
		}
	}

	public bool ShouldSerializeRotationModeEndTime()
	{
		return __pbn__rotationModeEndTime.HasValue;
	}

	public void ResetRotationModeEndTime()
	{
		__pbn__rotationModeEndTime = null;
	}

	public void SetMaxRotation3starCount(uint maxRotation3starCount)
	{
		if (!ProtoPoolBase.CheckDefault(maxRotation3starCount))
		{
			this.maxRotation3starCount = maxRotation3starCount;
		}
	}

	public bool ShouldSerializeMaxRotation3starCount()
	{
		return __pbn__maxRotation3starCount.HasValue;
	}

	public void ResetMaxRotation3starCount()
	{
		__pbn__maxRotation3starCount = null;
	}

	public void SetInheritNotifyFlag(bool inheritNotifyFlag)
	{
		if (!ProtoPoolBase.CheckDefault(inheritNotifyFlag))
		{
			this.inheritNotifyFlag = inheritNotifyFlag;
		}
	}

	public bool ShouldSerializeInheritNotifyFlag()
	{
		return __pbn__inheritNotifyFlag.HasValue;
	}

	public void ResetInheritNotifyFlag()
	{
		__pbn__inheritNotifyFlag = null;
	}

	public void SetRotationRemindMailSentRotationId(uint rotationRemindMailSentRotationId)
	{
		if (!ProtoPoolBase.CheckDefault(rotationRemindMailSentRotationId))
		{
			this.rotationRemindMailSentRotationId = rotationRemindMailSentRotationId;
		}
	}

	public bool ShouldSerializeRotationRemindMailSentRotationId()
	{
		return __pbn__rotationRemindMailSentRotationId.HasValue;
	}

	public void ResetRotationRemindMailSentRotationId()
	{
		__pbn__rotationRemindMailSentRotationId = null;
	}

	public void SetLastChallengeMode(AbyssModeType lastChallengeMode)
	{
		if (!ProtoPoolBase.CheckDefault(in lastChallengeMode))
		{
			this.lastChallengeMode = lastChallengeMode;
		}
	}

	public bool ShouldSerializeLastChallengeMode()
	{
		return __pbn__lastChallengeMode.HasValue;
	}

	public void ResetLastChallengeMode()
	{
		__pbn__lastChallengeMode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AbyssLevelInfo newerModeInfo in newerModeInfoes)
		{
			if (newerModeInfo != null)
			{
				ProtoFactory.Recycle(newerModeInfo);
			}
		}
		newerModeInfoes.Clear();
		if (newerStarRewardInfo != null)
		{
			ProtoFactory.Recycle(newerStarRewardInfo);
			newerStarRewardInfo = null;
		}
		foreach (AbyssLevelInfo persistentModeInfo in persistentModeInfoes)
		{
			if (persistentModeInfo != null)
			{
				ProtoFactory.Recycle(persistentModeInfo);
			}
		}
		persistentModeInfoes.Clear();
		if (persistentStarRewardInfo != null)
		{
			ProtoFactory.Recycle(persistentStarRewardInfo);
			persistentStarRewardInfo = null;
		}
		foreach (AbyssLevelInfo rotationModeInfo in rotationModeInfoes)
		{
			if (rotationModeInfo != null)
			{
				ProtoFactory.Recycle(rotationModeInfo);
			}
		}
		rotationModeInfoes.Clear();
		if (rotationStarRewardInfo != null)
		{
			ProtoFactory.Recycle(rotationStarRewardInfo);
			rotationStarRewardInfo = null;
		}
		ResetRotationId();
		ResetRotationModeEndTime();
		ResetMaxRotation3starCount();
		ResetInheritNotifyFlag();
		foreach (AbyssChallengeNode lastRotationHero in lastRotationHeros)
		{
			if (lastRotationHero != null)
			{
				ProtoFactory.Recycle(lastRotationHero);
			}
		}
		lastRotationHeros.Clear();
		ResetRotationRemindMailSentRotationId();
		ResetLastChallengeMode();
		foreach (AbyssRotationFormation pendingRotationFormation in pendingRotationFormations)
		{
			if (pendingRotationFormation != null)
			{
				ProtoFactory.Recycle(pendingRotationFormation);
			}
		}
		pendingRotationFormations.Clear();
	}
}
