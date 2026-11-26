using System.Collections.Generic;
using System.Reflection;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class AnimatorManagerDebugAction : BattleDebugAction
{
	public AnimatorManagerDebugAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_AnimatorManagerDebugAction";
		DisplayName = "显示动画加载管理";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("动画加载管理信息");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
		BuildText();
	}

	private void BuildText()
	{
		Queue<ReferenceClipLoadTaskHandle>[] array = typeof(AnimatorControllerManager).GetField("priorityBuckets", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Singleton<AnimatorControllerManager>.Instance) as Queue<ReferenceClipLoadTaskHandle>[];
		string text = $"lod0:{array[0].Count}" + "\n" + $"lod1:{array[1].Count}" + "\n" + $"lod2:{array[2].Count} " + "\n" + $"lod3:{array[3].Count} " + "\n" + $"lod4:{array[4].Count} ";
		extraPanelProvider.SetText(BeautifyText(Color.yellow, text));
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<size=32><color=#" + text2 + ">" + text + "</color></size>";
	}
}
