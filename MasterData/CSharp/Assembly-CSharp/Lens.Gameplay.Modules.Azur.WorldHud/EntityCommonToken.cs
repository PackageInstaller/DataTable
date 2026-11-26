using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class EntityCommonToken : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public EntityHandle owner { get; set; }

	public float floatValue { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
	}
}
