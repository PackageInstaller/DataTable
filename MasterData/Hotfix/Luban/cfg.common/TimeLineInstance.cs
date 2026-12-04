using Luban.Serialization;

namespace cfg.common;

public sealed class TimeLineInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly bool ServerOnce;

	public readonly int ServerWaitTime;

	public readonly bool ClientOnly;

	public readonly int Priority;

	public readonly bool Skipable;

	public readonly string ResPath;

	public const int __ID__ = 1045299673;

	public TimeLineInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		ServerOnce = _buf.ReadBool();
		ServerWaitTime = _buf.ReadInt();
		ClientOnly = _buf.ReadBool();
		Priority = _buf.ReadInt();
		Skipable = _buf.ReadBool();
		ResPath = _buf.ReadString();
	}

	public static TimeLineInstance DeserializeTimeLineInstance(ByteBuf _buf)
	{
		return new TimeLineInstance(_buf);
	}

	public override int GetTypeId()
	{
		return 1045299673;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",serverOnce:" + ServerOnce + ",serverWaitTime:" + ServerWaitTime + ",clientOnly:" + ClientOnly + ",priority:" + Priority + ",skipable:" + Skipable + ",resPath:" + ResPath + ",}";
	}
}
