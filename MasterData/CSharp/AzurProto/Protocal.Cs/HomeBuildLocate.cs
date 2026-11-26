using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildLocate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__blockId;

	private uint? __pbn__anchor;

	private uint? __pbn__direction;

	[ProtoMember(1, Name = "block_id")]
	public uint blockId
	{
		get
		{
			return __pbn__blockId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockId = value;
		}
	}

	[ProtoMember(2, Name = "anchor")]
	public uint anchor
	{
		get
		{
			return __pbn__anchor.GetValueOrDefault();
		}
		set
		{
			__pbn__anchor = value;
		}
	}

	[ProtoMember(3, Name = "direction")]
	public uint direction
	{
		get
		{
			return __pbn__direction.GetValueOrDefault();
		}
		set
		{
			__pbn__direction = value;
		}
	}

	[ProtoMember(4, Name = "position")]
	public Position3f position { get; set; }

	[ProtoMember(5, Name = "rotation")]
	public Position3f rotation { get; set; }

	[ProtoMember(6, Name = "scale")]
	public Position3f scale { get; set; }

	[ProtoMember(7, Name = "center")]
	public Position3f center { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBlockId(uint blockId)
	{
		if (!ProtoPoolBase.CheckDefault(blockId))
		{
			this.blockId = blockId;
		}
	}

	public bool ShouldSerializeBlockId()
	{
		return __pbn__blockId.HasValue;
	}

	public void ResetBlockId()
	{
		__pbn__blockId = null;
	}

	public void SetAnchor(uint anchor)
	{
		if (!ProtoPoolBase.CheckDefault(anchor))
		{
			this.anchor = anchor;
		}
	}

	public bool ShouldSerializeAnchor()
	{
		return __pbn__anchor.HasValue;
	}

	public void ResetAnchor()
	{
		__pbn__anchor = null;
	}

	public void SetDirection(uint direction)
	{
		if (!ProtoPoolBase.CheckDefault(direction))
		{
			this.direction = direction;
		}
	}

	public bool ShouldSerializeDirection()
	{
		return __pbn__direction.HasValue;
	}

	public void ResetDirection()
	{
		__pbn__direction = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBlockId();
		ResetAnchor();
		ResetDirection();
		if (position != null)
		{
			ProtoFactory.Recycle(position);
			position = null;
		}
		if (rotation != null)
		{
			ProtoFactory.Recycle(rotation);
			rotation = null;
		}
		if (scale != null)
		{
			ProtoFactory.Recycle(scale);
			scale = null;
		}
		if (center != null)
		{
			ProtoFactory.Recycle(center);
			center = null;
		}
	}
}
