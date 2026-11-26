using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Name("从string中parse信息并存入List", 0)]
[Category("世界/通用/工具/集合")]
[Description("从string中parse信息并存入List")]
public class ParseStringToList : WorldFlowNode
{
	public enum EParseDataType
	{
		Vector3,
		IntList
	}

	[Name("转化信息类别", 0)]
	public EParseDataType parseDataType;

	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private ValueInput<string> m_SourceString;

	private ValueInput<List<Vector3>> m_Vector3TargetList;

	private ValueInput<List<List<int>>> m_IntListTargetList;

	protected override void RegisterPorts()
	{
		m_Success = AddFlowOutput("成功");
		m_Failure = AddFlowOutput("失败");
		AddFlowInput("In", OnFlowInput);
		m_SourceString = AddValueInput<string>("SourceString");
		switch (parseDataType)
		{
		case EParseDataType.Vector3:
			m_Vector3TargetList = AddValueInput<List<Vector3>>("目标list");
			break;
		case EParseDataType.IntList:
			m_IntListTargetList = AddValueInput<List<List<int>>>("目标list");
			break;
		}
	}

	private void OnFlowInput(Flow flow)
	{
		string text = m_SourceString?.value;
		if (string.IsNullOrEmpty(text))
		{
			m_Failure.Call(flow);
			return;
		}
		switch (parseDataType)
		{
		case EParseDataType.Vector3:
		{
			List<Vector3> list4 = m_Vector3TargetList?.value;
			if (list4 == null)
			{
				m_Failure.Call(flow);
				return;
			}
			list4.Clear();
			string[] array = text.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array4 = array[i].Split(",");
				Vector3 zero = Vector3.zero;
				for (int k = 0; k < array4.Length && k <= 2; k++)
				{
					if (float.TryParse(array4[k], out var result2))
					{
						switch (k)
						{
						case 0:
							zero.x = result2;
							break;
						case 1:
							zero.y = result2;
							break;
						case 2:
							zero.z = result2;
							break;
						}
					}
				}
				list4.Add(zero);
			}
			break;
		}
		case EParseDataType.IntList:
		{
			List<List<int>> list = m_IntListTargetList?.value;
			if (list == null)
			{
				m_Failure.Call(flow);
				return;
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				List<int> list2 = list.get_Item(num);
				list2.Clear();
				AzurCollectionPool<List<int>, int>.Release(list2);
				list.RemoveAt(num);
			}
			string[] array = text.Split(";");
			foreach (string text2 in array)
			{
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				string[] array2 = text2.Split(",");
				List<int> list3 = AzurCollectionPool<List<int>, int>.Get();
				list3.Clear();
				string[] array3 = array2;
				for (int j = 0; j < array3.Length; j++)
				{
					if (int.TryParse(array3[j], out var result))
					{
						list3.Add(result);
					}
				}
				if (list3.Count == 0)
				{
					AzurCollectionPool<List<int>, int>.Release(list3);
				}
				else
				{
					list.Add(list3);
				}
			}
			break;
		}
		}
		m_Success.Call(flow);
	}
}
