using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(通用)通过tags显隐worldMap", 0)]
[Category("世界/通用/副本")]
[Description("(通用)通过tags筛选显隐的worldMap，直接在蓝图内按当前场景配表处理")]
public class CommonSetWorldMapVisibleByTagsNode : WorldFlowNode
{
	private ValueInput<List<int>> m_Tags;

	private ValueInput<int> m_Tag;

	private ValueInput<bool> m_Visible;

	private FlowOutput m_Out;

	private HashSet<int> m_HiddenWorldMapIds;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_Tags = AddValueInput<List<int>>("筛选标签列表");
		m_Tag = AddValueInput<int>("筛选标签");
		m_Visible = AddValueInput<bool>("是否显示");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		status = Status.Running;
		List<int> value = m_Tags.value;
		int value2 = m_Tag.value;
		if ((value == null || value.Count == 0) && value2 <= 0)
		{
			status = Status.Failure;
			m_Out.Call(flow);
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		HashSet<int> hashSet = new HashSet<int>();
		if (value != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				CollectWorldMapIds(curWorldId, value.get_Item(i), hashSet);
			}
		}
		if (value2 > 0)
		{
			CollectWorldMapIds(curWorldId, value2, hashSet);
		}
		if (hashSet.Count == 0)
		{
			status = Status.Failure;
			m_Out.Call(flow);
			return;
		}
		if (m_HiddenWorldMapIds == null)
		{
			m_HiddenWorldMapIds = new HashSet<int>();
		}
		foreach (int item in hashSet)
		{
			if (!m_Visible.value)
			{
				if (!m_HiddenWorldMapIds.Contains(item))
				{
					m_HiddenWorldMapIds.Add(item);
				}
			}
			else if (m_HiddenWorldMapIds.Contains(item))
			{
				m_HiddenWorldMapIds.Remove(item);
			}
			AzurWorld.visbleMgr.SetWorldObjectVisible(m_Visible.value, item, EEntityHideSource.Dungon);
		}
		status = Status.Success;
		m_Out.Call(flow);
	}

	private void CollectWorldMapIds(int worldId, int tag, HashSet<int> worldMapIds)
	{
		List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(worldId, tag);
		if (allDataByTagId != null && allDataByTagId.Count != 0)
		{
			for (int i = 0; i < allDataByTagId.Count; i++)
			{
				worldMapIds.Add(allDataByTagId.get_Item(i).id);
			}
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_HiddenWorldMapIds == null)
		{
			return;
		}
		foreach (int hiddenWorldMapId in m_HiddenWorldMapIds)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, hiddenWorldMapId, EEntityHideSource.Dungon);
		}
		m_HiddenWorldMapIds.Clear();
	}
}
