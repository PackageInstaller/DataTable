using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("玩家输入控制", 0)]
[Description("玩家输入控制")]
public class PlayerInputControl : CommonOneBaseAction
{
	[Name("勾选禁止输入, 反之恢复", 0)]
	public bool forbidInput;

	protected override string info
	{
		get
		{
			if (!forbidInput)
			{
				return "恢复玩家输入";
			}
			return "禁止玩家输入";
		}
	}

	protected override bool OnPlay()
	{
		InputManager.ForbidInput(forbidInput);
		return true;
	}
}
