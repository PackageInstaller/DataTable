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
	public SelectCardReq(SelectCardReq p1)
		: this()
	{
		CardPoolId_ = p1.CardPoolId_;
		IsSingle_ = p1.IsSingle_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardReq Clone()
	{
		return new SelectCardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectCardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardReq p1)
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
		if (IsSingle != p1.IsSingle)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CardPoolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CardPoolId);
		}
		if (IsSingle)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsSingle);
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
	public void MergeFrom(SelectCardReq p1)
	{
		if (p1 != null)
		{
			if (p1.CardPoolId != 0)
			{
				CardPoolId = p1.CardPoolId;
			}
			if (p1.IsSingle)
			{
				IsSingle = p1.IsSingle;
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
				IsSingle = p1.ReadBool();
				break;
			}
		}
	}
}
