using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 初始化棋盘", 0)]
[Category("世界/玩法")]
[Description("按照给定的棋盘配置string,初始化棋盘定义")]
public class PuzzleChessboardInitNode : WorldFlowNode
{
	[Name("关联棋盘定义配置", 0)]
	public BBParameter<string> chessboardConfig;

	[Name("关联棋盘定义", 0)]
	public BBParameter<List<List<int>>> rowColumnBoundaryList;

	[Name("关联棋盘根transfrom", 0)]
	public BBParameter<Transform> rootTransform;

	private FlowOutput m_FlowOutput;

	private ValueInput<EntityHandle> m_Entity;

	private ValueInput<bool> m_InitDefine;

	private ValueInput<bool> m_InitTransform;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_InitDefine = AddValueInput<bool>("Init chessboard define");
		m_InitTransform = AddValueInput<bool>("Init transform");
		m_Entity = AddValueInput<EntityHandle>("根位置物体entity", "entity");
	}

	private void OnFlowInput(Flow flow)
	{
		ParseChessboardConfig();
		m_FlowOutput.Call(flow);
	}

	private void ParseChessboardConfig()
	{
		if (m_InitTransform.value)
		{
			Transform transform = m_Entity?.value?.entity?.transform.gameObject?.transform;
			if (rootTransform != null && (bool)transform)
			{
				rootTransform.value = transform;
			}
			else
			{
				MJLog.LogError("棋盘设置根位置失败！graph owner:{0}", graphTarget);
			}
		}
		if (!m_InitDefine.value)
		{
			return;
		}
		if (rowColumnBoundaryList == null)
		{
			MJLog.LogError("棋盘关联blackboard参数未配置，检查蓝图！graph owner:{0}", graphTarget);
		}
		else
		{
			if (chessboardConfig == null || string.IsNullOrEmpty(chessboardConfig.value))
			{
				return;
			}
			string[] array = chessboardConfig.value.Split(';');
			if (array.Length == 0)
			{
				return;
			}
			BBParameter<List<List<int>>> bBParameter = rowColumnBoundaryList;
			if (bBParameter.value == null)
			{
				List<List<int>> list = (bBParameter.value = new List<List<int>>());
			}
			List<List<int>> value = rowColumnBoundaryList.value;
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				bool flag = i >= value.Count;
				List<int> list3 = (flag ? new List<int>() : value.get_Item(i));
				list3.Clear();
				for (int j = 0; j < array2.Length; j++)
				{
					if (int.TryParse(array2[j], out var result))
					{
						list3.Add(result);
					}
				}
				if (list3.Count % 2 != 0)
				{
					list3.Clear();
					MJLog.LogError("棋盘配置有误！检查对应配置,graph owner:{0},配置有误行:{1}", graphTarget, i);
				}
				if (flag)
				{
					value.Add(list3);
				}
			}
			value.RemoveRange(array.Length, value.Count - array.Length);
		}
	}
}
