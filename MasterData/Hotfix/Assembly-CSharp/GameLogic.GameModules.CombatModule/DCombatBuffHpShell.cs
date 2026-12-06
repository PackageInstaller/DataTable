using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffHpShell : DCombatBuff
{
	private int _shellHp;

	private int _maxShellHp;

	public int ShellHp => _shellHp = _core.GetHpShellValue(this);

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		DCombatDefine.CombatContext combatContext = _core.Self.SnapshotCombatContext();
		bool flag = _buffData.intParam[0] == 1;
		CharacterAttribKey key = (CharacterAttribKey)_buffData.intParam[1];
		float mul = _buffData.floatParam[0].ToFloat10000();
		float num = _buffData.floatParam[1].ToFloat10000();
		int x = (flag ? combatContext.attributes.Get(key) : _instigator.attributes.Get(key));
		if (num > 0f)
		{
			_maxShellHp = x.Multi(num);
		}
		else
		{
			_maxShellHp = x.Multi(mul);
		}
		_maxShellHp += _buffData.intParam[2];
		_maxShellHp = _maxShellHp.Multi(GetCountBonus);
		if (_shellHp == 0)
		{
			_shellHp = x.Multi(mul);
			_shellHp += _buffData.intParam[2];
			_shellHp = _shellHp.Multi(GetCountBonus);
		}
		_core.AddHpShell(this, _shellHp, _maxShellHp);
	}

	public override void Cancel()
	{
		_shellHp = _core.RemoveHpShell(this);
	}

	public override DCombatBuffData ToData()
	{
		DCombatBuffData dCombatBuffData = base.ToData();
		dCombatBuffData.intParams = new int[1] { _shellHp };
		return dCombatBuffData;
	}

	public override void FromData(DCombatBuffData data)
	{
		base.FromData(data);
		if (data.intParams != null && data.intParams.Length != 0)
		{
			_shellHp = data.intParams[0];
		}
	}
}
