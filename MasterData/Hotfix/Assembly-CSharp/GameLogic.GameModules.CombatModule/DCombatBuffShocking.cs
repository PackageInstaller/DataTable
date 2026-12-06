using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffShocking : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		_core.shockBuffs.Add(this);
	}

	public override void Cancel()
	{
		_core.shockBuffs.Remove(this);
	}

	protected override void LifeExtend()
	{
		base.LifeExtend();
		_life *= 1f - _core.Self.GetAttributeValue(CharacterAttribKey.ShockingResist).ToFloat10000();
	}
}
