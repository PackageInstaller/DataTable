using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class TaskTipToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public int taskId;

	public EntityHandle owner { get; set; }
}
