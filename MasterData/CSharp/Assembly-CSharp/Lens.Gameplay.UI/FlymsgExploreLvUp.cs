using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgExploreLvUp : FlymsgModule
{
	private const string txtName = "txtName";

	private int timerID;

	private uint mapId;

	protected override void SetData(object data)
	{
		if (data is ExplorationMapInfo explorationMapInfo)
		{
			mapId = explorationMapInfo.mapId;
		}
		else if (data is LuaTable luaTable)
		{
			mapId = (uint)luaTable.Get<int>("map_id");
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		(gameObject.transform as RectTransform).anchoredPosition = new Vector2(-28f, 224f);
		if (mapId != 0)
		{
			foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
			{
				TDArea value = item.Value;
				if (value.sceneId == mapId)
				{
					bind.SetString("txtName", value.areaName.value);
					break;
				}
			}
		}
		timerID = TimerMgr.instance.Once(OnTimer, 2.2f);
	}

	public override void OnHide()
	{
		base.OnHide();
		TimerMgr.instance.Stop(timerID);
	}

	private void OnTimer(float t)
	{
		CloseFlymsg();
	}
}
