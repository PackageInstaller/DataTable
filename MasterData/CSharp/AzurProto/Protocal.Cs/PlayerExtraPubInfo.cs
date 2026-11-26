using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerExtraPubInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__achievementPoint;

	private uint? __pbn__heroCount;

	private uint? __pbn__petCount;

	[ProtoMember(1, Name = "achievement_point")]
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

	[ProtoMember(2, Name = "hero_count")]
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

	[ProtoMember(3, Name = "pet_count")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAchievementPoint();
		ResetHeroCount();
		ResetPetCount();
	}
}
