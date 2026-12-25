using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalPlanEquipCrystalAck : IMessage<SBSectHuanShouCrystalPlanEquipCrystalAck>, IMessage, IEquatable<SBSectHuanShouCrystalPlanEquipCrystalAck>, IDeepCloneable<SBSectHuanShouCrystalPlanEquipCrystalAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalPlanEquipCrystalAck> _parser = new MessageParser<SBSectHuanShouCrystalPlanEquipCrystalAck>(() => new SBSectHuanShouCrystalPlanEquipCrystalAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrystalPlanIdxFieldNumber = 2;

	private int CrystalPlanIdx_;

	public const int CrystalSlotIdxFieldNumber = 3;

	private int CrystalSlotIdx_;

	public const int CrystalInstIdFieldNumber = 4;

	private long CrystalInstId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalPlanEquipCrystalAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public SBSectHuanShouCrystalPlanEquipCrystalAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanEquipCrystalAck(SBSectHuanShouCrystalPlanEquipCrystalAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CrystalPlanIdx_ = p1.CrystalPlanIdx_;
		CrystalSlotIdx_ = p1.CrystalSlotIdx_;
		CrystalInstId_ = p1.CrystalInstId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanEquipCrystalAck Clone()
	{
		return new SBSectHuanShouCrystalPlanEquipCrystalAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalPlanEquipCrystalAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanEquipCrystalAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CrystalPlanIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CrystalPlanIdx);
		}
		if (CrystalSlotIdx != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CrystalSlotIdx);
		}
		if (CrystalInstId != 0L)
		{
			p1.WriteRawTag(32);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SBSectHuanShouCrystalPlanEquipCrystalAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				CrystalPlanIdx = p1.ReadInt32();
				break;
			case 24u:
				CrystalSlotIdx = p1.ReadInt32();
				break;
			case 32u:
				CrystalInstId = p1.ReadInt64();
				break;
			}
		}
	}
}
