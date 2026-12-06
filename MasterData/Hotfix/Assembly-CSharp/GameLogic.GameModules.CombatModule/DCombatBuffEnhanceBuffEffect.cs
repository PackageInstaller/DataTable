using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffEnhanceBuffEffect : DCombatBuff
{
	private float _enhance;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		string in_alias = _buffData.stringParam[0];
		_enhance = _buffData.floatParam[0].ToFloat10000() * (float)_count;
		_core.Self.UpdateBuffEnhance(in_alias, _enhance, in_add: true);
	}

	public override void Cancel()
	{
		string in_alias = _buffData.stringParam[0];
		_core.Self.UpdateBuffEnhance(in_alias, _enhance, in_add: false);
	}
}
