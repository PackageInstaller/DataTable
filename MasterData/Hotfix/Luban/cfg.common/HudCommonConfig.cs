using Luban.Serialization;

namespace cfg.common;

public sealed class HudCommonConfig : BeanBase
{
	public readonly int ID;

	public readonly string PrefabPath;

	public readonly string IconConfig;

	public readonly int SplitConfig;

	public readonly int ShieldSplitConfig;

	public const int __ID__ = -1166543487;

	public HudCommonConfig(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		PrefabPath = _buf.ReadString();
		IconConfig = _buf.ReadString();
		SplitConfig = _buf.ReadInt();
		ShieldSplitConfig = _buf.ReadInt();
	}

	public static HudCommonConfig DeserializeHudCommonConfig(ByteBuf _buf)
	{
		return new HudCommonConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1166543487;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",PrefabPath:" + PrefabPath + ",IconConfig:" + IconConfig + ",SplitConfig:" + SplitConfig + ",ShieldSplitConfig:" + ShieldSplitConfig + ",}";
	}
}
