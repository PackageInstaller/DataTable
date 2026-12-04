using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public static class CrossHairUtil
{
	public static void SetCrossHairValueChange(World world, Entity wpEntity, Entity ownerEntity, BaseFireLogicComponent fireLogic, CrossHairFireLogicConfigData crosshairData)
	{
		float spreadMultiCoeff = WeaponFireUtil.GetSpreadMultiCoeff(world, wpEntity, ownerEntity, fireLogic);
		fireLogic.m_TotalSpread_Final = fireLogic.m_TotalSpread * spreadMultiCoeff;
		fireLogic.m_CrosshairSpread = crosshairData.CrosshairBaseSpreadCoeff * fireLogic.m_TotalSpread_Final;
		fireLogic.m_CrosshairBaseSpreadCoeff = crosshairData.CrosshairBaseSpreadCoeff;
		fireLogic.m_CrosshairBaseInterval = crosshairData.CrosshairBaseInterval;
		fireLogic.m_CrossHairCenterPointFollowHitLocation = crosshairData.CrossHairCenterPointFollowHitLocation;
	}

	public static void SetCrossHairBulletHitLocation(BaseFireLogicComponent fireLogic, float3 pos)
	{
		fireLogic.m_BulletHitLocation = pos;
	}
}
