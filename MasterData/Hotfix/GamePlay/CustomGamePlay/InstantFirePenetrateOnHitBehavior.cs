#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

[InstantFireBehaviorType(EInstantFireBehaviorType.EInstantBulletOnHit, 3)]
public class InstantFirePenetrateOnHitBehavior : InstantFireOnHitBehaviorBase
{
	public int LeftPenetrateNum = -1;

	protected override void OnReset()
	{
	}

	public override void AnalysisParam(InstantFireBullet instantFireBullet, List<int> paramA, List<int> paramB, ref FInstantFireBulletModel fInstantFireBulletModel)
	{
		if (paramB.Count >= 2)
		{
			LeftPenetrateNum = paramB[1];
			instantFireBullet.PenetratedTimes = LeftPenetrateNum;
		}
		LeftPenetrateNum = (int)GamePlayStaticUtils.ApplyPropertyModifier(World, EPropertyEnum.WeaponExtraPenetrationTimes, LeftPenetrateNum, instantFireBullet.OwnerEntityId);
		if (paramB.Count >= 4)
		{
			instantFireBullet.PenetrateLevel = paramB[3];
		}
		else
		{
			instantFireBullet.PenetrateLevel = 0;
		}
		if (LeftPenetrateNum < -1)
		{
			Log.Error($"[InstantFireBullet] LeftPenetrateNum = {LeftPenetrateNum} < -1，正常来说不应该出现这种情况 请策划检查配置");
		}
	}

	public override FInstantFireOnHitResult DoHit()
	{
		if (Bullet.CanPenetrate)
		{
			if (LeftPenetrateNum > 0)
			{
				int num = math.min(LeftPenetrateNum, Bullet.HitResults.Count);
				if (Bullet.HitResults.Count > LeftPenetrateNum)
				{
					for (int num2 = Bullet.HitResults.Count - 1; num2 >= LeftPenetrateNum; num2--)
					{
						Bullet.HitResults.RemoveAt(num2);
					}
				}
				LeftPenetrateNum -= num;
				if (num > 0)
				{
					Bullet.PenetratedTimes += num;
				}
			}
			if (LeftPenetrateNum == 0)
			{
				return new FInstantFireOnHitResult
				{
					bIsNeedDestroyThisHit = true,
					bIsInterruptOnHit = true
				};
			}
			return new FInstantFireOnHitResult
			{
				bIsNeedDestroyThisHit = false,
				bIsInterruptOnHit = false
			};
		}
		return new FInstantFireOnHitResult
		{
			bIsNeedDestroyThisHit = true,
			bIsInterruptOnHit = true
		};
	}
}
