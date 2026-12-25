using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenSelectCardGroupReq : IMessage<SouShenSelectCardGroupReq>, IMessage, IEquatable<SouShenSelectCardGroupReq>, IDeepCloneable<SouShenSelectCardGroupReq>
{
	private static readonly MessageParser<SouShenSelectCardGroupReq> _parser = new MessageParser<SouShenSelectCardGroupReq>(() => new SouShenSelectCardGroupReq());

	private UnknownFieldSet _unknownFields;

	public const int CardGroupIdFieldNumber = 1;

	private int CardGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenSelectCardGroupReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SouShenSelectCardGroupReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardGroupReq(SouShenSelectCardGroupReq p1)
		: this()
	{
		CardGroupId_ = p1.CardGroupId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardGroupReq Clone()
	{
		return new SouShenSelectCardGroupReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenSelectCardGroupReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSelectCardGroupReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CardGroupId != p1.CardGroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CardGroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CardGroupId);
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
	public void MergeFrom(SouShenSelectCardGroupReq p1)
	{
		if (p1 != null)
		{
			if (p1.CardGroupId != 0)
			{
				CardGroupId = p1.CardGroupId;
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
				CardGroupId = p1.ReadInt32();
			}
		}
	}
}
