using System;

namespace IQIGame.Onigao.GamePlay;

public struct SettingAudioData : IEquatable<SettingAudioData>
{
	public int bgm;

	public int sfx;

	public int voice;

	public AuidoSourceType auidoSource;

	public static readonly SettingAudioData Default = default(SettingAudioData).Reset();

	public override int GetHashCode()
	{
		return HashCode.Combine(bgm.GetHashCode(), sfx.GetHashCode(), voice.GetHashCode(), auidoSource.GetHashCode());
	}

	public override bool Equals(object obj)
	{
		if (obj is SettingAudioData other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(SettingAudioData other)
	{
		if (bgm == other.bgm && sfx == other.sfx && voice == other.voice)
		{
			return auidoSource == other.auidoSource;
		}
		return false;
	}

	private SettingAudioData Reset()
	{
		bgm = 100;
		sfx = 100;
		voice = 100;
		auidoSource = AuidoSourceType.Chinese;
		return this;
	}

	public void Set(Tuple<int, int, int, int> data)
	{
		bgm = data.Item1;
		sfx = data.Item2;
		voice = data.Item3;
		auidoSource = ((data.Item4 >= 0) ? ((AuidoSourceType)data.Item4) : auidoSource);
	}

	public static bool operator ==(SettingAudioData lhs, SettingAudioData rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(SettingAudioData lhs, SettingAudioData rhs)
	{
		return !(lhs == rhs);
	}
}
