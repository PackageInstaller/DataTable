using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SBSReputationUnlockInfo : IMessage<SBSReputationUnlockInfo>, IMessage, IEquatable<SBSReputationUnlockInfo>, IDeepCloneable<SBSReputationUnlockInfo>
{
	private static readonly MessageParser<SBSReputationUnlockInfo> _parser = new MessageParser<SBSReputationUnlockInfo>(() => new SBSReputationUnlockInfo());

	private UnknownFieldSet _unknownFields;

	public const int UnlockTypeFieldNumber = 1;

	private SBSReputationUnlockFuncType UnlockType_;

	public const int Param1FieldNumber = 2;

	private int Param1_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSReputationUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(179);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public SBSReputationUnlockFuncType UnlockType
	{
		get
		{
			return UnlockType_;
		}
		set
		{
			UnlockType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSReputationUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	public SBSReputationUnlockInfo(SBSReputationUnlockInfo _1)
		: this()
	{
		UnlockType_ = _1.UnlockType_;
		Param1_ = _1.Param1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSReputationUnlockInfo Clone()
	{
		return new SBSReputationUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSReputationUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSReputationUnlockInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UnlockType != _1.UnlockType)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UnlockType != SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_Unknow)
		{
			num ^= UnlockType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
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
		if (UnlockType != SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)UnlockType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Param1);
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
		if (UnlockType != SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnlockType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSReputationUnlockInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UnlockType != SBSReputationUnlockFuncType.SBSReputationUnlockFuncType_Unknow)
			{
				UnlockType = _1.UnlockType;
			}
			if (_1.Param1 != 0)
			{
				Param1 = _1.Param1;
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
				UnlockType_ = (SBSReputationUnlockFuncType)_1.ReadEnum();
				break;
			case 16u:
				Param1 = _1.ReadInt32();
				break;
			}
		}
	}
}
