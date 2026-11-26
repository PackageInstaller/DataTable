using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("通知重复引导启动或取消")]
[Name("通知重复引导启动或取消", 0)]
public class NotifyGuideRestart : ActionTask
{
	[Name("启动重复引导ID", 0)]
	public int guideID;

	[Name("是否取消引导", 0)]
	public bool isCancel;

	protected override string info
	{
		get
		{
			if (!isCancel)
			{
				return $"启动重复引导ID: {guideID}";
			}
			return "取消重复引导";
		}
	}

	protected override void OnExecute()
	{
		if (isCancel)
		{
			EventAdapter<EGuideEvents>.instance.Dispatch(EGuideEvents.CancelRepeatGuide);
		}
		else
		{
			EventAdapter<EGuideEvents>.instance.Dispatch(EGuideEvents.RepeatGuidStart, VarList.Get() < guideID);
		}
		EndAction(success: true);
	}
}
