using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalPlanUnequipCrystalAck : IMessage<SBSectHuanShouCrystalPlanUnequipCrystalAck>, IMessage, IEquatable<SBSectHuanShouCrystalPlanUnequipCrystalAck>, IDeepCloneable<SBSectHuanShouCrystalPlanUnequipCrystalAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalPlanUnequipCrystalAck> _parser = new MessageParser<SBSectHuanShouCrystalPlanUnequipCrystalAck>(() => new SBSectHuanShouCrystalPlanUnequipCrystalAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrystalPlanIdxFieldNumber = 2;

	private int CrystalPlanIdx_;

	public const int CrystalSlotIdxFieldNumber = 3;

	private int CrystalSlotIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalPlanUnequipCrystalAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(23);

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
	public SBSectHuanShouCrystalPlanUnequipCrystalAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanUnequipCrystalAck(SBSectHuanShouCrystalPlanUnequipCrystalAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CrystalPlanIdx_ = _1.CrystalPlanIdx_;
		CrystalSlotIdx_ = _1.CrystalSlotIdx_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanUnequipCrystalAck Clone()
	{
		return new SBSectHuanShouCrystalPlanUnequipCrystalAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalPlanUnequipCrystalAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanUnequipCrystalAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (CrystalPlanIdx != _1.CrystalPlanIdx)
		{
			return false;
		}
		if (CrystalSlotIdx != _1.CrystalSlotIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CrystalPlanIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CrystalPlanIdx);
		}
		if (CrystalSlotIdx != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CrystalSlotIdx);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalPlanUnequipCrystalAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CrystalPlanIdx != 0)
			{
				CrystalPlanIdx = _1.CrystalPlanIdx;
			}
			if (_1.CrystalSlotIdx != 0)
			{
				CrystalSlotIdx = _1.CrystalSlotIdx;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				CrystalPlanIdx = _1.ReadInt32();
				break;
			case 24u:
				CrystalSlotIdx = _1.ReadInt32();
				break;
			}
		}
	}
}
