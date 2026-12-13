using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalPlanEquipCrystalReq : IMessage<SBSectHuanShouCrystalPlanEquipCrystalReq>, IMessage, IEquatable<SBSectHuanShouCrystalPlanEquipCrystalReq>, IDeepCloneable<SBSectHuanShouCrystalPlanEquipCrystalReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalPlanEquipCrystalReq> _parser = new MessageParser<SBSectHuanShouCrystalPlanEquipCrystalReq>(() => new SBSectHuanShouCrystalPlanEquipCrystalReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalPlanIdxFieldNumber = 1;

	private int CrystalPlanIdx_;

	public const int CrystalSlotIdxFieldNumber = 2;

	private int CrystalSlotIdx_;

	public const int CrystalInstIdFieldNumber = 3;

	private long CrystalInstId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalPlanEquipCrystalReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CrystalPlanIdx
	{
		get
		{
			return CrystalPlanIdx_;
		}
		set
		{
			CrystalPlanIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CrystalSlotIdx
	{
		get
		{
			return CrystalSlotIdx_;
		}
		set
		{
			CrystalSlotIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CrystalInstId
	{
		get
		{
			return CrystalInstId_;
		}
		set
		{
			CrystalInstId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanEquipCrystalReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanEquipCrystalReq(SBSectHuanShouCrystalPlanEquipCrystalReq _1)
		: this()
	{
		CrystalPlanIdx_ = _1.CrystalPlanIdx_;
		CrystalSlotIdx_ = _1.CrystalSlotIdx_;
		CrystalInstId_ = _1.CrystalInstId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanEquipCrystalReq Clone()
	{
		return new SBSectHuanShouCrystalPlanEquipCrystalReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalPlanEquipCrystalReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanEquipCrystalReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CrystalPlanIdx != _1.CrystalPlanIdx)
		{
			return false;
		}
		if (CrystalSlotIdx != _1.CrystalSlotIdx)
		{
			return false;
		}
		if (CrystalInstId != _1.CrystalInstId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CrystalPlanIdx != 0)
		{
			num ^= CrystalPlanIdx.GetHashCode();
		}
		if (CrystalSlotIdx != 0)
		{
			num ^= CrystalSlotIdx.GetHashCode();
		}
		if (CrystalInstId != 0L)
		{
			num ^= CrystalInstId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (CrystalPlanIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CrystalPlanIdx);
		}
		if (CrystalSlotIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CrystalSlotIdx);
		}
		if (CrystalInstId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(CrystalInstId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CrystalPlanIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlanIdx);
		}
		if (CrystalSlotIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalSlotIdx);
		}
		if (CrystalInstId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CrystalInstId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalPlanEquipCrystalReq _1)
	{
		if (_1 != null)
		{
			if (_1.CrystalPlanIdx != 0)
			{
				CrystalPlanIdx = _1.CrystalPlanIdx;
			}
			if (_1.CrystalSlotIdx != 0)
			{
				CrystalSlotIdx = _1.CrystalSlotIdx;
			}
			if (_1.CrystalInstId != 0L)
			{
				CrystalInstId = _1.CrystalInstId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				CrystalPlanIdx = _1.ReadInt32();
				break;
			case 16u:
				CrystalSlotIdx = _1.ReadInt32();
				break;
			case 24u:
				CrystalInstId = _1.ReadInt64();
				break;
			}
		}
	}
}
