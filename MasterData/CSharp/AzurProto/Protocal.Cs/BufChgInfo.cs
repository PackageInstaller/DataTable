using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BufChgInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private BuffOperator? __pbn__op;

	private ulong? __pbn__tarId;

	private uint? __pbn__clientTmpID;

	private ulong? __pbn__uniqueId;

	private ulong? __pbn__parentUniqueId;

	[ProtoMember(1, Name = "op")]
	[DefaultValue(BuffOperator.BuffOpeAdd)]
	public BuffOperator op
	{
		get
		{
			return __pbn__op ?? BuffOperator.BuffOpeAdd;
		}
		set
		{
			__pbn__op = value;
		}
	}

	[ProtoMember(2, Name = "tar_id")]
	public ulong tarId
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

	[ProtoMember(3, Name = "buff")]
	public BuffInfo buff { get; set; }

	[ProtoMember(4)]
	public uint clientTmpID
	{
		get
		{
			return __pbn__clientTmpID.GetValueOrDefault();
		}
		set
		{
			__pbn__clientTmpID = value;
		}
	}

	[ProtoMember(5)]
	public ulong uniqueId
	{
		get
		{
			return __pbn__uniqueId.GetValueOrDefault();
		}
		set
		{
			__pbn__uniqueId = value;
		}
	}

	[ProtoMember(6)]
	public ulong parentUniqueId
	{
		get
		{
			return __pbn__parentUniqueId.GetValueOrDefault();
		}
		set
		{
			__pbn__parentUniqueId = value;
		}
	}

	[ProtoMember(7, Name = "op_params")]
	public ulong[] opParams { get; set; }

	[ProtoMember(8, Name = "verify_info")]
	public BattleVerifyInfo verifyInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOp(BuffOperator op)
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

	public void SetTarId(ulong tarId)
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

	public void SetClientTmpID(uint clientTmpID)
	{
		if (!ProtoPoolBase.CheckDefault(clientTmpID))
		{
			this.clientTmpID = clientTmpID;
		}
	}

	public bool ShouldSerializeClientTmpID()
	{
		return __pbn__clientTmpID.HasValue;
	}

	public void ResetClientTmpID()
	{
		__pbn__clientTmpID = null;
	}

	public void SetUniqueId(ulong uniqueId)
	{
		if (!ProtoPoolBase.CheckDefault(uniqueId))
		{
			this.uniqueId = uniqueId;
		}
	}

	public bool ShouldSerializeUniqueId()
	{
		return __pbn__uniqueId.HasValue;
	}

	public void ResetUniqueId()
	{
		__pbn__uniqueId = null;
	}

	public void SetParentUniqueId(ulong parentUniqueId)
	{
		if (!ProtoPoolBase.CheckDefault(parentUniqueId))
		{
			this.parentUniqueId = parentUniqueId;
		}
	}

	public bool ShouldSerializeParentUniqueId()
	{
		return __pbn__parentUniqueId.HasValue;
	}

	public void ResetParentUniqueId()
	{
		__pbn__parentUniqueId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOp();
		ResetTarId();
		if (buff != null)
		{
			ProtoFactory.Recycle(buff);
			buff = null;
		}
		ResetClientTmpID();
		ResetUniqueId();
		ResetParentUniqueId();
		opParams = null;
		if (verifyInfo != null)
		{
			ProtoFactory.Recycle(verifyInfo);
			verifyInfo = null;
		}
	}
}
