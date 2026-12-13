using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IHomeBuilding
{
	int GetLevel();

	bool IsInLevelUp();

	bool IsLevelUpTimeEnd(DateTime _1);

	DateTime GetLevelUpEndTime();

	int GetId();

	HomeBuildingType GetBuildingType();

	HomeBuildingState GetState(DateTime _1);

	bool IsBuildingLevelMax();

	bool IsAutoLevelMax();

	ConfigDataHomeBuildingInfo GetConfig();
}
