using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenSelectCardGroupAck : IMessage<SouShenSelectCardGroupAck>, IMessage, IEquatable<SouShenSelectCardGroupAck>, IDeepCloneable<SouShenSelectCardGroupAck>
{
	private static readonly MessageParser<SouShenSelectCardGroupAck> _parser = new MessageParser<SouShenSelectCardGroupAck>(() => new SouShenSelectCardGroupAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CardGroupIdFieldNumber = 2;

	private int CardGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenSelectCardGroupAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGroupId
	{
		get
		{
			return CardGroupId_;
		}
		set
		{
			CardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardGroupAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardGroupAck(SouShenSelectCardGroupAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CardGroupId_ = _1.CardGroupId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardGroupAck Clone()
	{
		return new SouShenSelectCardGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenSelectCardGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSelectCardGroupAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (CardGroupId != _1.CardGroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CardGroupId != 0)
		{
			num ^= CardGroupId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CardGroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardGroupId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenSelectCardGroupAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CardGroupId != 0)
			{
				CardGroupId = _1.CardGroupId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				CardGroupId = _1.ReadInt32();
				break;
			}
		}
	}
}
