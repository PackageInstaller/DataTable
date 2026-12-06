using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSpeedRatio : DCombatBuff
{
	public float ratio = 1f;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		ratio = _buffData.floatParam[0].ToFloat10000() * GetCountBonus;
		_core.Self.ResetSpeedRatio();
	}

	protected override void LifeExtend()
	{
		base.LifeExtend();
		if (_buffData.buffAlias.LineSpliteContain_and("Trapped"))
		{
			_life *= 1f - _core.Self.GetAttributeValue(CharacterAttribKey.FixingResist).ToFloat10000();
		}
	}

	public override void Cancel()
	{
		ratio = 1f;
		_core.Self.ResetSpeedRatio();
	}
}
