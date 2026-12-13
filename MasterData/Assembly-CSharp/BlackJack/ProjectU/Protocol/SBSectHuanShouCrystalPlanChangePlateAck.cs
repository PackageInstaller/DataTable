using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalPlanChangePlateAck : IMessage<SBSectHuanShouCrystalPlanChangePlateAck>, IMessage, IEquatable<SBSectHuanShouCrystalPlanChangePlateAck>, IDeepCloneable<SBSectHuanShouCrystalPlanChangePlateAck>
{
	private static readonly MessageParser<SBSectHuanShouCrystalPlanChangePlateAck> _parser = new MessageParser<SBSectHuanShouCrystalPlanChangePlateAck>(() => new SBSectHuanShouCrystalPlanChangePlateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CrystalPlanIdxFieldNumber = 2;

	private int CrystalPlanIdx_;

	public const int CrystalPlateIdFieldNumber = 3;

	private int CrystalPlateId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalPlanChangePlateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(25);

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
	public int CrystalPlateId
	{
		get
		{
			return CrystalPlateId_;
		}
		set
		{
			CrystalPlateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangePlateAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangePlateAck(SBSectHuanShouCrystalPlanChangePlateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CrystalPlanIdx_ = _1.CrystalPlanIdx_;
		CrystalPlateId_ = _1.CrystalPlateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangePlateAck Clone()
	{
		return new SBSectHuanShouCrystalPlanChangePlateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalPlanChangePlateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanChangePlateAck _1)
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
		if (CrystalPlateId != _1.CrystalPlateId)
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
		if (CrystalPlateId != 0)
		{
			num ^= CrystalPlateId.GetHashCode();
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
		if (CrystalPlateId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CrystalPlateId);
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
		if (CrystalPlateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalPlanChangePlateAck _1)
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
			if (_1.CrystalPlateId != 0)
			{
				CrystalPlateId = _1.CrystalPlateId;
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
				CrystalPlateId = _1.ReadInt32();
				break;
			}
		}
	}
}
