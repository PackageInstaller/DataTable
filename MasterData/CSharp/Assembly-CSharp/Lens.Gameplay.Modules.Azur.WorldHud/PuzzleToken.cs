using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class PuzzleToken : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public bool isScan;

	public string path;

	public EntityHandle owner { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
		isScan = false;
		path = string.Empty;
	}
}
