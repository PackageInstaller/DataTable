using System;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMState_Level_Logic_Monster_Alert : CFSMState<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	private LevelHeroEntity _detectedEnemyEntity;

	public override void OnInit()
	{
	}

	public override void OnEnter(int prevStateId)
	{
		_detectedEnemyEntity = _detectedEnemyEntity ?? LgLevelEntityUtil.GetHeroInSight(entity, excludeOccupied: false);
		if (_detectedEnemyEntity == null)
		{
			LogicLog.LogError("刷新警戒值时却没有找到任何英雄？");
			return;
		}
		data.dirBeforeChase = entity.dir;
		SetAlertValueAndNotify(1f, forceNotify: true);
	}

	public override void OnUpdate(float deltaTime)
	{
		if (_detectedEnemyEntity == null)
		{
			return;
		}
		float alertValue = data.alertValue;
		if (_detectedEnemyEntity.isUndetectable)
		{
			if (alertValue > 0f)
			{
				alertValue = 0f;
				SetAlertValueAndNotify(alertValue);
			}
			return;
		}
		int viewRange = entity.entityConfig.viewRange;
		float num = CalcConfirmedHeroSqrDistance(_detectedEnemyEntity);
		if (num >= (float)(viewRange * viewRange))
		{
			alertValue -= 10f;
			alertValue = ((alertValue < 0f) ? 0f : alertValue);
		}
		else
		{
			int num2 = 200;
			float num3 = (float)Math.Sqrt(num);
			float minResult = 30f * 0.1f;
			float maxResult = (float)num2 * 0.1f;
			int maxDisToCenter = entity.entityConfig.obstacle.maxDisToCenter;
			float num4 = ShareLevelMathUtil.PlummetCurve(Math.Max(num3 - (float)maxDisToCenter, 0f), Math.Max(viewRange - maxDisToCenter, 50), minResult, maxResult);
			alertValue += num4;
			alertValue = ((alertValue > 100f) ? 100f : alertValue);
		}
		if (alertValue > 0f)
		{
			Vector3Logic dirUnnormalized = _detectedEnemyEntity.position - entity.position;
			dirUnnormalized.y = 0f;
			entity.dirUnnormalized = dirUnnormalized;
		}
		SetAlertValueAndNotify(alertValue);
	}

	private float CalcConfirmedHeroSqrDistance(LevelHeroEntity target)
	{
		float result = 2.1474836E+09f;
		if (target == null)
		{
			return result;
		}
		if (target.navigator.isPhysical)
		{
			return result;
		}
		return (target.position - entity.position).sqrMagnitude;
	}

	private void SetAlertValueAndNotify(float value, bool forceNotify = false)
	{
		data.alertValue = value;
		if ((data.alertValue == 0f || data.alertValue == 100f) | forceNotify)
		{
			entity.ChangeAlertEnemy(_detectedEnemyEntity, data.alertValue);
		}
	}

	public override void OnExit()
	{
		if (data.alertValue > 0f && data.alertValue < 100f)
		{
			SetAlertValueAndNotify(0f);
		}
		if (data.alertValue >= 100f)
		{
			data.lockingEntity = _detectedEnemyEntity;
		}
	}

	public override void OnReset()
	{
		_detectedEnemyEntity = null;
		base.OnReset();
	}
}
