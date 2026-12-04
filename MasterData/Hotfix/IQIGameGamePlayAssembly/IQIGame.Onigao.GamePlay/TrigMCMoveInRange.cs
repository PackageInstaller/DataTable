using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class TrigMCMoveInRange : BaseNonLevelServiceTrigger
{
	private float _range;

	private ServiceTriggerMoveRangeType _rangeTriggerType;

	private bool _pendingInRange;

	protected override void OnInit()
	{
		base.OnInit();
		if (_configParams.Count != 2)
		{
			LogGame.LogError("移动触发器参数错误，参数1是范围，参数2是类型（0靠近1远离2靠近远离都触发）。实际参数：" + string.Join(',', _configParams));
			return;
		}
		_range = GameMathUtil.LogicValue2Float(_configParams.get_Item(0));
		_rangeTriggerType = (ServiceTriggerMoveRangeType)_configParams.get_Item(1);
		if (_range > 5f)
		{
			LogGame.LogError($"初始化触发器(Type {MainCityTriggerType.MoveInRange})错误：参数0（距离）不能大于{5f}，否则将不能正确触发。实体mcid：{(_host as MainCityNormalEntity)?.dynNormalEntity.entityConfig.id}。");
		}
	}

	public override bool OnTrigger(object dynamicObjParam, TrigValueTypeParam dynamicValueTypePram)
	{
		if (_range > 5f)
		{
			return false;
		}
		if (!(_host is MainCityNormalEntity mainCityNormalEntity))
		{
			LogicLog.LogError("范围移动触发器entity为空，该触发器只对实体生效。");
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		MainCityPlayerAvatarEntity playerAvatarEntity = Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl.playerAvatarEntity;
		float sqrMagnitude = (mainCityNormalEntity.unityPosOfData - playerAvatarEntity.unityPosOfData).sqrMagnitude;
		float prevEntityDisFromMe = playerAvatarEntity.GetPrevEntityDisFromMe(mainCityNormalEntity.id);
		float num = _range * _range;
		if ((prevEntityDisFromMe == -1f || prevEntityDisFromMe > num) && sqrMagnitude <= num)
		{
			flag = true;
			LogicLog.Log($"进入实体范围 实体mcid：{mainCityNormalEntity.dynNormalEntity.entityConfig.id}, range {_range}米, triggerType:{_rangeTriggerType}.");
		}
		else if (prevEntityDisFromMe != -1f && prevEntityDisFromMe <= num && sqrMagnitude > num)
		{
			flag2 = true;
			LogicLog.Log($"离开实体范围 实体mcid：{mainCityNormalEntity.dynNormalEntity.entityConfig.id}, range {_range}米, triggerType:{_rangeTriggerType}.");
		}
		if (((flag | flag2) && _rangeTriggerType == ServiceTriggerMoveRangeType.AnyWay) || (flag && _rangeTriggerType == ServiceTriggerMoveRangeType.Approach) || (flag2 && _rangeTriggerType == ServiceTriggerMoveRangeType.FarAway))
		{
			_pendingInRange = flag;
			return true;
		}
		return false;
	}

	internal override bool IsPendingTriggerValid()
	{
		MainCityPlayerAvatarEntity playerAvatarEntity = Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl.playerAvatarEntity;
		return (_host.unityPosOfData - playerAvatarEntity.unityPosOfData).sqrMagnitude <= _range * _range == _pendingInRange;
	}

	protected override void OnPoolReset()
	{
		_range = 0f;
		_rangeTriggerType = ServiceTriggerMoveRangeType.Approach;
		_pendingInRange = false;
	}
}
