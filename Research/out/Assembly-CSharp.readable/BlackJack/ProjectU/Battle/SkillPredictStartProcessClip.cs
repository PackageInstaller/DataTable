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
			num = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(actorInfo.RawLocation, p2: false);
		}
		Singleton<TimerManager>.Instance.Start(num + 0.2f, () =>
		{
			MoveToTarget(predictInfo, actorInfo);
		});
	}

	private void MoveToTarget(SkillPredictInfo p1, BattleActorInfo p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1.m_predictedSkillId);
		if (configDataSkillInfo == null)
		{
			return;
		}
		if (!isInstant)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SkillPredictStartTip), p2.Name, configDataSkillInfo.PredictTurnCount + 1, ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey)));
		}
		if (configDataSkillInfo.PredictTargetLockType == 0 && p1.m_lockedActorId.HasValue)
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1.m_lockedActorId.Value);
			if (isInstant)
			{
				LockActor(p1);
				return;
			}
			float num = 0f;
			if (p2.IsVisible)
			{
				num = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(actor.RawLocation, p2: false);
			}
			Singleton<TimerManager>.Instance.Start(num + 0.2f, () =>
			{
				LockActor(p1);
			});
		}
		else if (configDataSkillInfo.PredictTargetLockType == 1 && p1.m_lockedLocation.HasValue)
		{
			if (isInstant)
			{
				LockGrid(p1, p2);
				return;
			}
			float num2 = 0f;
			if (p2.IsVisible)
			{
				num2 = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p1.m_lockedLocation.Value, p2: false);
			}
			Singleton<TimerManager>.Instance.Start(num2 + 0.2f, () =>
			{
				LockGrid(p1, p2);
			});
		}
		else
		{
			if (configDataSkillInfo.PredictTargetLockType != 2)
			{
				return;
			}
			string tip = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SkillPredictStartTip), p2.Name, configDataSkillInfo.PredictTurnCount + 1, ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey));
			if (isInstant)
			{
				ShowWarningUI(p1, tip);
				return;
			}
			float num3 = 0f;
			if (p2.IsVisible)
			{
				num3 = MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(p2.Location, p2: false);
			}
			Singleton<TimerManager>.Instance.Start(num3 + 0.2f, () =>
			{
				ShowWarningUI(p1, tip);
			});
		}
	}

	private void LockActor(SkillPredictInfo p1)
	{
		if (p1.m_lockedActorId.HasValue)
		{
			int value = p1.m_lockedActorId.Value;
			int num = 0;
			if (p1.m_lockedActorId2.HasValue)
			{
				num = p1.m_lockedActorId2.Value;
			}
			Debug.Log($"技能预警锁定角色：{value}, {num}");
			Singleton<BattlePredictManager>.Instance.AddPredictEffect(p1, value, num);
		}
		End();
	}

	private void LockGrid(SkillPredictInfo p1, BattleActorInfo p2)
	{
		if (p1.m_lockedLocation.HasValue)
		{
			Grid2D? lockedLocation = p1.m_lockedLocation;
			Debug.Log("技能预警锁定格子：" + lockedLocation.ToString());
			ActorSkillBase actorSkillBase = p2._0024xub(p1.m_predictedSkillId);
			if (actorSkillBase != null)
			{
				BattleGrid p3 = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p1.m_lockedLocation.Value);
				List<BattleGridInfo4Attack> list = actorSkillBase._0024gTC(p3);
				List<Grid2D> list2 = new List<Grid2D>();
				foreach (BattleGridInfo4Attack item in list)
				{
					BattleActorChar battleActorChar = item.m_battleGrid._0024JH();
					if (battleActorChar == null || battleActorChar._0024wgC() != p2.ActorId)
					{
						list2.Add(item.m_battleGrid._0024DH());
					}
				}
				Singleton<BattlePredictManager>.Instance.AddPredictEffect(p1, list2);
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

	private void ShowWarningUI(SkillPredictInfo p1, string p2)
	{
		Singleton<EventManager>.Instance._0024COb(EventID.BattleEvent_BossSkillWarning, p1.m_id, p3: true, p2);
		End();
	}
}
