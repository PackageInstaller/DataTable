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
	public SouShenSelectCardReq(SouShenSelectCardReq p1)
		: this()
	{
		CardPoolId_ = p1.CardPoolId_;
		CardNum_ = p1.CardNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardReq Clone()
	{
		return new SouShenSelectCardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenSelectCardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSelectCardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CardPoolId != p1.CardPoolId)
		{
			return false;
		}
		if (CardNum != p1.CardNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CardPoolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CardPoolId);
		}
		if (CardNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CardNum);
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
	public void MergeFrom(SouShenSelectCardReq p1)
	{
		if (p1 != null)
		{
			if (p1.CardPoolId != 0)
			{
				CardPoolId = p1.CardPoolId;
			}
			if (p1.CardNum != 0)
			{
				CardNum = p1.CardNum;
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
				CardPoolId = p1.ReadInt32();
				break;
			case 16u:
				CardNum = p1.ReadInt32();
				break;
			}
		}
	}
}
