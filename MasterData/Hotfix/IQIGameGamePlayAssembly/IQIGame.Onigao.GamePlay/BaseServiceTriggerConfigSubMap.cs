using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class BaseServiceTriggerConfigSubMap
{
	public static int GetEnumValue(object field)
	{
		if (field == null)
		{
			return 0;
		}
		BaseServiceTriggerConfigSub result = BaseServiceTriggerConfigSub.None;
		switch (field.GetType().Name)
		{
		case "TrigParamCustom":
			result = BaseServiceTriggerConfigSub.TrigParamCustom;
			break;
		case "TrigParamElevatorArrive":
			result = BaseServiceTriggerConfigSub.TrigParamElevatorArrive;
			break;
		case "TrigParamEndBattle":
			result = BaseServiceTriggerConfigSub.TrigParamEndBattle;
			break;
		case "TrigParamEnterOrLeaveArea":
			result = BaseServiceTriggerConfigSub.TrigParamEnterOrLeaveArea;
			break;
		case "TrigParamEntityState":
			result = BaseServiceTriggerConfigSub.TrigParamEntityState;
			break;
		case "TrigParamMoveInRange":
			result = BaseServiceTriggerConfigSub.TrigParamMoveInRange;
			break;
		case "TrigParamSwitchPhysicalArea":
			result = BaseServiceTriggerConfigSub.TrigParamSwitchPhysicalArea;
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
		case 7:
			return new TrigParamCustom();
		case 6:
			return new TrigParamElevatorArrive();
		case 5:
			return new TrigParamEndBattle();
		case 1:
			return new TrigParamEnterOrLeaveArea();
		case 2:
			return new TrigParamEntityState();
		case 3:
			return new TrigParamMoveInRange();
		case 4:
			return new TrigParamSwitchPhysicalArea();
		default:
			LogGame.LogError($"不支持的Type Enum：{subClassValue}");
			return null;
		}
	}
}
