using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class DisplayKiboBattleAction : BattleDebugAction
{
	public DisplayKiboBattleAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayKiboBattleAction";
		DisplayName = "显示奇波对战信息";
		ShortCut = KeyCode.F7;
		SubShortCut = KeyCode.LeftControl;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void Update(float obj)
	{
		if (!KiboDuelAPI.IsKiboDuelMgrValid() || !Active || !BattleManager.IsInKiBoBattle())
		{
			return;
		}
		List<PathData> pathList = KiboDuelAPI.GetMapData().GetPathList(ECampType.Blue);
		List<PathData> pathList2 = KiboDuelAPI.GetMapData().GetPathList(ECampType.Red);
		foreach (PathData item in pathList)
		{
			for (int i = 0; i < item.posList.Count; i++)
			{
				int value = i + 1;
				value = Mathf.Clamp(value, 0, item.posList.Count - 1);
				Vector3 vector = item.posList.get_Item(i);
				vector.y += 0.3f;
				Vector3 lineEnd = item.posList.get_Item(value);
				lineEnd.y += 0.3f;
				VisualizeDebugManager.DrawCircle(vector, Quaternion.identity, 1f, 50, Color.blue);
				VisualizeDebugManager.DrawLine(vector, lineEnd, Color.blue);
			}
		}
		foreach (PathData item2 in pathList2)
		{
			for (int j = 0; j < item2.posList.Count; j++)
			{
				int value2 = j + 1;
				value2 = Mathf.Clamp(value2, 0, item2.posList.Count - 1);
				Vector3 vector2 = item2.posList.get_Item(j);
				vector2.y += 0.3f;
				Vector3 lineEnd2 = item2.posList.get_Item(value2);
				lineEnd2.y += 0.3f;
				VisualizeDebugManager.DrawCircle(vector2, Quaternion.identity, 1f, 50, Color.red);
				VisualizeDebugManager.DrawLine(vector2, lineEnd2, Color.red);
			}
		}
	}

	private void SetActive(bool active)
	{
	}
}
