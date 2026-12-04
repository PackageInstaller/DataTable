using System.Reflection;

namespace IQIGame.Onigao.Logic;

public static class ErrorCode
{
	[ErrorCodeName("成功")]
	public const int SUCCESS = 0;

	[ErrorCodeName("未知")]
	public const int Unknown = 1;

	[ErrorCodeName("找到的玩家数据不合法")]
	public const int InvalidPlayer = 2;

	[ErrorCodeName("找到的关卡数据不合法")]
	public const int InvalidLevel = 3;

	[ErrorCodeName("找到的地区数据不合法")]
	public const int InvalidRegion = 4;

	[ErrorCodeName("找到的实体数据不合法")]
	public const int InvalidEntity = 5;

	[ErrorCodeName("重复请求")]
	public const int RepeatRequire = 6;

	[ErrorCodeName("未找到实体")]
	public const int EntityNotFound = 7;

	[ErrorCodeName("不在生效范围内")]
	public const int NotInRange = 8;

	[ErrorCodeName("目标坐标不合法")]
	public const int TargetPosInvalid = 9;

	[ErrorCodeName("当前玩家或实体的状态不能执行该操作")]
	public const int InvalidStatus = 10;

	[ErrorCodeName("玩家被占用")]
	public const int HeroOccupied = 11;

	[ErrorCodeName("任务逻辑执行错误")]
	public const int InvalidQuest = 13;

	[ErrorCodeName("未找到已激活且已激活标记点功能的标记点")]
	public const int ActivePortalNotFound = 14;

	[ErrorCodeName("非法操作")]
	public const int InvalidOperation = 15;

	public static string ToDebugName(int code)
	{
		FieldInfo[] fields = typeof(ErrorCode).GetFields(BindingFlags.Static | BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.GetValue(null) is int num && num == code)
			{
				ErrorCodeNameAttribute customAttribute = fieldInfo.GetCustomAttribute<ErrorCodeNameAttribute>();
				if (customAttribute != null)
				{
					return customAttribute.name;
				}
				return fieldInfo.Name;
			}
		}
		return null;
	}
}
