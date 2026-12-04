using Luban.Serialization;

namespace cfg.common;

public sealed class TaskTarget : BeanBase
{
	public readonly int TaskID;

	public readonly string TaskPromptText;

	public readonly string TaskTargetNote;

	public readonly bool TaskUpdate;

	public const int __ID__ = -1722508423;

	public TaskTarget(ByteBuf _buf)
	{
		TaskID = _buf.ReadInt();
		TaskPromptText = _buf.ReadString();
		TaskTargetNote = _buf.ReadString();
		TaskUpdate = _buf.ReadBool();
	}

	public static TaskTarget DeserializeTaskTarget(ByteBuf _buf)
	{
		return new TaskTarget(_buf);
	}

	public override int GetTypeId()
	{
		return -1722508423;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ TaskID:" + TaskID + ",TaskPromptText:" + TaskPromptText + ",TaskTargetNote:" + TaskTargetNote + ",TaskUpdate:" + TaskUpdate + ",}";
	}
}
