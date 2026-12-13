using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class HomeBuildingFunctionInfo : IMessage<HomeBuildingFunctionInfo>, IMessage, IEquatable<HomeBuildingFunctionInfo>, IDeepCloneable<HomeBuildingFunctionInfo>
{
	private static readonly MessageParser<HomeBuildingFunctionInfo> _parser = new MessageParser<HomeBuildingFunctionInfo>(() => new HomeBuildingFunctionInfo());

	private UnknownFieldSet _unknownFields;

	public const int FuncTypeFieldNumber = 1;

	private HomeBuildingFuncType FuncType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	public const int P3FieldNumber = 4;

	private int P3_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeBuildingFunctionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(117);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public HomeBuildingFuncType FuncType
	{
		get
		{
			return FuncType_;
		}
		set
		{
			FuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeBuildingFunctionInfo()
	{
	}

	[DebuggerNonUserCode]
	public HomeBuildingFunctionInfo(HomeBuildingFunctionInfo _1)
		: this()
	{
		FuncType_ = _1.FuncType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeBuildingFunctionInfo Clone()
	{
		return new HomeBuildingFunctionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeBuildingFunctionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeBuildingFunctionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FuncType != _1.FuncType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (P3 != _1.P3)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FuncType != HomeBuildingFuncType.HomeBuildingFuncType_None)
		{
			num ^= FuncType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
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
		if (FuncType != HomeBuildingFuncType.HomeBuildingFuncType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)FuncType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(P3);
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
		if (FuncType != HomeBuildingFuncType.HomeBuildingFuncType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FuncType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeBuildingFunctionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.FuncType != HomeBuildingFuncType.HomeBuildingFuncType_None)
			{
				FuncType = _1.FuncType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			if (_1.P3 != 0)
			{
				P3 = _1.P3;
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
				FuncType_ = (HomeBuildingFuncType)_1.ReadEnum();
				break;
			case 16u:
				P1 = _1.ReadInt32();
				break;
			case 24u:
				P2 = _1.ReadInt32();
				break;
			case 32u:
				P3 = _1.ReadInt32();
				break;
			}
		}
	}
}
