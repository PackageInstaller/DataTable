using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("世界/通用")]
[Description("覆写行为树参数")]
[Name("覆写行为树参数", 0)]
public class OverrideBevTreeParam : WorldEventNode
{
	[BlackboardOnly]
	[Name("entity id", 0)]
	public BBParameter<int> entityId;

	[BlackboardOnly]
	[Name("worldmap id", 0)]
	public BBParameter<int> senderWorldMapId;

	[BlackboardOnly]
	public BBParameter<int> intValue;

	[BlackboardOnly]
	public BBParameter<string> strValue;

	[BlackboardOnly]
	public BBParameter<Vector3> v3Value;

	[BlackboardOnly]
	public BBParameter<bool> boolValue;

	[Name("不填id时发送给自身", 0)]
	public BBParameter<bool> sendToSelf;

	protected override void RegisterPorts()
	{
		AddFlowInput("", OnInput);
	}

	private void OnInput(Flow f)
	{
		status = Status.Running;
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		AddBlackBoardValues(overrideParamsData);
		Entity entity = null;
		if (entityId != null && entityId.GetValue() != 0)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(entityId.GetValue());
			if (entityHandle != null && entityHandle.entity != null)
			{
				entity = entityHandle.entity;
			}
		}
		else if (senderWorldMapId != null && senderWorldMapId.GetValue() != 0)
		{
			entity = AzurWorld.WorldMapMgr.TryGetEntity(senderWorldMapId.GetValue()).entity;
		}
		else if (sendToSelf != null && sendToSelf.value)
		{
			EntityHandle entityHandle2 = this.entity;
			if (entityHandle2 != null && entityHandle2.entity != null)
			{
				entity = entityHandle2.entity;
			}
		}
		if (entity != null)
		{
			entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
		}
		else
		{
			entityId?.GetValue();
			senderWorldMapId?.GetValue();
		}
		ClassManager.Free(overrideParamsData);
		status = Status.Success;
	}

	protected virtual void AddBlackBoardValues(OverrideParamsData args)
	{
		if (intValue != null && !string.IsNullOrEmpty(intValue.name))
		{
			args.intOverrideParamDict.set_Item(intValue.name, intValue.value);
		}
		if (strValue != null && !string.IsNullOrEmpty(strValue.name))
		{
			args.stringOverrideParamDict.set_Item(strValue.name, strValue.value);
		}
		if (v3Value != null && !string.IsNullOrEmpty(v3Value.name))
		{
			args.v3OverrideParamDict.set_Item(v3Value.name, v3Value.value);
		}
		if (boolValue != null && !string.IsNullOrEmpty(boolValue.name))
		{
			args.boolOverrideParamDict.set_Item(boolValue.name, boolValue.value);
		}
	}
}
