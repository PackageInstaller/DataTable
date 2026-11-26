using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Hud显隐", 0)]
[Category("世界/通用/UI")]
[Description("Hud显隐")]
public class ShowHud : WorldFlowNode
{
	[Name("显示", 0)]
	public bool m_Show = true;

	[Name("Entity", 0)]
	private ValueInput<EntityHandle> m_Entity;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_Entity = AddValueInput<EntityHandle>("标记的Entity");
	}

	private void OnInput(Flow f)
	{
		EntityHandle entityHandle = ((m_Entity?.value == null) ? entity : m_Entity.value);
		if (entityHandle != null && entityHandle.IsValid())
		{
			if (entityHandle.entity.IsWaitDelete() || EntityManager.CheckIsInRemoveCache(entityHandle.entity.data.entityId))
			{
				m_Out.Call(f);
				return;
			}
			SetLegacyHudVisible(entityHandle);
			SetHud2Visible(entityHandle);
		}
		m_Out.Call(f);
	}

	private void SetLegacyHudVisible(EntityHandle target)
	{
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
		target.entity.Transmit(m_Show ? ETransmitType.ShowAllHud : ETransmitType.HideAllHud, commonArgs);
	}

	private void SetHud2Visible(EntityHandle target)
	{
		if (target.entity is WorldEntity worldEntity)
		{
			ulong worldUnitId = worldEntity.worldData.worldUnitId;
			if (worldUnitId != 0L)
			{
				AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId)?.HUDComponent.SetVisible(m_Show, WorldHudDefine.EHudHideReason.Blueprint);
			}
		}
	}
}
