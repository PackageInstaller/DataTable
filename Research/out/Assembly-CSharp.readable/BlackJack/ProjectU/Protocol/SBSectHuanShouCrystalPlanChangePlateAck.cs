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
	public SBSectHuanShouCrystalPlanChangePlateAck(SBSectHuanShouCrystalPlanChangePlateAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CrystalPlanIdx_ = p1.CrystalPlanIdx_;
		CrystalPlateId_ = p1.CrystalPlateId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangePlateAck Clone()
	{
		return new SBSectHuanShouCrystalPlanChangePlateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalPlanChangePlateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanChangePlateAck p1)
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
		if (CrystalPlateId != p1.CrystalPlateId)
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
		if (CrystalPlateId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CrystalPlateId);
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
	public void MergeFrom(SBSectHuanShouCrystalPlanChangePlateAck p1)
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
			if (p1.CrystalPlateId != 0)
			{
				CrystalPlateId = p1.CrystalPlateId;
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
				CrystalPlateId = p1.ReadInt32();
				break;
			}
		}
	}
}
