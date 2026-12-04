using Luban.Serialization;

namespace cfg.common;

public sealed class ThinkingAnalyticsData : BeanBase
{
	public readonly string EventProperties;

	public readonly ThinkingAnalyticsDataType DataType;

	public const int __ID__ = 73602205;

	public ThinkingAnalyticsData(ByteBuf _buf)
	{
		EventProperties = _buf.ReadString();
		DataType = (ThinkingAnalyticsDataType)_buf.ReadInt();
	}

	public static ThinkingAnalyticsData DeserializeThinkingAnalyticsData(ByteBuf _buf)
	{
		return new ThinkingAnalyticsData(_buf);
	}

	public override int GetTypeId()
	{
		return 73602205;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ eventProperties:" + EventProperties + ",dataType:" + DataType.ToString() + ",}";
	}
}
