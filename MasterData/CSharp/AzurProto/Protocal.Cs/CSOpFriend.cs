using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSOpFriend : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__optype;

	private uint? __pbn__op;

	private uint? __pbn__id;

	[ProtoMember(1, Name = "optype")]
	public uint optype
	{
		get
		{
			return __pbn__optype.GetValueOrDefault();
		}
		set
		{
			__pbn__optype = value;
		}
	}

	[ProtoMember(2, Name = "op")]
	public uint op
	{
		get
		{
			return __pbn__op.GetValueOrDefault();
		}
		set
		{
			__pbn__op = value;
		}
	}

	[ProtoMember(3, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOptype(uint optype)
	{
		if (!ProtoPoolBase.CheckDefault(optype))
		{
			this.optype = optype;
		}
	}

	public bool ShouldSerializeOptype()
	{
		return __pbn__optype.HasValue;
	}

	public void ResetOptype()
	{
		__pbn__optype = null;
	}

	public void SetOp(uint op)
	{
		if (!ProtoPoolBase.CheckDefault(op))
		{
			this.op = op;
		}
	}

	public bool ShouldSerializeOp()
	{
		return __pbn__op.HasValue;
	}

	public void ResetOp()
	{
		__pbn__op = null;
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOptype();
		ResetOp();
		ResetId();
	}
}
