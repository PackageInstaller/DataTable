using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalPlanChangePlateReq : IMessage<SBSectHuanShouCrystalPlanChangePlateReq>, IMessage, IEquatable<SBSectHuanShouCrystalPlanChangePlateReq>, IDeepCloneable<SBSectHuanShouCrystalPlanChangePlateReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalPlanChangePlateReq> _parser = new MessageParser<SBSectHuanShouCrystalPlanChangePlateReq>(() => new SBSectHuanShouCrystalPlanChangePlateReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalPlanIdxFieldNumber = 1;

	private int CrystalPlanIdx_;

	public const int CrystalPlateIdFieldNumber = 2;

	private int CrystalPlateId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalPlanChangePlateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(24);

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
	public SBSectHuanShouCrystalPlanChangePlateReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangePlateReq(SBSectHuanShouCrystalPlanChangePlateReq _1)
		: this()
	{
		CrystalPlanIdx_ = _1.CrystalPlanIdx_;
		CrystalPlateId_ = _1.CrystalPlateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangePlateReq Clone()
	{
		return new SBSectHuanShouCrystalPlanChangePlateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalPlanChangePlateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanChangePlateReq _1)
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
		if (CrystalPlanIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CrystalPlanIdx);
		}
		if (CrystalPlateId != 0)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(SBSectHuanShouCrystalPlanChangePlateReq _1)
	{
		if (_1 != null)
		{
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
				CrystalPlanIdx = _1.ReadInt32();
				break;
			case 16u:
				CrystalPlateId = _1.ReadInt32();
				break;
			}
		}
	}
}
