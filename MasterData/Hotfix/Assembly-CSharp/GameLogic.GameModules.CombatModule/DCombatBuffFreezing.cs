using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffFreezing : DCombatBuffCombatTimeScale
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
		base.Trigger();
		_core.Self.SetFollowEffectShow(in_show: false);
	}

	public override void Cancel()
	{
		base.Cancel();
		_core.Self.SetFollowEffectShow(in_show: true);
	}

	protected override void LifeExtend()
	{
		if (_instigator != null)
		{
			_life *= 1f + _instigator.attributes.GetCombatValue(CharacterAttribKey.BadBuffTimeExtend).ToFloat10000() + _instigator.attributes.GetCombatValue(CharacterAttribKey.ElementReactionBonus).ToFloat10000();
		}
		_life *= 1f - _core.Self.GetAttributeValue(CharacterAttribKey.FreezingResist).ToFloat10000();
	}
}
