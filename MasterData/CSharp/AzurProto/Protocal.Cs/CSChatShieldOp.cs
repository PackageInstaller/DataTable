using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChatShieldOp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__tarId;

	private uint? __pbn__op;

	[ProtoMember(1, Name = "tar_id")]
	public uint tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTarId(uint tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTarId();
		ResetOp();
	}
}
