using System;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("注册大世界物件状态变化(废弃)", 0)]
[Category("世界/世界物体")]
[Description("注册大世界物件变化")]
public class RegisterWorldObjChange : WorldEventNode
{
	private EntityInput<EntityHandle> m_Entity;

	private FlowOutput m_ChangeOutput;

	public FlowOutput m_Out;

	private bool m_Complete;

	private int m_Step;

	protected override void RegisterPorts()
	{
		m_ChangeOutput = AddFlowOutput("ChangeOut");
		m_Out = AddFlowOutput("Out");
		m_Entity = AddEntityInput<EntityHandle>("entity");
		AddValueOutput("Complete", typeof(bool), () => m_Complete);
		AddValueOutput("Step", typeof(int), () => m_Step);
		AddFlowInput("In", OnInput);
	}

	protected override void OnStop()
	{
		if (m_Entity == null || m_Entity.value == null || !(m_Entity.value.entity is WorldEntity worldEntity))
		{
			return;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		if (worldMapUnit != null)
		{
			MapObjSyncComponent component = worldMapUnit.GetComponent<MapObjSyncComponent>();
			if (component != null)
			{
				component.onRefresh = (Action<ObjectServerData>)Delegate.Remove(component.onRefresh, new Action<ObjectServerData>(OnChange));
			}
		}
	}

	private void OnInput(Flow f)
	{
		if (m_Entity == null || m_Entity.value == null)
		{
			m_Out.Call(f);
			return;
		}
		if (!(m_Entity.value.entity is WorldEntity worldEntity))
		{
			m_Out.Call(f);
			return;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		if (worldMapUnit != null)
		{
			MapObjSyncComponent component = worldMapUnit.GetComponent<MapObjSyncComponent>();
			if (component != null)
			{
				component.onRefresh = (Action<ObjectServerData>)Delegate.Combine(component.onRefresh, new Action<ObjectServerData>(OnChange));
			}
		}
	}

	private void OnChange(ObjectServerData data)
	{
		m_Complete = data.complete;
		m_Step = (int)data.stateData.step;
		m_ChangeOutput.Call(default);
	}
}
