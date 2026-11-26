using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellRewardMsgData : BaseEventArgs
{
	public LuaTable luaTableData { get; set; }

	public RectTransform root { get; set; }

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public new void OnReset()
	{
		luaTableData = null;
	}
}
