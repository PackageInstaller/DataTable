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
	public SBSectHuanShouCrystalPlanChangePlateReq(SBSectHuanShouCrystalPlanChangePlateReq p1)
		: this()
	{
		CrystalPlanIdx_ = p1.CrystalPlanIdx_;
		CrystalPlateId_ = p1.CrystalPlateId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangePlateReq Clone()
	{
		return new SBSectHuanShouCrystalPlanChangePlateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalPlanChangePlateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanChangePlateReq p1)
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
		if (CrystalPlanIdx != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CrystalPlanIdx);
		}
		if (CrystalPlateId != 0)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(SBSectHuanShouCrystalPlanChangePlateReq p1)
	{
		if (p1 != null)
		{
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
				CrystalPlanIdx = p1.ReadInt32();
				break;
			case 16u:
				CrystalPlateId = p1.ReadInt32();
				break;
			}
		}
	}
}
