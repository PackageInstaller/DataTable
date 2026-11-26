using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChangeHomeHubPos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__sourcePos;

	private uint? __pbn__targetPos;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "source_pos")]
	public uint sourcePos
	{
		get
		{
			return __pbn__sourcePos.GetValueOrDefault();
		}
		set
		{
			__pbn__sourcePos = value;
		}
	}

	[ProtoMember(3, Name = "target_pos")]
	public uint targetPos
	{
		get
		{
			return __pbn__targetPos.GetValueOrDefault();
		}
		set
		{
			__pbn__targetPos = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetSourcePos(uint sourcePos)
	{
		if (!ProtoPoolBase.CheckDefault(sourcePos))
		{
			this.sourcePos = sourcePos;
		}
	}

	public bool ShouldSerializeSourcePos()
	{
		return __pbn__sourcePos.HasValue;
	}

	public void ResetSourcePos()
	{
		__pbn__sourcePos = null;
	}

	public void SetTargetPos(uint targetPos)
	{
		if (!ProtoPoolBase.CheckDefault(targetPos))
		{
			this.targetPos = targetPos;
		}
	}

	public bool ShouldSerializeTargetPos()
	{
		return __pbn__targetPos.HasValue;
	}

	public void ResetTargetPos()
	{
		__pbn__targetPos = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetSourcePos();
		ResetTargetPos();
	}
}
