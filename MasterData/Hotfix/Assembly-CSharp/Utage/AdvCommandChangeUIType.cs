using System;
using UnityEngine;

namespace Utage;

internal class AdvCommandChangeUIType : AdvCommand
{
	public string UIType { get; private set; }

	public AdvCommandChangeUIStyle Style { get; private set; }

	public AdvCommandChangeUIType(StringGridRow row)
		: base(row)
	{
		UIType = ParseCellOptional(AdvColumnName.Arg1, "");
		Style = ParseStyle(row);
	}

	public override void DoCommand(AdvEngine engine)
	{
		AdvMessageWindow advMessageWindow = engine.MessageWindowManager.FindWindow(UIType);
		if (advMessageWindow == null)
		{
			Debug.LogError("找不到名为" + UIType + "的prefab，请检查配置！");
			return;
		}
		AdvUguiWindowLayout advUguiWindowLayout = advMessageWindow.MessageWindow?.gameObject?.GetComponent<AdvUguiWindowLayout>();
		if (advUguiWindowLayout == null)
		{
			Debug.LogError(UIType + "未包含AdvUguiWindowLayout类型脚本，请检查脚本挂载！");
		}
		else
		{
			advUguiWindowLayout.ChangeStyle((int)Style);
		}
	}

	private static AdvCommandChangeUIStyle ParseStyle(StringGridRow row)
	{
		if (int.TryParse(row.ParseCellOptional(AdvColumnName.Arg2.QuickToString(), ""), out var result))
		{
			if (Enum.IsDefined(typeof(AdvCommandChangeUIStyle), result))
			{
				return (AdvCommandChangeUIStyle)result;
			}
			return AdvCommandChangeUIStyle.Style1;
		}
		return row.ParseCellOptional(AdvColumnName.Arg2.QuickToString(), AdvCommandChangeUIStyle.Style1);
	}
}
