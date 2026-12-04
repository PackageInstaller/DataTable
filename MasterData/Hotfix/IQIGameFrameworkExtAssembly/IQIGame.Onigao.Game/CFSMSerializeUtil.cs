using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Game;

public static class CFSMSerializeUtil
{
	public static object ReadValueByType(ByteBuf buf, CFSMParamType type)
	{
		switch (type)
		{
		case CFSMParamType.Bool:
			return buf.ReadBool();
		case CFSMParamType.Int:
			return buf.ReadInt();
		case CFSMParamType.Float:
			return buf.ReadFloat();
		case CFSMParamType.String:
			return buf.ReadString();
		default:
			LogGame.LogError("反序列化错误，非法的类型：" + type);
			return null;
		}
	}

	public static void WriteValueByType(ByteBuf buf, CFSMParamType type, object value)
	{
		switch (type)
		{
		case CFSMParamType.Bool:
			buf.WriteBool((bool)value);
			break;
		case CFSMParamType.Int:
			buf.WriteInt((int)value);
			break;
		case CFSMParamType.Float:
			buf.WriteFloat((float)value);
			break;
		case CFSMParamType.String:
			buf.WriteString((string)value);
			break;
		default:
			LogGame.LogError("序列化错误，非法的类型：" + type);
			break;
		}
	}
}
