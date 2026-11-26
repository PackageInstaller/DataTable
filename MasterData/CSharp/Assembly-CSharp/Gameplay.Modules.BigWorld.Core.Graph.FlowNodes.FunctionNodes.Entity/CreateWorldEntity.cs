using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Gameplay.Modules.BigWorld.Core.Graph.FlowNodes.FunctionNodes.Entity;

[Name("创建WorldObject", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("创建WorldObject")]
public class CreateWorldEntity : FlowNode
{
	[Name("WorldMapId", 0)]
	private ValueInput<int> m_WorldObjId;

	[Name("是否等待创建", 0)]
	public bool IsWaitCreated;

	private FlowOutput m_Out;

	private Flow m_Flow;

	private AliveEntity m_Entity;

	private ulong m_CreateId;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_WorldObjId = AddValueInput<int>("WorldMapId");
		AddValueOutput("Entity", GetEntity);
		AddValueOutput("CreateId", () => m_CreateId);
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		if (m_WorldObjId.value == 0)
		{
			m_Out.Call(f);
			return;
		}
		AzurWorld.service.map.MarkObjectActiveState(m_WorldObjId.value, isActive: true);
		if (!IsWaitCreated)
		{
			m_Out.Call(f);
			return;
		}
		m_Flow = f;
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
	}

	private Lens.Gameplay.Modules.BigWorld.Entity GetEntity()
	{
		if (m_Entity != null)
		{
			return m_Entity;
		}
		return AzurWorld.WorldMapMgr.TryGetEntity(m_WorldObjId.value).entity;
	}

	public override void OnGraphStoped()
	{
		base.OnGraphStoped();
		if (IsWaitCreated)
		{
			AzurWorld.service.map.MarkObjectActiveState(m_WorldObjId.value, isActive: false);
		}
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		ulong num = args.GetUlong(0);
		int num2 = args.GetInt(1);
		bool flag = args.GetBool(2);
		m_CreateId = num;
		if (!flag || num2 != m_WorldObjId.value)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num);
		if (worldUnit == null)
		{
			return;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance == null)
		{
			return;
		}
		ulong worldUnitId = instance.worldData.worldUnitId;
		WorldUnit worldUnit2 = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		WorldEntity worldEntity = entity.GetEntity<WorldEntity>();
		if (worldUnit2 != null && worldEntity != null)
		{
			worldUnit2.PropertyVariable.SetRuntimeData("EntityParentWorldUnitID", worldEntity.worldData.worldUnitId);
			ulong worldUnitId2 = worldEntity.worldData.worldUnitId;
			WorldUnit worldUnit3 = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId2);
			if (worldUnit3 != null)
			{
				if (!worldUnit3.PropertyVariable.GetRuntimeValue<List<ulong>>("EntityChildWorldUnitIDS", out var value))
				{
					value = new List<ulong>();
					worldUnit3.PropertyVariable.SetRuntimeData("EntityChildWorldUnitIDS", value);
				}
				if (!value.Contains(worldUnitId))
				{
					value.Add(worldUnitId);
				}
			}
		}
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
		m_Out.Call(m_Flow);
	}
}
