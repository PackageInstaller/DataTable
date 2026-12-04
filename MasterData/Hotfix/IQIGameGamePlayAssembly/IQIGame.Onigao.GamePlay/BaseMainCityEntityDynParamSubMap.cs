using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class BaseMainCityEntityDynParamSubMap
{
	public static int GetEnumValue(object field)
	{
		if (field == null)
		{
			return 0;
		}
		BaseMainCityEntityDynParamSub result = BaseMainCityEntityDynParamSub.None;
		switch (field.GetType().Name)
		{
		case "MainCityDynParamCheckPoint":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamCheckPoint;
			break;
		case "MainCityDynParamCustomGroundInfo":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamCustomGroundInfo;
			break;
		case "MainCityDynParamDialog":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamDialog;
			break;
		case "MainCityDynParamMapRoom":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamMapRoom;
			break;
		case "MainCityDynParamPatrolPath":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamPatrolPath;
			break;
		case "MainCityDynParamPhasingLayer":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamPhasingLayer;
			break;
		case "MainCityDynParamQuest":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamQuest;
			break;
		case "MainCityDynParamService":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamService;
			break;
		case "MainCityDynParamShowCondition":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamShowCondition;
			break;
		case "MainCityDynParamTriggerArea":
			result = BaseMainCityEntityDynParamSub.MainCityDynParamTriggerArea;
			break;
		default:
			LogGame.LogError("不支持的类型：" + field.GetType().Name);
			break;
		}
		return (int)result;
	}

	public static ISerializeByteBuf CreateObj(int subClassValue)
	{
		switch (subClassValue)
		{
		case 0:
			return null;
		case 1:
			return new MainCityDynParamCheckPoint();
		case 7:
			return new MainCityDynParamCustomGroundInfo();
		case 4:
			return new MainCityDynParamDialog();
		case 8:
			return new MainCityDynParamMapRoom();
		case 2:
			return new MainCityDynParamPatrolPath();
		case 9:
			return new MainCityDynParamPhasingLayer();
		case 3:
			return new MainCityDynParamQuest();
		case 5:
			return new MainCityDynParamService();
		case 6:
			return new MainCityDynParamShowCondition();
		case 10:
			return new MainCityDynParamTriggerArea();
		default:
			LogGame.LogError($"不支持的Type Enum：{subClassValue}");
			return null;
		}
	}
}
