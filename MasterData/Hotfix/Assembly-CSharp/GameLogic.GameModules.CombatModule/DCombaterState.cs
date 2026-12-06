using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public abstract class DCombaterState : IDisposable
{
	protected List<CommonEffect> _effEndWithinState = new List<CommonEffect>();

	protected List<CommonEffect> _effStopFollowWithinState = new List<CommonEffect>();

	private List<int> _buffIdWithinState = new List<int>();

	private DCombatCore _core;

	protected bool _canFinish;

	public bool isQuit;

	public abstract byte Priority { get; }

	public abstract DCombatDefine.State Type { get; }

	public DCombatCore Core => _core;

	public bool CanFinish => _canFinish;

	public void Bind(DCombatCore core)
	{
		_core = core;
		isQuit = false;
		Begin();
	}

	public void Dispose()
	{
		End();
		for (int i = 0; i < _effEndWithinState.Count; i++)
		{
			if (_effEndWithinState.get_Item(i) != null)
			{
				_effEndWithinState.get_Item(i).Term();
			}
		}
		_effEndWithinState.Clear();
		for (int j = 0; j < _effStopFollowWithinState.Count; j++)
		{
			if (_effStopFollowWithinState.get_Item(j) != null)
			{
				Core.Self.StopFollowEffect(_effStopFollowWithinState.get_Item(j));
			}
		}
		_effStopFollowWithinState.Clear();
		for (int k = 0; k < _buffIdWithinState.Count; k++)
		{
			Core.Self.DestroyBuffByBuffId(_buffIdWithinState.get_Item(k), isQuit);
		}
		_buffIdWithinState.Clear();
		ObjectCache<DCombaterState>.Recycle(this);
	}

	public abstract DCombatDefine.State Update(float deltaTime_ori, float deltaTime_scaled);

	protected abstract void Begin();

	protected abstract void End();

	protected CommonEffect CreateEffect(string effName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, bool actionEndStopFollow)
	{
		if (!string.IsNullOrEmpty(effName))
		{
			if (effName.get_Chars(0) == '#')
			{
				effName = this.ExecuteScriptString(effName.Substring(1), "effect_name");
			}
			CommonEffect commonEffect = Core.Self.CreateEffect(effName, alias, Core.BindChar.ActiveModel[bindPoint], followPos, followRot, DCombatDefine.EffectSource.Action);
			if (commonEffect != null)
			{
				if (endWithAction)
				{
					_effEndWithinState.Add(commonEffect);
				}
				else if (actionEndStopFollow)
				{
					_effStopFollowWithinState.Add(commonEffect);
				}
				if (commonEffect.useAudio)
				{
					string value = _core.BindChar?.ActiveModelData?.sfxVoiceGroup;
					if (!string.IsNullOrEmpty(value))
					{
						commonEffect.SendMessage("Message_SetSwitch", value, SendMessageOptions.DontRequireReceiver);
					}
				}
				return commonEffect;
			}
		}
		return null;
	}

	protected void CreateBullet(string bulletName, string alias, string bindPoint, bool endWithAction, bool followPos, bool followRot, int bulletID, BulletEffectType bulletType, string effName, string effAlias, string effectBindPoint, DCombater target, float speed, Skill skill, int actionId)
	{
		if (bulletType == BulletEffectType.Effect)
		{
			CommonEffect commonEffect = Core.Self.CreateEffect(effName, effAlias, Core.BindChar.ActiveModel[effectBindPoint], followPos, followRot, DCombatDefine.EffectSource.Action);
			if (commonEffect != null)
			{
				commonEffect.SetAsBulletCarrier();
				if (endWithAction)
				{
					_effEndWithinState.Add(commonEffect);
				}
				DCombatBulletSkill dCombatBulletSkill = Core.Self.CreateBullet(bulletName, alias, commonEffect[bindPoint], followPos: true, followRot: true, DCombatDefine.EffectSource.Action, bulletID, skill, speed, actionId);
				if (dCombatBulletSkill != null && endWithAction)
				{
					_effEndWithinState.Add(dCombatBulletSkill);
				}
			}
			return;
		}
		Transform transform = null;
		switch (bulletType)
		{
		case BulletEffectType.Fly:
			transform = Core.BindChar.ActiveModel[bindPoint];
			break;
		case BulletEffectType.Target:
			transform = ((target == null || !target.Valid) ? Core.BindChar.ActiveModel[bindPoint] : target.BindChar.ActiveModel[bindPoint]);
			break;
		}
		if (transform != null)
		{
			DCombatBulletSkill dCombatBulletSkill2 = Core.Self.CreateBullet(bulletName, alias, transform, followPos, followRot, DCombatDefine.EffectSource.Action, bulletID, skill, speed, actionId);
			if (dCombatBulletSkill2 != null && endWithAction)
			{
				_effEndWithinState.Add(dCombatBulletSkill2);
			}
		}
	}

	protected void CreateBuff(int id, float length, bool withinState)
	{
		DCombatBuff dCombatBuff = Core.Self.CreateBuff(id, length, Core.Self.SnapshotCombatContext());
		if ((dCombatBuff != null) & withinState)
		{
			_buffIdWithinState.Add(dCombatBuff.ID);
		}
	}

	protected void SwitchOugiShow(bool in_ougi)
	{
		if (Core.Self.IsPlayer)
		{
			Core.Self.SetGoodVisualShow(in_ougi);
			if (!in_ougi && MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && !MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().IsRecordStopped)
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: true);
			}
		}
		Singleton<DCombatEffectManager>.Valid();
	}
}
