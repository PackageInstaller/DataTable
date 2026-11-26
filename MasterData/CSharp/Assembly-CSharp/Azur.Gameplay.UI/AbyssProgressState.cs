using System;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbyssProgressState
{
	public bool valid;

	public AbyssModeType mode;

	public uint levelId;

	public int roadIndex;

	public bool HasInterRoomProgress
	{
		get
		{
			if (valid)
			{
				return roadIndex > 0;
			}
			return false;
		}
	}

	public void Set(AbyssModeType progressMode, uint progressLevelId, int progressRoadIndex)
	{
		valid = progressMode != AbyssModeType.AbyssModeNull && progressLevelId != 0;
		mode = progressMode;
		levelId = progressLevelId;
		roadIndex = Math.Max(0, progressRoadIndex);
	}

	public void Reset()
	{
		valid = false;
		mode = AbyssModeType.AbyssModeNull;
		levelId = 0u;
		roadIndex = 0;
	}
}
