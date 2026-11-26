using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取宠物解谜属性", 100)]
[Category("世界/解谜")]
[Description("返回指定宠物的解谜属性")]
public class GetPetPuzzleAttr : WorldFlowNode
{
	private ValueInput<EntityHandle> pet;

	private EntityHandle petEntity;

	private ValueOutput<List<int>> puzzleAttrs;

	private List<int> puzzleAttrData;

	protected override void RegisterPorts()
	{
		pet = AddValueInput<EntityHandle>("Pet", "pet");
		AddValueOutput("puzzleAttrs", GetPuzzleAttrs);
	}

	private List<int> GetPuzzleAttrs()
	{
		if ((pet == null || pet.value == null) && EntityManager.ControllingEntity.entity is HeroEntity heroEntity)
		{
			petEntity = heroEntity.data.petEntity;
		}
		else
		{
			petEntity = pet.value;
		}
		if (puzzleAttrData == null)
		{
			puzzleAttrData = new List<int>();
		}
		else
		{
			puzzleAttrData.Clear();
		}
		if (petEntity == null)
		{
			return puzzleAttrData;
		}
		if (petEntity.entity.data == null)
		{
			return puzzleAttrData;
		}
		if (petEntity.entity.data.entityType != EEntityType.Pet && petEntity.entity.data.entityType != EEntityType.BigWorldPet)
		{
			return puzzleAttrData;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData((petEntity.entity.data as PetData).configId);
		if (data == null)
		{
			return puzzleAttrData;
		}
		puzzleAttrData.AddRange(data.element);
		return puzzleAttrData;
	}
}
