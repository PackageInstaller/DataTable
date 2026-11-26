using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public static class TDSkillsubAttrupExtend
{
	public static Dictionary<int, float> GetAttributeList(this TDSkillsubAttrup td)
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(td.attributeList.ToVString());
	}
}
