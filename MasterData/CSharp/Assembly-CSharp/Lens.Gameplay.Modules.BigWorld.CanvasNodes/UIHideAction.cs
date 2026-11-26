using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("隐藏UI")]
[Name("隐藏UI", 0)]
public class UIHideAction : ActionTask
{
	[Flags]
	public enum EHideType
	{
		BossHud = 1,
		HealthBar = 2,
		ControlPage = 4
	}

	[Name("隐藏类型", 0)]
	public EHideType HideType;

	[Name("隐藏", 0)]
	public bool Hide;

	protected override string info => "隐藏UI";

	protected override void OnExecute()
	{
		if (Hide)
		{
			if (!HideType.HasFlag(EHideType.BossHud))
			{
			}
		}
		else
		{
			HideType.HasFlag(EHideType.BossHud);
		}
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
