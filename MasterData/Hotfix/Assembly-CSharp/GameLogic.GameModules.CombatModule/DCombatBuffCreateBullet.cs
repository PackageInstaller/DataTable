using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffCreateBullet : DCombatBuff
{
	private DCombatBulletSkill _bullet;

	private bool _needClearBullet;

	protected override void Start()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(sig_EffectDestroyOnTimeEnd);
		_needClearBullet = false;
		if (!_buffData.stringParam[2].IsNullOrEmpty())
		{
			string[] array = _buffData.stringParam[2].Split('|');
			if (array.Length >= 3 && array.Length == 3)
			{
				_needClearBullet = true;
			}
		}
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (_bullet != null && _needClearBullet)
		{
			_bullet.Term();
		}
		_bullet = null;
		string bulletName = ActionEvent_bullet.BUL_SRC_PATH + _buffData.stringParam[0];
		int bulletID = _buffData.intParam[0];
		int num = _buffData.intParam[1];
		int num2 = _buffData.intParam[2];
		float speed = _buffData.floatParam[0];
		string alias = _buffData.stringParam[1];
		bool followPos = true;
		bool followRot = true;
		Transform bindPoint = null;
		if (!_buffData.stringParam[2].IsNullOrEmpty())
		{
			string[] array = _buffData.stringParam[2].Split('|');
			if (array.Length >= 3)
			{
				followPos = array[0].ToLower().Contains("true");
				followRot = array[1].ToLower().Contains("true");
				if (_core.Self.BindChar != null && _core.Self.BindChar.ActiveModel != null)
				{
					bindPoint = _core.Self.BindChar.ActiveModel[array[2]];
				}
			}
		}
		Skill skill = null;
		if (num > 0)
		{
			skill = _instigator?.combater?.BindChar?.SkillSystem?.GetSkillById(num);
		}
		_bullet = _core.Self.CreateBullet(bulletName, alias, bindPoint, followPos, followRot, DCombatDefine.EffectSource.Buff, bulletID, skill, speed, 0, _instigator?.combater);
		if (_bullet != null && num2 > 0)
		{
			if (num2 == 2)
			{
				_bullet.SetTarget(_core.Self);
			}
			else if (_instigator != null)
			{
				_bullet.SetTarget(_instigator.combater);
			}
		}
	}

	public override void Cancel()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(sig_EffectDestroyOnTimeEnd);
		if (_bullet != null && _needClearBullet)
		{
			_bullet.Term();
		}
		_bullet = null;
	}

	private void sig_EffectDestroyOnTimeEnd(CommonEffect effect)
	{
		if (_bullet == effect.GetComponent<DCombatBulletSkill>())
		{
			_bullet = null;
		}
	}
}
