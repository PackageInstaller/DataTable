using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切换坐骑", 0)]
[Category("世界/通用/战斗")]
[Description("切换坐骑/下坐骑")]
public class SwitchMount : WorldFlowNode
{
	private FlowInput m_Input;

	private FlowOutput m_Success;

	private FlowOutput m_Fail;

	private ValueInput<bool> m_RideOn;

	private ValueInput<bool> m_IsForce;

	private ValueInput<bool> m_WaitResponse;

	public override string name => "切换坐骑/下坐骑";

	protected override void RegisterPorts()
	{
		m_Input = AddFlowInput("In", OnInput);
		m_Success = AddFlowOutput("Success");
		m_Fail = AddFlowOutput("Fail");
		m_RideOn = AddValueInput<bool>("上/下坐骑");
		m_IsForce = AddValueInput<bool>("isForce");
		m_WaitResponse = AddValueInput<bool>("waitResponse");
	}

	private void OnInput(Flow f)
	{
		if (m_RideOn.value)
		{
			ulong equipMountId = AzurWorld.mountMgr.GetEquipMountId();
			AzurWorld.mountMgr.ReqRideMount(equipMountId, OnPlayerStatusChanged);
		}
		else if (m_IsForce.value)
		{
			(AzurWorld.playerMgr.myPlayerUnitAdapter as MyPlayerUnitAdapter)?.ForceLeaveMount(OnPlayerStatusChanged);
		}
		else
		{
			AzurWorld.mountMgr.ReqLeaveMount(m_IsForce.value, OnPlayerStatusChanged);
		}
		if (!m_WaitResponse.value)
		{
			m_Success.Call(f);
		}
	}

	private void OnPlayerStatusChanged(int errorCode, object msg)
	{
		if (m_WaitResponse.value)
		{
			m_Success.Call(default);
		}
	}
}
