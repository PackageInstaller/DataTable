using Azur.Gameplay.World.ScreenUI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("世界/通用/UI")]
[Name("WorldEntity/HeroEntity头顶追踪图标", 0)]
[Description("在实体头顶显示追踪图标，屏幕内跟随移动并显示距离，屏幕外在边缘指向实体方向。")]
public class EntityDodgeTipsNode : WorldFlowNode
{
	[Name("追踪目标Entity", 0)]
	private ValueInput<EntityHandle> m_entityInput;

	[Name("EntityTips配表Id", 0)]
	private ValueInput<int> m_cfgIdInput;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示", OnShowInput);
		AddFlowInput("隐藏", OnHideInput);
		m_entityInput = AddValueInput<EntityHandle>("目标实体");
		m_cfgIdInput = AddValueInput<int>("EntityTips配表Id");
	}

	private void OnShowInput(Flow f)
	{
		EntityHandle entityHandle = m_entityInput?.value;
		if (entityHandle != null && entityHandle.entity != null)
		{
			int cfgId = m_cfgIdInput?.value ?? (-1);
			AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Common, 9999999f, cfgId, null, null, ScreenUIDefine.ERefreshType.Add, ScreenUIDefine.EScreenUIType.HeadTip);
		}
	}

	private void OnHideInput(Flow f)
	{
		EntityHandle entityHandle = m_entityInput?.value;
		if (entityHandle != null && entityHandle.entity != null)
		{
			AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityHandle.entity.data.entityId);
		}
	}
}
