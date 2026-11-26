using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleEntityInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tarId;

	private ulong? __pbn__tarIndex;

	private uint? __pbn__op;

	[ProtoMember(1, Name = "tar_id")]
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

	[ProtoMember(2, Name = "tar_index")]
	public ulong tarIndex
	{
		get
		{
			return __pbn__tarIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__tarIndex = value;
		}
	}

	[ProtoMember(3, Name = "op")]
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

	public void SetTarIndex(ulong tarIndex)
	{
		if (!ProtoPoolBase.CheckDefault(tarIndex))
		{
			this.tarIndex = tarIndex;
		}
	}

	public bool ShouldSerializeTarIndex()
	{
		return __pbn__tarIndex.HasValue;
	}

	public void ResetTarIndex()
	{
		__pbn__tarIndex = null;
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
		ResetTarIndex();
		ResetOp();
	}
}
