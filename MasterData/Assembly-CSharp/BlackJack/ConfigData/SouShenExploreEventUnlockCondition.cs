using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SouShenExploreEventUnlockCondition : IMessage<SouShenExploreEventUnlockCondition>, IMessage, IEquatable<SouShenExploreEventUnlockCondition>, IDeepCloneable<SouShenExploreEventUnlockCondition>
{
	private static readonly MessageParser<SouShenExploreEventUnlockCondition> _parser = new MessageParser<SouShenExploreEventUnlockCondition>(() => new SouShenExploreEventUnlockCondition());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private SouShenExploreEventUnlockType Type_;

	public const int P1FieldNumber = 2;

	private int P1_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenExploreEventUnlockCondition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(193);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public SouShenExploreEventUnlockType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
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
	public SouShenExploreEventUnlockCondition()
	{
	}

	[DebuggerNonUserCode]
	public SouShenExploreEventUnlockCondition(SouShenExploreEventUnlockCondition _1)
		: this()
	{
		Type_ = _1.Type_;
		P1_ = _1.P1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenExploreEventUnlockCondition Clone()
	{
		return new SouShenExploreEventUnlockCondition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenExploreEventUnlockCondition);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenExploreEventUnlockCondition _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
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
		if (Type != SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Type);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(P1);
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
		if (Type != SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenExploreEventUnlockCondition _1)
	{
		if (_1 != null)
		{
			if (_1.Type != SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_Unknow)
			{
				Type = _1.Type;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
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
				Type_ = (SouShenExploreEventUnlockType)_1.ReadEnum();
				break;
			case 16u:
				P1 = _1.ReadInt32();
				break;
			}
		}
	}
}
