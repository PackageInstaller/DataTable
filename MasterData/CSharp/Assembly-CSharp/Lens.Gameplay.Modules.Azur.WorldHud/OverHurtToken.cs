using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class OverHurtToken : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public EntityHandle owner { get; set; }

	public ulong fromId { get; set; }

	public int deltProgress { get; set; }

	public bool isNetSync { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
		fromId = 0uL;
		deltProgress = 0;
		isNetSync = false;
	}
}
