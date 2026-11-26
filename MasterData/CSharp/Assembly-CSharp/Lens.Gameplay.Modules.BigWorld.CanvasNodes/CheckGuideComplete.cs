using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Condition")]
[Description("判断引导是否完成")]
[Name("判断引导是否完成", 0)]
public class CheckGuideComplete : ConditionTask
{
	public BBParameter<int> interGuideId;

	private bool isGuideCheck;

	[Name("是否为本地引导cache判断", 0)]
	public bool isLocal;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (isLocal ? WorldAdapter.GetIsLocalGuidComplete(interGuideId.value) : WorldAdapter.GetIsGuidComplete(interGuideId.value, isCheckOne: false))
		{
			isGuideCheck = true;
		}
		else
		{
			DriveManager.AddDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
		}
	}

	protected override bool OnCheck()
	{
		return isGuideCheck;
	}

	private void OnEvent_GuideEnd(BaseDriveArgs args)
	{
		if ((args as CommonIntDriveArgs).intVal == interGuideId.value)
		{
			isGuideCheck = true;
		}
		DriveManager.RemoveDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		DriveManager.RemoveDrive(EExternalDrive.DoGuideEnd, OnEvent_GuideEnd);
	}
}
