using Luban.Serialization;

namespace cfg.common;

public sealed class TaskConfig : BeanBase
{
	public readonly int TaskID;

	public readonly string TaskName;

	public readonly float TaskTime;

	public readonly int TaskEXP;

	public const int __ID__ = 2098572586;

	public TaskConfig(ByteBuf _buf)
	{
		TaskID = _buf.ReadInt();
		TaskName = _buf.ReadString();
		TaskTime = _buf.ReadFloat();
		TaskEXP = _buf.ReadInt();
	}

	public static TaskConfig DeserializeTaskConfig(ByteBuf _buf)
	{
		return new TaskConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 2098572586;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ TaskID:" + TaskID + ",TaskName:" + TaskName + ",TaskTime:" + TaskTime + ",TaskEXP:" + TaskEXP + ",}";
	}
}
