using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("使用引导")]
[Name("使用引导", 0)]
public class DoGuide : ActionTask
{
	[Name("引导Id", 0)]
	public BBParameter<int> guideId;

	[Name("引导参数", 0)]
	public List<GuideParam> guideParams = new List<GuideParam>();

	[Name("等待完成", 0)]
	public bool WaitEnd;

	private bool m_triggered;

	protected override string info => "启用引导:" + guideId;

	protected override void OnExecute()
	{
		m_triggered = false;
		if (!CameraManager.IsCurrentCamera(ECameraType.UltimateSkill))
		{
			TriggerGuide();
		}
	}

	protected override void OnUpdate()
	{
		if (!m_triggered && !CameraManager.IsCurrentCamera(ECameraType.UltimateSkill))
		{
			TriggerGuide();
		}
	}

	private void TriggerGuide()
	{
		KiboDuelSystemManager kiboDuelSystemMgr = AzurWorld.KiboDuelSystemMgr;
		if ((kiboDuelSystemMgr != null && kiboDuelSystemMgr.isQuit) || AzurWorld.IsExiting)
		{
			EndAction(success: false);
			return;
		}
		m_triggered = true;
		if (guideId != null && guideId.value != 0)
		{
			TriggerGuideEventArgs e = ClassManager.Get<TriggerGuideEventArgs>();
			e.guideId = guideId.value;
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
			ClassManager.Free(e);
		}
		else
		{
			TriggerGuideParamEventArgs e2 = ClassManager.Get<TriggerGuideParamEventArgs>();
			e2.guideParams = guideParams;
			ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e2);
			ClassManager.Free(e2);
		}
		if (WaitEnd)
		{
			DriveManager.AddDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
		}
		else
		{
			EndAction();
		}
	}

	protected override void OnStop()
	{
		if (WaitEnd)
		{
			DriveManager.RemoveDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
		}
	}

	private void OnEvent_GuideEnd(BaseDriveArgs args)
	{
		if ((args as CommonIntDriveArgs).intVal == guideId.value)
		{
			EndAction();
		}
	}
}
