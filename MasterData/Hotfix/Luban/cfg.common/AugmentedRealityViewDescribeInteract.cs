using Luban.Serialization;

namespace cfg.common;

public sealed class AugmentedRealityViewDescribeInteract : BeanBase
{
	public readonly long InteractId;

	public readonly int? Title;

	public readonly int? Describe;

	public const int __ID__ = 831898249;

	public AugmentedRealityViewDescribeInteract(ByteBuf _buf)
	{
		InteractId = _buf.ReadLong();
		if (_buf.ReadBool())
		{
			Title = _buf.ReadInt();
		}
		else
		{
			Title = null;
		}
		if (_buf.ReadBool())
		{
			Describe = _buf.ReadInt();
		}
		else
		{
			Describe = null;
		}
	}

	public static AugmentedRealityViewDescribeInteract DeserializeAugmentedRealityViewDescribeInteract(ByteBuf _buf)
	{
		return new AugmentedRealityViewDescribeInteract(_buf);
	}

	public override int GetTypeId()
	{
		return 831898249;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ interactId:" + InteractId + ",title:" + Title + ",describe:" + Describe + ",}";
	}
}
