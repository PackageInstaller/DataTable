using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SpecialTicketInfo : IMessage<SpecialTicketInfo>, IMessage, IEquatable<SpecialTicketInfo>, IDeepCloneable<SpecialTicketInfo>
{
	private static readonly MessageParser<SpecialTicketInfo> _parser = new MessageParser<SpecialTicketInfo>(() => new SpecialTicketInfo());

	private UnknownFieldSet _unknownFields;

	public const int TicketFieldNumber = 1;

	private int Ticket_;

	public const int IsSingleFieldNumber = 2;

	private bool IsSingle_;

	[DebuggerNonUserCode]
	public static MessageParser<SpecialTicketInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(198);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Ticket
	{
		get
		{
			return Ticket_;
		}
		set
		{
			Ticket_ = value;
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
	public SpecialTicketInfo()
	{
	}

	[DebuggerNonUserCode]
	public SpecialTicketInfo(SpecialTicketInfo p1)
		: this()
	{
		Ticket_ = p1.Ticket_;
		IsSingle_ = p1.IsSingle_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpecialTicketInfo Clone()
	{
		return new SpecialTicketInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SpecialTicketInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpecialTicketInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Ticket != p1.Ticket)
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
		if (Ticket != 0)
		{
			num ^= Ticket.GetHashCode();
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
		if (Ticket != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Ticket);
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
		if (Ticket != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ticket);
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
	public void MergeFrom(SpecialTicketInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Ticket != 0)
			{
				Ticket = p1.Ticket;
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
				Ticket = p1.ReadInt32();
				break;
			case 16u:
				IsSingle = p1.ReadBool();
				break;
			}
		}
	}
}
