using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public static class TDTemplateValueExtend
{
	public static Dictionary<int, float> GetBaseAttribute(this TDTemplateValue td)
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(td.baseAttributeVStr);
	}
}
