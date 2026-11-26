using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("相机退出【关卡相机】", 0)]
[Category("世界/通用/相机")]
[Description("相机退出【关卡相机】")]
public class WorldCameraExit : WorldFlowNode
{
	[Name("融合时间", 0)]
	public BBParameter<float> exitTime = 3f;

	[Name("镜头ID", 0)]
	public BBParameter<int> cameraConfigId;

	public ValueInput<bool> m_MoveListenerToPlayer;

	private FlowOutput m_Out;

	[Name("奇波解谜相机生命周期", 0)]
	public bool puzzleCamera;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("退出完成");
		AddFlowInput("In", OnInput);
		m_MoveListenerToPlayer = AddValueInput<bool>("声音接受源移回玩家");
	}

	private void OnInput(Flow f)
	{
		int configId = GetConfigId();
		if (puzzleCamera)
		{
			AzurWorld.WorldCameraMgr.ExitPuzzleCamera(exitTime.value, () =>
			{
				OnBlendComplete(f);
			}, configId);
		}
		else
		{
			AzurWorld.WorldCameraMgr.ExitCamera(exitTime.value, () =>
			{
				OnBlendComplete(f);
			}, WorldCameraConst.EBlendStyle.EaseInOut, configId);
		}
	}

	private int GetConfigId()
	{
		if (cameraConfigId == null)
		{
			return 0;
		}
		return cameraConfigId.value;
	}

	private void OnBlendComplete(Flow f)
	{
		if (m_MoveListenerToPlayer.value)
		{
			EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
		}
		m_Out.Call(f);
	}
}
