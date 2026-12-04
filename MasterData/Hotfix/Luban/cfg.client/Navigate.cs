using Luban.Serialization;

namespace cfg.client;

public sealed class Navigate : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly int? Name;

	public readonly int IParam1;

	public readonly int IParam2;

	public readonly float FParm1;

	public readonly float FParam2;

	public readonly string SParam1;

	public readonly string SParam2;

	public readonly int? UnlockTips;

	public const int __ID__ = -1220346796;

	public Navigate(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		IParam1 = _buf.ReadInt();
		IParam2 = _buf.ReadInt();
		FParm1 = _buf.ReadFloat();
		FParam2 = _buf.ReadFloat();
		SParam1 = _buf.ReadString();
		SParam2 = _buf.ReadString();
		if (_buf.ReadBool())
		{
			UnlockTips = _buf.ReadInt();
		}
		else
		{
			UnlockTips = null;
		}
	}

	public static Navigate DeserializeNavigate(ByteBuf _buf)
	{
		return new Navigate(_buf);
	}

	public override int GetTypeId()
	{
		return -1220346796;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",name:" + Name + ",iParam1:" + IParam1 + ",iParam2:" + IParam2 + ",fParm1:" + FParm1 + ",fParam2:" + FParam2 + ",sParam1:" + SParam1 + ",sParam2:" + SParam2 + ",unlockTips:" + UnlockTips + ",}";
	}
}
