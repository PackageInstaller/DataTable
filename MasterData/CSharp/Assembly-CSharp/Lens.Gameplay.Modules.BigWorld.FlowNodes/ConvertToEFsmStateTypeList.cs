using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("组合成3C枚举List", 0)]
[Category("WorldNodes/Variables/EnumList")]
[Description("输出一个枚举List<T>")]
public class ConvertToEFsmStateTypeList : FlowNode
{
	protected List<ValueInput<EFsmStateType>> m_stateParams;

	protected ValueOutput<List<EFsmStateType>> m_outStateParams;

	[Name("扩建列表总数", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int creatCount;

	protected override void RegisterPorts()
	{
		if (m_stateParams == null)
		{
			m_stateParams = new List<ValueInput<EFsmStateType>>();
		}
		CreatPorts(m_stateParams, creatCount);
		m_outStateParams = AddValueOutput("Out Value", () => GetList(m_stateParams));
	}

	protected void CreatPorts<EFsmStateType>(List<ValueInput<EFsmStateType>> inputList, int creatCount)
	{
		inputList.Clear();
		for (int i = 0; i < creatCount; i++)
		{
			if (inputList.Count <= 0 || inputList.Count <= i)
			{
				string text = $"Enum Param{i}";
				inputList.Add(AddValueInput<EFsmStateType>(text));
			}
		}
	}

	public List<EFsmStateType> GetList<EFsmStateType>(List<ValueInput<EFsmStateType>> result)
	{
		if (result == null)
		{
			return null;
		}
		List<EFsmStateType> list = new List<EFsmStateType>();
		for (int i = 0; i < result.Count; i++)
		{
			list.Add(result.get_Item(i).GetValue());
		}
		return list;
	}
}
