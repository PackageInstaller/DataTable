using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssGroupInfo : UnchartedGroupInfo
{
	public IAbysslChallengeLevel AbyssChangeLevel => GameStaticVar.gamePlayer._0024tAD<IAbysslChallengeLevel>(LevelConfig.ID);

	public ConfigDataAbysslChallengeLevelInfo LevelConfig { get; private set; }

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_AbysslChallenge;

	public override int id => LevelConfig.ID;

	public override string name => LevelConfig.Name;

	public override bool canTeamWork => false;

	public int LevelId
	{
		get
		{
			if (AbyssChangeLevel == null)
			{
				return -1;
			}
			return AbyssChangeLevel._0024iEE();
		}
	}

	public override void UpdateState(List<int> _1)
	{
		isOpened = AbyssChangeLevel != null && AbyssChangeLevel._0024tEE();
	}

	public void Init(ConfigDataAbysslChallengeLevelInfo _1)
	{
		LevelConfig = _1;
	}
}
