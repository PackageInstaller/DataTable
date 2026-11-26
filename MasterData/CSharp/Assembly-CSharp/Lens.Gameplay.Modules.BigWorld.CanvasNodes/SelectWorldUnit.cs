using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("WorldUnit/单位选择")]
[Description("根据选取规则将目标WorldUnit保存至指定的黑板变量中")]
[Name("WorldUnit选择", 0)]
public class SelectWorldUnit : ActionTask
{
	public enum SelectRule
	{
		[InspectorName("自身")]
		SelfWorldUnit
	}

	[Name("选取规则", 0)]
	public SelectRule rule;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<ulong> result;

	protected override void OnExecute()
	{
		ulong num = 0uL;
		if (rule == SelectRule.SelfWorldUnit)
		{
			num = unitId;
			result.value = num;
		}
		EndAction();
	}
}
