using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU;

public class SkillTestManager : GameManager
{
	protected override bool OnLoadConfigDataEnd(Action<bool> p1)
	{
		BlackJack.ConfigData.ConfigDataLoader.Init((IConfigDataLoader)ConfigDataLoader);
		return false;
	}

	public override bool InitGraphSetting(Action<bool> p1)
	{
		p1?.Invoke(obj: true);
		return true;
	}
}
