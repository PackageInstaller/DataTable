using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class PageCookSelectMaterialOptions : UIOptions
{
	public int groupId;

	public List<MaterialGroupItem> groupData;

	public int selectNum = 1;

	public int select;

	public Action<int> callback;

	public LuaTable parentTab;

	public override void OnReset()
	{
		base.OnReset();
		groupId = 0;
		groupData = null;
		selectNum = 1;
		select = 0;
		callback = null;
		parentTab = null;
	}
}
