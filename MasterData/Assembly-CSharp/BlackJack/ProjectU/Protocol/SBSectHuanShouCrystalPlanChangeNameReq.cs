using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouCrystalPlanChangeNameReq : IMessage<SBSectHuanShouCrystalPlanChangeNameReq>, IMessage, IEquatable<SBSectHuanShouCrystalPlanChangeNameReq>, IDeepCloneable<SBSectHuanShouCrystalPlanChangeNameReq>
{
	private static readonly MessageParser<SBSectHuanShouCrystalPlanChangeNameReq> _parser = new MessageParser<SBSectHuanShouCrystalPlanChangeNameReq>(() => new SBSectHuanShouCrystalPlanChangeNameReq());

	private UnknownFieldSet _unknownFields;

	public const int CrystalPlanIdxFieldNumber = 1;

	private int CrystalPlanIdx_;

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouCrystalPlanChangeNameReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(26);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangeNameReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangeNameReq(SBSectHuanShouCrystalPlanChangeNameReq _1)
		: this()
	{
		CrystalPlanIdx_ = _1.CrystalPlanIdx_;
		Name_ = _1.Name_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalPlanChangeNameReq Clone()
	{
		return new SBSectHuanShouCrystalPlanChangeNameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouCrystalPlanChangeNameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouCrystalPlanChangeNameReq _1)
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
		if (Name != _1.Name)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Name);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouCrystalPlanChangeNameReq _1)
	{
		if (_1 != null)
		{
			if (_1.CrystalPlanIdx != 0)
			{
				CrystalPlanIdx = _1.CrystalPlanIdx;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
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
			case 18u:
				Name = _1.ReadString();
				break;
			}
		}
	}
}
