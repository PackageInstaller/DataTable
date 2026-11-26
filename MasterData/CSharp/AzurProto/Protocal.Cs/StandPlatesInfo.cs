using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StandPlatesInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__backboard;

	private uint? __pbn__baseboard;

	private uint? __pbn__petAccessory;

	private uint? __pbn__achievementPoint;

	private uint? __pbn__heroCount;

	private uint? __pbn__petCount;

	private uint? __pbn__profile;

	private uint? __pbn__profileFrame;

	private uint? __pbn__profileFrameNum;

	private uint? __pbn__profileFrameLimittime;

	[ProtoMember(1, Name = "backboard")]
	public uint backboard
	{
		get
		{
			return __pbn__backboard.GetValueOrDefault();
		}
		set
		{
			__pbn__backboard = value;
		}
	}

	[ProtoMember(2, Name = "baseboard")]
	public uint baseboard
	{
		get
		{
			return __pbn__baseboard.GetValueOrDefault();
		}
		set
		{
			__pbn__baseboard = value;
		}
	}

	[ProtoMember(3, Name = "pet_accessory")]
	public uint petAccessory
	{
		get
		{
			return __pbn__petAccessory.GetValueOrDefault();
		}
		set
		{
			__pbn__petAccessory = value;
		}
	}

	[ProtoMember(4, Name = "role")]
	public StandPlatesBagInfo role { get; set; }

	[ProtoMember(5, Name = "achievement_point")]
	public uint achievementPoint
	{
		get
		{
			return __pbn__achievementPoint.GetValueOrDefault();
		}
		set
		{
			__pbn__achievementPoint = value;
		}
	}

	[ProtoMember(6, Name = "hero_count")]
	public uint heroCount
	{
		get
		{
			return __pbn__heroCount.GetValueOrDefault();
		}
		set
		{
			__pbn__heroCount = value;
		}
	}

	[ProtoMember(7, Name = "pet_count")]
	public uint petCount
	{
		get
		{
			return __pbn__petCount.GetValueOrDefault();
		}
		set
		{
			__pbn__petCount = value;
		}
	}

	[ProtoMember(8, Name = "profile")]
	public uint profile
	{
		get
		{
			return __pbn__profile.GetValueOrDefault();
		}
		set
		{
			__pbn__profile = value;
		}
	}

	[ProtoMember(9, Name = "profile_frame")]
	public uint profileFrame
	{
		get
		{
			return __pbn__profileFrame.GetValueOrDefault();
		}
		set
		{
			__pbn__profileFrame = value;
		}
	}

	[ProtoMember(10, Name = "profile_frame_num")]
	public uint profileFrameNum
	{
		get
		{
			return __pbn__profileFrameNum.GetValueOrDefault();
		}
		set
		{
			__pbn__profileFrameNum = value;
		}
	}

	[ProtoMember(11, Name = "profile_frame_limittime")]
	public uint profileFrameLimittime
	{
		get
		{
			return __pbn__profileFrameLimittime.GetValueOrDefault();
		}
		set
		{
			__pbn__profileFrameLimittime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBackboard(uint backboard)
	{
		if (!ProtoPoolBase.CheckDefault(backboard))
		{
			this.backboard = backboard;
		}
	}

	public bool ShouldSerializeBackboard()
	{
		return __pbn__backboard.HasValue;
	}

	public void ResetBackboard()
	{
		__pbn__backboard = null;
	}

	public void SetBaseboard(uint baseboard)
	{
		if (!ProtoPoolBase.CheckDefault(baseboard))
		{
			this.baseboard = baseboard;
		}
	}

	public bool ShouldSerializeBaseboard()
	{
		return __pbn__baseboard.HasValue;
	}

	public void ResetBaseboard()
	{
		__pbn__baseboard = null;
	}

	public void SetPetAccessory(uint petAccessory)
	{
		if (!ProtoPoolBase.CheckDefault(petAccessory))
		{
			this.petAccessory = petAccessory;
		}
	}

	public bool ShouldSerializePetAccessory()
	{
		return __pbn__petAccessory.HasValue;
	}

	public void ResetPetAccessory()
	{
		__pbn__petAccessory = null;
	}

	public void SetAchievementPoint(uint achievementPoint)
	{
		if (!ProtoPoolBase.CheckDefault(achievementPoint))
		{
			this.achievementPoint = achievementPoint;
		}
	}

	public bool ShouldSerializeAchievementPoint()
	{
		return __pbn__achievementPoint.HasValue;
	}

	public void ResetAchievementPoint()
	{
		__pbn__achievementPoint = null;
	}

	public void SetHeroCount(uint heroCount)
	{
		if (!ProtoPoolBase.CheckDefault(heroCount))
		{
			this.heroCount = heroCount;
		}
	}

	public bool ShouldSerializeHeroCount()
	{
		return __pbn__heroCount.HasValue;
	}

	public void ResetHeroCount()
	{
		__pbn__heroCount = null;
	}

	public void SetPetCount(uint petCount)
	{
		if (!ProtoPoolBase.CheckDefault(petCount))
		{
			this.petCount = petCount;
		}
	}

	public bool ShouldSerializePetCount()
	{
		return __pbn__petCount.HasValue;
	}

	public void ResetPetCount()
	{
		__pbn__petCount = null;
	}

	public void SetProfile(uint profile)
	{
		if (!ProtoPoolBase.CheckDefault(profile))
		{
			this.profile = profile;
		}
	}

	public bool ShouldSerializeProfile()
	{
		return __pbn__profile.HasValue;
	}

	public void ResetProfile()
	{
		__pbn__profile = null;
	}

	public void SetProfileFrame(uint profileFrame)
	{
		if (!ProtoPoolBase.CheckDefault(profileFrame))
		{
			this.profileFrame = profileFrame;
		}
	}

	public bool ShouldSerializeProfileFrame()
	{
		return __pbn__profileFrame.HasValue;
	}

	public void ResetProfileFrame()
	{
		__pbn__profileFrame = null;
	}

	public void SetProfileFrameNum(uint profileFrameNum)
	{
		if (!ProtoPoolBase.CheckDefault(profileFrameNum))
		{
			this.profileFrameNum = profileFrameNum;
		}
	}

	public bool ShouldSerializeProfileFrameNum()
	{
		return __pbn__profileFrameNum.HasValue;
	}

	public void ResetProfileFrameNum()
	{
		__pbn__profileFrameNum = null;
	}

	public void SetProfileFrameLimittime(uint profileFrameLimittime)
	{
		if (!ProtoPoolBase.CheckDefault(profileFrameLimittime))
		{
			this.profileFrameLimittime = profileFrameLimittime;
		}
	}

	public bool ShouldSerializeProfileFrameLimittime()
	{
		return __pbn__profileFrameLimittime.HasValue;
	}

	public void ResetProfileFrameLimittime()
	{
		__pbn__profileFrameLimittime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBackboard();
		ResetBaseboard();
		ResetPetAccessory();
		if (role != null)
		{
			ProtoFactory.Recycle(role);
			role = null;
		}
		ResetAchievementPoint();
		ResetHeroCount();
		ResetPetCount();
		ResetProfile();
		ResetProfileFrame();
		ResetProfileFrameNum();
		ResetProfileFrameLimittime();
	}
}
