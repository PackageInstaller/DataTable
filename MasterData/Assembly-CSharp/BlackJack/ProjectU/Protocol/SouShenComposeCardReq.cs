using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenComposeCardReq : IMessage<SouShenComposeCardReq>, IMessage, IEquatable<SouShenComposeCardReq>, IDeepCloneable<SouShenComposeCardReq>
{
	private static readonly MessageParser<SouShenComposeCardReq> _parser = new MessageParser<SouShenComposeCardReq>(() => new SouShenComposeCardReq());

	private UnknownFieldSet _unknownFields;

	public const int CardIdFieldNumber = 1;

	private int CardId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenComposeCardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(66);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CardId
	{
		get
		{
			return CardId_;
		}
		set
		{
			CardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenComposeCardReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenComposeCardReq(SouShenComposeCardReq p1)
		: this()
	{
		CardId_ = p1.CardId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenComposeCardReq Clone()
	{
		return new SouShenComposeCardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenComposeCardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenComposeCardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CardId != p1.CardId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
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
		if (CardId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CardId);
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
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenComposeCardReq p1)
	{
		if (p1 != null)
		{
			if (p1.CardId != 0)
			{
				CardId = p1.CardId;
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
				CardId = p1.ReadInt32();
			}
		}
	}
}
