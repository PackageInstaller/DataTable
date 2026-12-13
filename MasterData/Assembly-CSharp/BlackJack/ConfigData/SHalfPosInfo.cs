using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SHalfPosInfo : IMessage<SHalfPosInfo>, IMessage, IEquatable<SHalfPosInfo>, IDeepCloneable<SHalfPosInfo>
{
	private static readonly MessageParser<SHalfPosInfo> _parser = new MessageParser<SHalfPosInfo>(() => new SHalfPosInfo());

	private UnknownFieldSet _unknownFields;

	public const int SignFieldNumber = 1;

	private ActorSign Sign_;

	public const int CareerFieldNumber = 2;

	private CareerType Career_;

	[DebuggerNonUserCode]
	public static MessageParser<SHalfPosInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(185);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ActorSign Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CareerType Career
	{
		get
		{
			return Career_;
		}
		set
		{
			Career_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SHalfPosInfo()
	{
	}

	[DebuggerNonUserCode]
	public SHalfPosInfo(SHalfPosInfo _1)
		: this()
	{
		Sign_ = _1.Sign_;
		Career_ = _1.Career_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SHalfPosInfo Clone()
	{
		return new SHalfPosInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SHalfPosInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SHalfPosInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		if (Career != _1.Career)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num ^= Sign.GetHashCode();
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			num ^= Career.GetHashCode();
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
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Sign);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			_1.WriteRawTag(16);
			_1.WriteEnum((int)Career);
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
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Sign);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Career);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SHalfPosInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Sign != ActorSign.ActorSign_Unknow)
			{
				Sign = _1.Sign;
			}
			if (_1.Career != CareerType.CareerType_Swordsman)
			{
				Career = _1.Career;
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
				Sign_ = (ActorSign)_1.ReadEnum();
				break;
			case 16u:
				Career_ = (CareerType)_1.ReadEnum();
				break;
			}
		}
	}
}
