using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class BaseEntityDynamicParamSubMap
{
	public static int GetEnumValue(object field)
	{
		if (field == null)
		{
			return 0;
		}
		BaseEntityDynamicParamSub result = BaseEntityDynamicParamSub.None;
		switch (field.GetType().Name)
		{
		case "EntityParamArea":
			result = BaseEntityDynamicParamSub.EntityParamArea;
			break;
		case "EntityParamAudio":
			result = BaseEntityDynamicParamSub.EntityParamAudio;
			break;
		case "EntityParamBindEffect":
			result = BaseEntityDynamicParamSub.EntityParamBindEffect;
			break;
		case "EntityParamCheckPoint":
			result = BaseEntityDynamicParamSub.EntityParamCheckPoint;
			break;
		case "EntityParamCustomGroundInfo":
			result = BaseEntityDynamicParamSub.EntityParamCustomGroundInfo;
			break;
		case "EntityParamElevator":
			result = BaseEntityDynamicParamSub.EntityParamElevator;
			break;
		case "EntityParamHouse":
			result = BaseEntityDynamicParamSub.EntityParamHouse;
			break;
		case "EntityParamLedgeData":
			result = BaseEntityDynamicParamSub.EntityParamLedgeData;
			break;
		case "EntityParamMapRoom":
			result = BaseEntityDynamicParamSub.EntityParamMapRoom;
			break;
		case "EntityParamMonsterTeamGroup":
			result = BaseEntityDynamicParamSub.EntityParamMonsterTeamGroup;
			break;
		case "EntityParamPatrolPath":
			result = BaseEntityDynamicParamSub.EntityParamPatrolPath;
			break;
		case "EntityParamPushEntity":
			result = BaseEntityDynamicParamSub.EntityParamPushEntity;
			break;
		case "EntityParamQuest":
			result = BaseEntityDynamicParamSub.EntityParamQuest;
			break;
		case "EntityParamShowCondition":
			result = BaseEntityDynamicParamSub.EntityParamShowCondition;
			break;
		case "EntityParamStoryDialog":
			result = BaseEntityDynamicParamSub.EntityParamStoryDialog;
			break;
		case "EntityParamSwitchState":
			result = BaseEntityDynamicParamSub.EntityParamSwitchState;
			break;
		case "EntityParamTriggerRect":
			result = BaseEntityDynamicParamSub.EntityParamTriggerRect;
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
			return new EntityParamArea();
		case 13:
			return new EntityParamAudio();
		case 11:
			return new EntityParamBindEffect();
		case 2:
			return new EntityParamCheckPoint();
		case 16:
			return new EntityParamCustomGroundInfo();
		case 3:
			return new EntityParamElevator();
		case 5:
			return new EntityParamHouse();
		case 6:
			return new EntityParamLedgeData();
		case 18:
			return new EntityParamMapRoom();
		case 17:
			return new EntityParamMonsterTeamGroup();
		case 7:
			return new EntityParamPatrolPath();
		case 15:
			return new EntityParamPushEntity();
		case 10:
			return new EntityParamQuest();
		case 14:
			return new EntityParamShowCondition();
		case 12:
			return new EntityParamStoryDialog();
		case 8:
			return new EntityParamSwitchState();
		case 9:
			return new EntityParamTriggerRect();
		default:
			LogGame.LogError($"不支持的Type Enum：{subClassValue}");
			return null;
		}
	}
}
