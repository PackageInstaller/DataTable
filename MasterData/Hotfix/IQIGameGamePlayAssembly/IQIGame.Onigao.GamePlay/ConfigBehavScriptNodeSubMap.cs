using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class ConfigBehavScriptNodeSubMap
{
	public static int GetEnumValue(object field)
	{
		if (field == null)
		{
			return 0;
		}
		ConfigBehavScriptNodeSub result = ConfigBehavScriptNodeSub.None;
		switch (field.GetType().Name)
		{
		case "ConfigBSNodeAnimation":
			result = ConfigBehavScriptNodeSub.ConfigBSNodeAnimation;
			break;
		case "ConfigBSNodeNavigation":
			result = ConfigBehavScriptNodeSub.ConfigBSNodeNavigation;
			break;
		case "ConfigBSNodeTeleport":
			result = ConfigBehavScriptNodeSub.ConfigBSNodeTeleport;
			break;
		case "ConfigBSNodeTemporaryHide":
			result = ConfigBehavScriptNodeSub.ConfigBSNodeTemporaryHide;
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
			return new ConfigBSNodeAnimation();
		case 2:
			return new ConfigBSNodeNavigation();
		case 4:
			return new ConfigBSNodeTeleport();
		case 3:
			return new ConfigBSNodeTemporaryHide();
		default:
			LogGame.LogError($"不支持的Type Enum：{subClassValue}");
			return null;
		}
	}
}
