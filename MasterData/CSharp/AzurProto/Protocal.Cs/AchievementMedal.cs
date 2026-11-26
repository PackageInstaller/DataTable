using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AchievementMedal : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__curLevel;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "cur_level")]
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

	[ProtoMember(3, Name = "level_time")]
	public List<AchievementMedalLvTime> levelTimes { get; } = new List<AchievementMedalLvTime>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetCurLevel();
		foreach (AchievementMedalLvTime levelTime in levelTimes)
		{
			if (levelTime != null)
			{
				ProtoFactory.Recycle(levelTime);
			}
		}
		levelTimes.Clear();
	}
}
