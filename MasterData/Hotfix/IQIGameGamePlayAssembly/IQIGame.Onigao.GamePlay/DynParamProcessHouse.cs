using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class DynParamProcessHouse : DynParamProcessBase
{
	public override EntityDynamicParamType paramType => EntityDynamicParamType.House;

	public override bool isContainTriggerRect => true;

	public override bool ignoreTriggerHeight => false;

	public DynParamProcessHouse(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnListParamEffectiveChanged(EntityDynamicParamType paramType, IReadOnlyList<BaseEntityDynamicParam> paramValueList, IReadOnlyList<LevelPlayBaseEntity> entityList)
	{
		bool flag = paramValueList.Count > 0;
		HouseWallTransparentMode wallTransparentMode = HouseWallTransparentMode.RasterCoverage;
		if (flag)
		{
			wallTransparentMode = (paramValueList.get_Item(0) as EntityParamHouse).wallTransparentMode;
		}
		regionCtrl.cameraCtrl.SetCheckCameraOcclusion(flag, wallTransparentMode);
	}
}
