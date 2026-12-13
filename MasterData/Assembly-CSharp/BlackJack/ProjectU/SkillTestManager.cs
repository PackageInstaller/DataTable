using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU;

public class SkillTestManager : GameManager
{
	protected override bool OnLoadConfigDataEnd(Action<bool> _1)
	{
		BlackJack.ConfigData.ConfigDataLoader.Init((IConfigDataLoader)ConfigDataLoader);
		return false;
	}

	public override bool InitGraphSetting(Action<bool> _1)
	{
		_1?.Invoke(obj: true);
		return true;
	}
}
