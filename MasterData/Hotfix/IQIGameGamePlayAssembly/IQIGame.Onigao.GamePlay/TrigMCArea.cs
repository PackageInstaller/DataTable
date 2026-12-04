using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class TrigMCArea : BaseNonLevelServiceTrigger
{
	private MainCityAreaTriggerType _direction;

	protected override void OnInit()
	{
		if (_configParams == null || _configParams.Count != 1 || _configParams.get_Item(0) < 0 || _configParams.get_Item(0) > 2)
		{
			throw new ArgumentException("主城区域触发器需要一个参数：0 离开，1 进入，2 进入离开都触发。");
		}
		_direction = (MainCityAreaTriggerType)_configParams.get_Item(0);
	}

	public override bool OnTrigger(object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		MainCityNormalEntity mainCityNormalEntity = (MainCityNormalEntity)_host;
		bool flag = ContainsPlayer(mainCityNormalEntity);
		bool wasPlayerInTriggerArea = mainCityNormalEntity.wasPlayerInTriggerArea;
		mainCityNormalEntity.wasPlayerInTriggerArea = flag;
		if (flag != wasPlayerInTriggerArea)
		{
			if (_direction != MainCityAreaTriggerType.AnyWay)
			{
				return flag == (_direction == MainCityAreaTriggerType.Enter);
			}
			return true;
		}
		return false;
	}

	internal static bool ContainsPlayer(MainCityNormalEntity entity)
	{
		MainCityDynParamTriggerArea mainCityDynParamTriggerArea = (MainCityDynParamTriggerArea)entity.dynNormalEntity.entityConfig.paramMap.get_Item(MainCityEntityDynParamType.TriggerArea);
		Vector3 unityPosOfData = entity.regionCtrl.entityCtrl.playerAvatarEntity.unityPosOfData;
		Vector3 unityPosOfData2 = entity.unityPosOfData;
		if (mainCityDynParamTriggerArea.halfHeight > 0 && Mathf.Abs(unityPosOfData.y - unityPosOfData2.y) * 100f > (float)mainCityDynParamTriggerArea.halfHeight)
		{
			return false;
		}
		Vector3 vector = GameMathUtil.GetRectOffset(mainCityDynParamTriggerArea.rect);
		float yRotation = 0f;
		if (mainCityDynParamTriggerArea.isRotatable)
		{
			vector = entity.unityRotationOfData * vector;
			yRotation = entity.unityRotationOfData.eulerAngles.y;
		}
		OBBRect other = new OBBRect(unityPosOfData2 + vector, LevelMathUtil.Rect2OBBSize(mainCityDynParamTriggerArea.rect), yRotation);
		return new OBBRect(unityPosOfData, ViewEntityConst.CharacterObbSize, 0f).IsIntersecting(other);
	}

	protected override void OnPoolReset()
	{
		_direction = MainCityAreaTriggerType.Leave;
	}
}
