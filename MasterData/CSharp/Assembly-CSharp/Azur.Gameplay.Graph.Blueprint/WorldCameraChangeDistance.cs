using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("mainCamera 相机调整视距", 0)]
[Category("世界/通用/相机")]
[Description("mainCamera 相机调整视距")]
public class WorldCameraChangeDistance : WorldFlowNode
{
	[Name("相机最远距离, 负数代表重置", 0)]
	public ValueInput<float> maxDis;

	private bool hadRun;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		maxDis = AddValueInput<float>("相机最远距离, <=0 重置");
		hadRun = false;
	}

	private void OnInput(Flow f)
	{
		float value = maxDis.value;
		if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
		{
			if (value > 0f)
			{
				newBigWorldCameraTacticsManager.SetCameraDis(value);
				newBigWorldCameraTacticsManager.fixFollow.SetEnable(enable: false);
				hadRun = true;
			}
			else
			{
				newBigWorldCameraTacticsManager.fixFollow.SetEnable(enable: true);
				newBigWorldCameraTacticsManager.ResetCameraDirectionToCharacterOrientation();
			}
		}
		else
		{
			MJLog.LogError("[WorldCameraChangeDistance] cant find camera");
		}
	}

	protected override void OnStop()
	{
		if (hadRun && maxDis.value <= 0f && CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
		{
			newBigWorldCameraTacticsManager.fixFollow.SetEnable(enable: true);
			newBigWorldCameraTacticsManager.ResetCameraDirectionToCharacterOrientation();
		}
		hadRun = false;
		base.OnStop();
	}
}
