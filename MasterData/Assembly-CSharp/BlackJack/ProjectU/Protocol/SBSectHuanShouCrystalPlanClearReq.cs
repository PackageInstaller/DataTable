using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalPlanClearReq : IMessage<SBSectHuanShouCrystalPlanClearReq>, IMessage, IEquatable<SBSectHuanShouCrystalPlanClearReq>, IDeepCloneable<SBSectHuanShouCrystalPlanClearReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalPlanClearReq> _parser = new MessageParser<SBSectHuanShouCrystalPlanClearReq>(() => new SBSectHuanShouCrystalPlanClearReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalPlanIdxFieldNumber = 1;

	private int CrystalPlanIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalPlanClearReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(28);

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
	public SBSectHuanShouCrystalPlanClearReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanClearReq(SBSectHuanShouCrystalPlanClearReq p1)
		: this()
	{
		CrystalPlanIdx_ = p1.CrystalPlanIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanClearReq Clone()
	{
		return new SBSectHuanShouCrystalPlanClearReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouCrystalPlanClearReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanClearReq p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalPlanClearReq p1)
	{
		if (p1 != null)
		{
			if (p1.CrystalPlanIdx != 0)
			{
				CrystalPlanIdx = p1.CrystalPlanIdx;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CrystalPlanIdx = p1.ReadInt32();
			}
		}
	}
}
