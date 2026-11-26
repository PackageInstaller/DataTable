using Lens.Framework;

namespace Lens.Gameplay.UI;

public class NestTeamSettingData : IClass
{
	public int src { get; private set; }

	public int limitLevel { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		src = 0;
		limitLevel = 0;
	}

	public NestTeamSettingData(int _src, int _limitLevel)
	{
		src = _src;
		limitLevel = _limitLevel;
	}

	public NestTeamSettingData()
	{
	}

	public void Clear()
	{
		src = 0;
		limitLevel = 0;
	}

	public void ChangeSrcLimit(int _src)
	{
		src = _src;
	}

	public void ChangeLevelLimit(int _limitLevel)
	{
		limitLevel = _limitLevel;
	}
}
