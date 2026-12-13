using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class SkillPredictStartProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessSkillPredictStart actionProcessSkillPredictStart))
		{
			End();
			return;
		}
		SkillPredictInfo predictInfo = actionProcessSkillPredictStart.m_skillPredictInfo;
		BattleActorInfo actorInfo = BattleActorInfoManager.Instance.GetActor(predictInfo.m_srcActorId);
		if (actorInfo == null)
		{
			End();
			return;
		}
		Debug.Log("技能预警开始：" + predictInfo.m_srcActorId + "  " + predictInfo.m_predictedSkillId + "  " + predictInfo.m_id);
		if (isInstant)
		{
			MoveToTarget(predictInfo, actorInfo);
			return;
		}
		float num = 0f;
		if (actorInfo.IsVisible)
		{
			num = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(actorInfo.RawLocation, false);
		}
		Singleton<TimerManager>.Instance.Start(num + 0.2f, () =>
		{
			MoveToTarget(predictInfo, actorInfo);
		});
	}

	private void MoveToTarget(SkillPredictInfo _1, BattleActorInfo _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1.m_predictedSkillId);
		if (configDataSkillInfo == null)
		{
			return;
		}
		if (!isInstant)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SkillPredictStartTip), _1.Name, configDataSkillInfo.PredictTurnCount + 1, ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey)));
		}
		if (configDataSkillInfo.PredictTargetLockType == 0 && _1.m_lockedActorId.HasValue)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1.m_lockedActorId.Value);
			if (isInstant)
			{
				LockActor(_1);
				return;
			}
			float num = 0f;
			if (_1.IsVisible)
			{
				num = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(actor.RawLocation, false);
			}
			Singleton<TimerManager>.Instance.Start(num + 0.2f, () =>
			{
				LockActor(_1);
			});
		}
		else if (configDataSkillInfo.PredictTargetLockType == 1 && _1.m_lockedLocation.HasValue)
		{
			if (isInstant)
			{
				LockGrid(_1, _1);
				return;
			}
			float num2 = 0f;
			if (_1.IsVisible)
			{
				num2 = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1.m_lockedLocation.Value, false);
			}
			Singleton<TimerManager>.Instance.Start(num2 + 0.2f, () =>
			{
				LockGrid(_1, _1);
			});
		}
		else
		{
			if (configDataSkillInfo.PredictTargetLockType != 2)
			{
				return;
			}
			string tip = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SkillPredictStartTip), _1.Name, configDataSkillInfo.PredictTurnCount + 1, ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey));
			if (isInstant)
			{
				ShowWarningUI(_1, tip);
				return;
			}
			float num3 = 0f;
			if (_1.IsVisible)
			{
				num3 = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(_1.Location, false);
			}
			Singleton<TimerManager>.Instance.Start(num3 + 0.2f, () =>
			{
				ShowWarningUI(_1, tip);
			});
		}
	}

	private void LockActor(SkillPredictInfo _1)
	{
		if (_1.m_lockedActorId.HasValue)
		{
			int value = _1.m_lockedActorId.Value;
			int num = 0;
			if (_1.m_lockedActorId2.HasValue)
			{
				num = _1.m_lockedActorId2.Value;
			}
			Debug.Log($"技能预警锁定角色：{value}, {num}");
			Singleton<BattlePredictManager>.Instance.AddPredictEffect(_1, value, num);
		}
		End();
	}

	private void LockGrid(SkillPredictInfo _1, BattleActorInfo _1)
	{
		if (_1.m_lockedLocation.HasValue)
		{
			Grid2D? lockedLocation = _1.m_lockedLocation;
			Debug.Log("技能预警锁定格子：" + lockedLocation.ToString());
			ActorSkillBase actorSkillBase = _1._0024PTb(_1.m_predictedSkillId);
			if (actorSkillBase != null)
			{
				BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1.m_lockedLocation.Value);
				List<BattleGridInfo4Attack> list = actorSkillBase._0024HSC(battleGrid);
				List<Grid2D> list2 = new List<Grid2D>();
				foreach (BattleGridInfo4Attack item in list)
				{
					BattleActorChar battleActorChar = item.m_battleGrid._0024JH();
					if (battleActorChar == null || battleActorChar._0024AFC() != _1.ActorId)
					{
						list2.Add(item.m_battleGrid._0024DH());
					}
				}
				Singleton<BattlePredictManager>.Instance.AddPredictEffect(_1, list2);
			}
		}
		if (isInstant)
		{
			End();
		}
		else
		{
			Singleton<TimerManager>.Instance.Start(1f, End);
		}
	}

	private void ShowWarningUI(SkillPredictInfo _1, string _1)
	{
		Singleton<EventManager>.Instance._0024WNb(EventID.BattleEvent_BossSkillWarning, _1.m_id, _1: true, _1);
		End();
	}
}
