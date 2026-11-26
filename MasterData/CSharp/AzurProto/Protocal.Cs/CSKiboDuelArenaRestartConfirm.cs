using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSKiboDuelArenaRestartConfirm : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum ConfirmOp
	{
		[ProtoEnum(Name = "INVITE")]
		Invite,
		[ProtoEnum(Name = "ACCEPT")]
		Accept,
		[ProtoEnum(Name = "REJECT")]
		Reject
	}

	private IExtension __pbn__extensionData;

	private ConfirmOp? __pbn__op;

	private uint? __pbn__retCode;

	[ProtoMember(1, Name = "op")]
	[DefaultValue(ConfirmOp.Invite)]
	public ConfirmOp op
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

	[ProtoMember(2, Name = "ret_code")]
	public uint retCode
	{
		get
		{
			return __pbn__retCode.GetValueOrDefault();
		}
		set
		{
			__pbn__retCode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOp(ConfirmOp op)
	{
		if (!ProtoPoolBase.CheckDefault(in op))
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

	public void SetRetCode(uint retCode)
	{
		if (!ProtoPoolBase.CheckDefault(retCode))
		{
			this.retCode = retCode;
		}
	}

	public bool ShouldSerializeRetCode()
	{
		return __pbn__retCode.HasValue;
	}

	public void ResetRetCode()
	{
		__pbn__retCode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOp();
		ResetRetCode();
	}
}
