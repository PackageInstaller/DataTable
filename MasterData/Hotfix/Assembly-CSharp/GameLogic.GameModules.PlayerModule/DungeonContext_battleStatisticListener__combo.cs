using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__combo : DungeonContext_battleStatisticListener
{
	private int _max;

	private int _this;

	private float _lastComboTime;

	private int _owner = -1;

	public DungeonContext_battleStatisticListener__combo()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(callback_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HitMe>(callback_CombatHitMe);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(callback_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HitMe>(callback_CombatHitMe);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_owner = in_addedParam;
	}

	public override int GetValue()
	{
		return _max;
	}

	private void callback_CombatHarmConfirm(GameData_Bullet bulletData, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if (in_foot != null && in_foot.Team != null && in_ass != null && LC != null && !LC.IsRecordStopped && (bulletData == null || !DCombatBulletSkill.InTrait(bulletData.result, DCombatDefine.BulletResult.Heal)) && in_foot.Valid && in_foot.Team.ID == _owner)
		{
			if (GLMisc.GetFrameTime() - _lastComboTime > (float)GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_COMBO_TIME))
			{
				_this = 1;
			}
			else
			{
				_this++;
			}
			_lastComboTime = GLMisc.GetFrameTime();
			int num = Mathf.Max(_max, _this);
			if (num > _max)
			{
				in_foot.CheckSkillAux(16, in_foot, in_ass, new long[2] { _max, num });
			}
			_max = num;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__combo>()?.Invoke(_owner, _max, _this);
			if (in_foot.InManual)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_PlayerComboInfo__Refresh>(new object[1] { _this });
			}
		}
	}

	private void callback_CombatHitMe(DCombater beHit)
	{
		_lastComboTime = 0f;
	}
}
