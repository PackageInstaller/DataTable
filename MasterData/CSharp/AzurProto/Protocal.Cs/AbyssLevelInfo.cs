using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AbyssLevelInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curLevel;

	private bool? __pbn__passLevelRewardFlag;

	private uint? __pbn__starNum;

	private bool? __pbn__passed;

	private bool? __pbn__inherited;

	[ProtoMember(1, Name = "cur_level")]
	public uint curLevel
	{
		get
		{
			return __pbn__curLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__curLevel = value;
		}
	}

	[ProtoMember(2, Name = "challenge_list")]
	public List<AbyssChallengeNode> challengeLists { get; } = new List<AbyssChallengeNode>();

	[ProtoMember(3, Name = "pass_level_reward_flag")]
	public bool passLevelRewardFlag
	{
		get
		{
			return __pbn__passLevelRewardFlag == true;
		}
		set
		{
			__pbn__passLevelRewardFlag = value;
		}
	}

	[ProtoMember(4, Name = "star_num")]
	public uint starNum
	{
		get
		{
			return __pbn__starNum.GetValueOrDefault();
		}
		set
		{
			__pbn__starNum = value;
		}
	}

	[ProtoMember(5, Name = "passed")]
	public bool passed
	{
		get
		{
			return __pbn__passed == true;
		}
		set
		{
			__pbn__passed = value;
		}
	}

	[ProtoMember(6, Name = "task_tags_list")]
	public List<ChallengeTaskNode> taskTagsLists { get; } = new List<ChallengeTaskNode>();

	[ProtoMember(7, Name = "inherited")]
	public bool inherited
	{
		get
		{
			return __pbn__inherited == true;
		}
		set
		{
			__pbn__inherited = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurLevel(uint curLevel)
	{
		if (!ProtoPoolBase.CheckDefault(curLevel))
		{
			this.curLevel = curLevel;
		}
	}

	public bool ShouldSerializeCurLevel()
	{
		return __pbn__curLevel.HasValue;
	}

	public void ResetCurLevel()
	{
		__pbn__curLevel = null;
	}

	public void SetPassLevelRewardFlag(bool passLevelRewardFlag)
	{
		if (!ProtoPoolBase.CheckDefault(passLevelRewardFlag))
		{
			this.passLevelRewardFlag = passLevelRewardFlag;
		}
	}

	public bool ShouldSerializePassLevelRewardFlag()
	{
		return __pbn__passLevelRewardFlag.HasValue;
	}

	public void ResetPassLevelRewardFlag()
	{
		__pbn__passLevelRewardFlag = null;
	}

	public void SetStarNum(uint starNum)
	{
		if (!ProtoPoolBase.CheckDefault(starNum))
		{
			this.starNum = starNum;
		}
	}

	public bool ShouldSerializeStarNum()
	{
		return __pbn__starNum.HasValue;
	}

	public void ResetStarNum()
	{
		__pbn__starNum = null;
	}

	public void SetPassed(bool passed)
	{
		if (!ProtoPoolBase.CheckDefault(passed))
		{
			this.passed = passed;
		}
	}

	public bool ShouldSerializePassed()
	{
		return __pbn__passed.HasValue;
	}

	public void ResetPassed()
	{
		__pbn__passed = null;
	}

	public void SetInherited(bool inherited)
	{
		if (!ProtoPoolBase.CheckDefault(inherited))
		{
			this.inherited = inherited;
		}
	}

	public bool ShouldSerializeInherited()
	{
		return __pbn__inherited.HasValue;
	}

	public void ResetInherited()
	{
		__pbn__inherited = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurLevel();
		foreach (AbyssChallengeNode challengeList in challengeLists)
		{
			if (challengeList != null)
			{
				ProtoFactory.Recycle(challengeList);
			}
		}
		challengeLists.Clear();
		ResetPassLevelRewardFlag();
		ResetStarNum();
		ResetPassed();
		foreach (ChallengeTaskNode taskTagsList in taskTagsLists)
		{
			if (taskTagsList != null)
			{
				ProtoFactory.Recycle(taskTagsList);
			}
		}
		taskTagsLists.Clear();
		ResetInherited();
	}
}
