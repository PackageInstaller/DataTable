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
	public SBSectHuanShouCrystalPlanEquipCrystalReq(SBSectHuanShouCrystalPlanEquipCrystalReq p1)
		: this()
	{
		CrystalPlanIdx_ = p1.CrystalPlanIdx_;
		CrystalSlotIdx_ = p1.CrystalSlotIdx_;
		CrystalInstId_ = p1.CrystalInstId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanEquipCrystalReq Clone()
	{
		return new SBSectHuanShouCrystalPlanEquipCrystalReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalPlanEquipCrystalReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanEquipCrystalReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CrystalPlanIdx != p1.CrystalPlanIdx)
		{
			return false;
		}
		if (CrystalSlotIdx != p1.CrystalSlotIdx)
		{
			return false;
		}
		if (CrystalInstId != p1.CrystalInstId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CrystalPlanIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CrystalPlanIdx);
		}
		if (CrystalSlotIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CrystalSlotIdx);
		}
		if (CrystalInstId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(CrystalInstId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SBSectHuanShouCrystalPlanEquipCrystalReq p1)
	{
		if (p1 != null)
		{
			if (p1.CrystalPlanIdx != 0)
			{
				CrystalPlanIdx = p1.CrystalPlanIdx;
			}
			if (p1.CrystalSlotIdx != 0)
			{
				CrystalSlotIdx = p1.CrystalSlotIdx;
			}
			if (p1.CrystalInstId != 0L)
			{
				CrystalInstId = p1.CrystalInstId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				CrystalPlanIdx = p1.ReadInt32();
				break;
			case 16u:
				CrystalSlotIdx = p1.ReadInt32();
				break;
			case 24u:
				CrystalInstId = p1.ReadInt64();
				break;
			}
		}
	}
}
