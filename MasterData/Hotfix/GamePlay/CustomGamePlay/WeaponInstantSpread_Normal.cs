using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponInstantSpread_Normal : WeaponInstantSpreadBase
{
	public override void CalculateFireSpread(World world, Entity ownerEntity, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		base.CalculateFireSpread(world, ownerEntity, wpEntity, fireLogic, fireLogicData);
		int inaccuracySegmentsIndex = GetInaccuracySegmentsIndex(fireLogic, fireLogicData);
		if (CheckInaccuracySegmentsValid(fireLogicData, inaccuracySegmentsIndex))
		{
			fireLogic.m_FireSpreadValue += fireLogicData.InaccuracyFire[inaccuracySegmentsIndex];
			fireLogic.m_FireSpreadValue = math.clamp(fireLogic.m_FireSpreadValue, fireLogicData.InaccuracyFireMin[inaccuracySegmentsIndex], fireLogicData.InaccuracyFireMax[inaccuracySegmentsIndex]);
		}
	}
}
