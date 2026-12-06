using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffBlowing : DCombatBuffCreateBullet
{
	protected override void LifeExtend()
	{
		base.LifeExtend();
		_life *= 1f - _core.Self.GetAttributeValue(CharacterAttribKey.BlowingResist).ToFloat10000();
	}
}
