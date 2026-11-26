using System;
using Azur.Gameplay.Core.Table;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class LangString
{
	public string group;

	public long langKey;

	public string value => TableMgr.GetLangValue(group, langKey);

	public override string ToString()
	{
		return value;
	}
}
