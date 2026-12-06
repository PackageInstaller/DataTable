namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffQTEReady : DCombatBuff
{
	private CommonEffect _effectStart;

	private CommonEffect _effectState;

	protected override void Start()
	{
		DCombater self = _core.Self;
		if (self.BindChar != null && self.BindChar.ActiveModel != null)
		{
			_effectStart = self.CreateEffect("Prefab/Effect/Effect_Weak_Begin", null, self.BindChar.ActiveModel["v_body"], followPos: true, followRot: true, DCombatDefine.EffectSource.Buff);
			_effectState = self.CreateEffect("Prefab/Effect/Effect_Weak_State", null, self.BindChar.ActiveModel["v_weak"], followPos: true, followRot: true, DCombatDefine.EffectSource.Buff);
		}
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		DCombater self = _core.Self;
		if (self.Valid && self.Alive)
		{
			_core.qteReadyBuffs.Add(this);
		}
	}

	public override void Cancel()
	{
		DCombater self = _core.Self;
		if (self != null)
		{
			_core.qteReadyBuffs.Remove(this);
			if (_effectStart != null)
			{
				self.DestroyEffect(_effectStart);
			}
			if (_effectState != null)
			{
				self.DestroyEffect(_effectState);
			}
		}
	}
}
