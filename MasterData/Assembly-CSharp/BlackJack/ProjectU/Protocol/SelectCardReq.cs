using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectCardReq : IMessage<SelectCardReq>, IMessage, IEquatable<SelectCardReq>, IDeepCloneable<SelectCardReq>
{
	private static readonly MessageParser<SelectCardReq> _parser = new MessageParser<SelectCardReq>(() => new SelectCardReq());

	private UnknownFieldSet _unknownFields;

	public const int CardPoolIdFieldNumber = 1;

	private int CardPoolId_;

	public const int IsSingleFieldNumber = 2;

	private bool IsSingle_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectCardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsSingle
	{
		get
		{
			return IsSingle_;
		}
		set
		{
			IsSingle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelectCardReq()
	{
	}

	[DebuggerNonUserCode]
	public SelectCardReq(SelectCardReq _1)
		: this()
	{
		CardPoolId_ = _1.CardPoolId_;
		IsSingle_ = _1.IsSingle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardReq Clone()
	{
		return new SelectCardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectCardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardReq _1)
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
		if (IsSingle != _1.IsSingle)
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
		if (IsSingle)
		{
			num ^= IsSingle.GetHashCode();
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
		if (IsSingle)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsSingle);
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
		if (IsSingle)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectCardReq _1)
	{
		if (_1 != null)
		{
			if (_1.CardPoolId != 0)
			{
				CardPoolId = _1.CardPoolId;
			}
			if (_1.IsSingle)
			{
				IsSingle = _1.IsSingle;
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
				IsSingle = _1.ReadBool();
				break;
			}
		}
	}
}
