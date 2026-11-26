using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("控制Debug战斗主界面开关")]
[Name("控制Debug战斗主界面开关", 0)]
public class ControlDebugBattlePage : ActionTask
{
	[Name("开启|关闭", 0)]
	public bool isOpen;

	protected override string info => "控制战斗主界面开关";

	protected override void OnExecute()
	{
		if (isOpen)
		{
			if (Application.isMobilePlatform)
			{
				UIManager.Open("pageSimulatorBattle");
			}
			else
			{
				UIManager.Open("pageSimulatorBattlePC");
			}
		}
		else if (Application.isMobilePlatform)
		{
			UIManager.Close("pageSimulatorBattle");
		}
		else
		{
			UIManager.Close("pageSimulatorBattlePC");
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
