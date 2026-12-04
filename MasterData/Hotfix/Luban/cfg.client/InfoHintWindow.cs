using Luban.Serialization;

namespace cfg.client;

public sealed class InfoHintWindow : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly int Next;

	public readonly int? Tittle;

	public readonly int? SubTittle;

	public readonly int? Content;

	public readonly int Icon;

	public const int __ID__ = -1021598392;

	public InfoHintWindow(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		Next = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Tittle = _buf.ReadInt();
		}
		else
		{
			Tittle = null;
		}
		if (_buf.ReadBool())
		{
			SubTittle = _buf.ReadInt();
		}
		else
		{
			SubTittle = null;
		}
		if (_buf.ReadBool())
		{
			Content = _buf.ReadInt();
		}
		else
		{
			Content = null;
		}
		Icon = _buf.ReadInt();
	}

	public static InfoHintWindow DeserializeInfoHintWindow(ByteBuf _buf)
	{
		return new InfoHintWindow(_buf);
	}

	public override int GetTypeId()
	{
		return -1021598392;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",next:" + Next + ",tittle:" + Tittle + ",subTittle:" + SubTittle + ",content:" + Content + ",icon:" + Icon + ",}";
	}
}
