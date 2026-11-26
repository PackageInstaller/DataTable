using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("相机是否正在被其他业务占用【关卡相机】", 0)]
[Category("世界/通用/相机")]
[Description("相机是否正在被其他业务占用【关卡相机】")]
public class IsCameraBusy : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("正在被占用", GetValue);
	}

	private bool GetValue()
	{
		return CameraManager.IsCameraBusy();
	}
}
