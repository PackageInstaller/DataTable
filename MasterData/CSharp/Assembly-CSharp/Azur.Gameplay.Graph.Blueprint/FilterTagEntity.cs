using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过tag筛选满足的实体", 0)]
[Category("世界/通用/entity")]
[Description("通过tag筛选满足的实体，是否满足参数来做区分，true只要符合，false剔除符合")]
public class FilterTagEntity : WorldFlowNode
{
	[Name("筛选tag", 0)]
	public BBParameter<List<GameplayTag>> filterTags;

	[Name("是否满足", 0)]
	public bool isMeet;

	private List<int> filterEntityList;

	protected override void RegisterPorts()
	{
		AddFlowOutput("success");
		FlowOutput fo = AddFlowOutput("fail");
		ValueInput<List<int>> entityList = AddValueInput<List<int>>("entity列表");
		AddValueOutput("筛选出来的entity列表", () => filterEntityList);
		AddFlowInput("In", (Flow f) =>
		{
			if (entityList == null)
			{
				fo.Call(f);
			}
			else
			{
				filterEntityList = FilterEntityList(entityList.value);
				fo.Call(f);
			}
		});
	}

	private List<int> FilterEntityList(List<int> entityList)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < entityList.Count; i++)
		{
			bool flag = false;
			EntityHandle entityHandle = EntityManager.GetEntity(entityList.get_Item(i));
			if (entityHandle == null || entityHandle.entity == null)
			{
				continue;
			}
			for (int j = 0; j < filterTags.value.Count; j++)
			{
				if (entityHandle.entity.data.gameplayTagContainer.OperateHasTag(filterTags.value.get_Item(i)))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(entityHandle.entity.data.entityId);
			}
		}
		if (isMeet)
		{
			return list;
		}
		for (int k = 0; k < list.Count; k++)
		{
			entityList.Remove(list.get_Item(k));
		}
		return entityList;
	}
}
