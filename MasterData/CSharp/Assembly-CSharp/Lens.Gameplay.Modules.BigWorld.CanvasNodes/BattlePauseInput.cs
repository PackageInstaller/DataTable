using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("控制屏蔽输入:true=屏蔽/false=解除")]
[Name("控制屏蔽输入", 0)]
public class BattlePauseInput : ActionTask
{
	[Name("是否屏蔽输入", 0)]
	public BBParameter<bool> pauseInput = false;

	protected override string info
	{
		get
		{
			if (!pauseInput.value)
			{
				return "解除屏蔽";
			}
			return "屏蔽输入";
		}
	}

	protected override void OnExecute()
	{
		InputManager.ForbidInput(pauseInput.value, InputManager.EForbidInputReason.BattleField);
		UIManager.SetGloableMaskEnable("guide", pauseInput.value);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
