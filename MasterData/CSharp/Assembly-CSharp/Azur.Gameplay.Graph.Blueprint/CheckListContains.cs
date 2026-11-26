using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("检查列表是否包含", 100)]
[Category("世界/通用/工具/集合")]
[Description("检查列表A是否包含对应元素")]
public class CheckListContains<T> : WorldFlowNode
{
	[Name("检测类型", 0)]
	public ECheckListContainsType checkType;

	private ValueInput<List<T>> listA;

	private ValueInput<T> valueB;

	private ValueInput<List<T>> listB;

	private ValueOutput<bool> result;

	protected override void RegisterPorts()
	{
		listA = AddValueInput<List<T>>("列表A");
		valueB = AddValueInput<T>("元素B");
		listB = AddValueInput<List<T>>("列表B");
		AddValueOutput("Result", "Value", () =>
		{
			if (checkType == ECheckListContainsType.ContainsOne)
			{
				return listA.GetValue().Contains(valueB.GetValue());
			}
			if (checkType == ECheckListContainsType.ContainsList)
			{
				foreach (T item in listB.GetValue())
				{
					if (!listA.GetValue().Contains(item))
					{
						return false;
					}
				}
				return true;
			}
			if (checkType == ECheckListContainsType.IntersectList)
			{
				foreach (T item2 in listB.GetValue())
				{
					if (listA.GetValue().Contains(item2))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		});
	}
}
