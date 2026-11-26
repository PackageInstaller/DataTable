using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class EntityAndStrToken : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public string col;

	public bool needLvRedImg;

	public EntityHandle owner { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
		needLvRedImg = false;
	}
}
