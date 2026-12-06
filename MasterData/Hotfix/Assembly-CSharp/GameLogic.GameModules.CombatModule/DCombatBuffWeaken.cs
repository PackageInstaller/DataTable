using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffWeaken : DCombatBuff
{
	private float _weakenLength;

	private float _weakenBeginTime;

	protected override void Start()
	{
		_weakenLength = 0f;
		if (_core.Self != null && _core.Self.BindChar != null && _core.Self.BindChar.Data != null && !_core.Self.BindChar.Data.weakTime.IsNullOrEmpty())
		{
			int shieldBreakCounter = _core.Self.ShieldBreakCounter;
			string[] array = _core.Self.BindChar.Data.weakTime.Split('|');
			shieldBreakCounter = Mathf.Clamp(shieldBreakCounter, 1, array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				if (i + 1 == shieldBreakCounter)
				{
					float.TryParse(array[i], out _weakenLength);
					break;
				}
			}
		}
		_weakenBeginTime = GLMisc.GetFrameTime();
	}

	protected override void Update()
	{
		base.Update();
		if (_weakenLength > 0f && _core != null && _core.Self != null && _core.Self.Alive)
		{
			int point = (int)(Mathf.Clamp01((GLMisc.GetFrameTime() - _weakenBeginTime) / _weakenLength) * (float)_core.Self.MaxShieldPoint);
			Singleton<SignalManager>.Get().Find<Signal_Combat__FakeShieldPointChange>()?.Invoke(_core.Self, point);
		}
	}

	protected override void Trigger()
	{
		DCombater self = _core.Self;
		if (self.Valid && self.Alive)
		{
			_core.weakenBuffs.Add(this);
			if (_core.weakenBuffs.Count == 1)
			{
				CommonModel activeModel = _core.BindChar.ActiveModel;
				activeModel.StopMove();
				activeModel.PlayAnimation(_buffData.stringParam[1], loop: false, 0.3f);
				activeModel.PlayAnimationQueue(_buffData.stringParam[0], loop: true, 0.3f);
				activeModel.ChangeDefaultActionName(_buffData.stringParam[0]);
				_core.statusParams.priority = 40;
				self.SetState(DCombatDefine.State.Status);
			}
		}
	}

	public override void Cancel()
	{
		if (_core.weakenBuffs.Remove(this) && _core.weakenBuffs.Count == 0 && _core.Self.Valid && _core.Self.Alive)
		{
			_core.Self.SetToIdle();
			_core.Self.EarnShieldPoint(_core.Self.MaxShieldPoint);
		}
	}
}
