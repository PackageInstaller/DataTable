using Lens.Framework;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("世界/通用/UI")]
[Name("注册物件警戒HUD", 0)]
[Description("为玩法中指定物体注册ItemAlert警戒HUD。需传入EntityHandle，通常连接「CreatePlayableObjectEntitiesWithTag」的「Entity(单个对象创建时)」输出")]
public class RegistItemAlertHud : WorldFlowNode
{
	[Name("显示", 0)]
	public bool m_Show = true;

	private FlowOutput m_Out;

	private ValueInput<EntityHandle> m_EntityInput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_EntityInput = AddValueInput<EntityHandle>("物件实体");
	}

	private void OnInput(Flow f)
	{
		EntityHandle entityHandle = m_EntityInput?.value;
		if (entityHandle == null || entityHandle.entity == null)
		{
			m_Out.Call(f);
			return;
		}
		WorldEntity worldEntity = entityHandle.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			m_Out.Call(f);
			return;
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.ItemAlert);
		commonArgs.SetValue("userToken", new ItemAlertToken
		{
			owner = entityHandle,
			showAlert = m_Show
		});
		commonArgs.SetValue("register", value: true);
		worldEntity.Transmit(ETransmitType.RefreshHUD, commonArgs);
		ClassManager.Free(commonArgs);
		m_Out.Call(f);
	}
}
