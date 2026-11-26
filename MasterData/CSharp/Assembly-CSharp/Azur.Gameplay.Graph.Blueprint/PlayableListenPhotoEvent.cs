using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("玩法相机拍照回调", 0)]
[Category("世界/玩法")]
[Description("相机玩法拍照结束")]
public class PlayableListenPhotoEvent : WorldFlowNode
{
	private FlowOutput m_SCb;

	private FlowOutput m_FCb;

	private Flow m_InFlow;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		m_SCb = AddFlowOutput("SuccessCallback");
		m_FCb = AddFlowOutput("FailCallback");
		AddFlowInput("In", (Flow f) =>
		{
			m_InFlow = f;
			DriveManager.AddDrive(EExternalDrive.ProtoPlayableEnd, ProtoPlayableEnd);
			o.Call(f);
		});
	}

	private void ProtoPlayableEnd(BaseDriveArgs _args)
	{
		if (_args is CommonIntDriveArgs commonIntDriveArgs)
		{
			if (commonIntDriveArgs.intVal == 1)
			{
				m_SCb.Call(m_InFlow);
			}
			else
			{
				m_FCb.Call(m_InFlow);
			}
		}
	}
}
