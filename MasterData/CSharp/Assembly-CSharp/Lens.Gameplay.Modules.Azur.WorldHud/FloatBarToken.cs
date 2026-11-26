using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class FloatBarToken : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public float reduceHp;

	public float current;

	public float max;

	public EntityHandle owner { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
		reduceHp = 0f;
		current = 0f;
		max = 0f;
	}
}
