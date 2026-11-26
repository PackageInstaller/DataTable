using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("entity播放animation", 0)]
[Category("世界/通用/表现")]
[Description("播放animation")]
public class PlayAnimationNode : WorldFlowNode
{
	private ValueInput<ulong> m_CreateId;

	private EntityInput<EntityHandle> m_EntityInput;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		m_CreateId = AddValueInput<ulong>("创建ID").SetDefaultAndSerializedValue(0uL);
		m_EntityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_Output = AddFlowOutput("Out");
		AddFlowInput("播放", OnPlayInput);
		AddFlowInput("停止", OnStopInput);
	}

	private void OnPlayInput(Flow f)
	{
		Animation animation = GetAnimation();
		if (animation != null)
		{
			animation.Play("anim_elevator_01_Move");
		}
		m_Output.Call(f);
	}

	private void OnStopInput(Flow f)
	{
		Animation animation = GetAnimation();
		if (animation != null)
		{
			animation.Stop();
		}
		m_Output.Call(f);
	}

	private Animation GetAnimation()
	{
		WorldEntity worldEntity = null;
		if (m_CreateId == null || m_CreateId.value == 0L)
		{
			if (m_EntityInput == null || m_EntityInput.value == null)
			{
				return null;
			}
			if (m_EntityInput.value.entity is WorldEntity worldEntity2)
			{
				worldEntity = worldEntity2;
			}
		}
		else
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_CreateId.value);
			if (worldUnit == null)
			{
				return null;
			}
			worldEntity = worldUnit.GetInstance<WorldEntity>();
		}
		if (worldEntity == null)
		{
			return null;
		}
		List<Transform> list = AzurCollectionPool<List<Transform>, Transform>.Get();
		worldEntity.model.Gets(ref list);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).GetComponent<Animation>() != null)
			{
				return list.get_Item(i).GetComponent<Animation>();
			}
		}
		return null;
	}
}
