using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenSelectCardReq : IMessage<SouShenSelectCardReq>, IMessage, IEquatable<SouShenSelectCardReq>, IDeepCloneable<SouShenSelectCardReq>
{
	private static readonly MessageParser<SouShenSelectCardReq> _parser = new MessageParser<SouShenSelectCardReq>(() => new SouShenSelectCardReq());

	private UnknownFieldSet _unknownFields;

	public const int CardPoolIdFieldNumber = 1;

	private int CardPoolId_;

	public const int CardNumFieldNumber = 2;

	private int CardNum_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenSelectCardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardNum
	{
		get
		{
			return CardNum_;
		}
		set
		{
			CardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardReq(SouShenSelectCardReq _1)
		: this()
	{
		CardPoolId_ = _1.CardPoolId_;
		CardNum_ = _1.CardNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardReq Clone()
	{
		return new SouShenSelectCardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenSelectCardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSelectCardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (CardNum != _1.CardNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		if (CardNum != 0)
		{
			num ^= CardNum.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CardPoolId);
		}
		if (CardNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardNum);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		if (CardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenSelectCardReq _1)
	{
		if (_1 != null)
		{
			if (_1.CardPoolId != 0)
			{
				CardPoolId = _1.CardPoolId;
			}
			if (_1.CardNum != 0)
			{
				CardNum = _1.CardNum;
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
				CardPoolId = _1.ReadInt32();
				break;
			case 16u:
				CardNum = _1.ReadInt32();
				break;
			}
		}
	}
}
