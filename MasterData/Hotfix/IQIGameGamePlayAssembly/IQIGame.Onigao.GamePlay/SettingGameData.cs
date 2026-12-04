using System;

namespace IQIGame.Onigao.GamePlay;

public struct SettingGameData : IEquatable<SettingGameData>
{
	public GameQualityType quality;

	public OpenStateType highFrame;

	public BigSkillPlayModelType bigSkillPlayModel;

	public OpenStateType storyDefaultName;

	public OpenStateType storyAutoPlay;

	public StoryPlaySpeedType storyPlaySpeed;

	public OpenStateType freeJoystick;

	public static readonly SettingGameData Default = default(SettingGameData).Reset();

	public override int GetHashCode()
	{
		return HashCode.Combine(quality.GetHashCode(), highFrame.GetHashCode(), bigSkillPlayModel.GetHashCode(), storyDefaultName.GetHashCode(), storyAutoPlay.GetHashCode(), storyPlaySpeed.GetHashCode(), freeJoystick.GetHashCode());
	}

	public override bool Equals(object obj)
	{
		if (obj is SettingGameData other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(SettingGameData other)
	{
		if (quality == other.quality && highFrame == other.highFrame && bigSkillPlayModel == other.bigSkillPlayModel && storyDefaultName == other.storyDefaultName && storyAutoPlay == other.storyAutoPlay && storyPlaySpeed == other.storyPlaySpeed)
		{
			return freeJoystick == other.freeJoystick;
		}
		return false;
	}

	private SettingGameData Reset()
	{
		quality = GameQualityType.High;
		highFrame = OpenStateType.Open;
		bigSkillPlayModel = BigSkillPlayModelType.EveryTime;
		storyDefaultName = OpenStateType.Open;
		storyAutoPlay = OpenStateType.Open;
		storyPlaySpeed = StoryPlaySpeedType.Normal;
		freeJoystick = OpenStateType.Open;
		return this;
	}

	public void Set(Tuple<int, int, int, int, int, int, int> data)
	{
		quality = ((data.Item1 >= 0) ? ((GameQualityType)data.Item1) : quality);
		highFrame = ((data.Item2 >= 0) ? ((OpenStateType)data.Item2) : highFrame);
		bigSkillPlayModel = ((data.Item3 >= 0) ? ((BigSkillPlayModelType)data.Item3) : bigSkillPlayModel);
		storyDefaultName = ((data.Item4 >= 0) ? ((OpenStateType)data.Item4) : storyDefaultName);
		storyAutoPlay = ((data.Item5 >= 0) ? ((OpenStateType)data.Item5) : storyAutoPlay);
		storyPlaySpeed = ((data.Item6 >= 0) ? ((StoryPlaySpeedType)data.Item6) : storyPlaySpeed);
		freeJoystick = ((data.Item7 >= 0) ? ((OpenStateType)data.Item7) : freeJoystick);
	}

	public void SetQuality(GameQualityType quality)
	{
		this.quality = quality;
	}

	public static bool operator ==(SettingGameData lhs, SettingGameData rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(SettingGameData lhs, SettingGameData rhs)
	{
		return !(lhs == rhs);
	}
}
