using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MailsGetAck : IMessage<MailsGetAck>, IMessage, IEquatable<MailsGetAck>, IDeepCloneable<MailsGetAck>
{
	private static readonly MessageParser<MailsGetAck> _parser = new MessageParser<MailsGetAck>(() => new MailsGetAck());

	private UnknownFieldSet _unknownFields;

	public const int MailsFieldNumber = 1;

	private static readonly FieldCodec<ProMail> _repeated_Mails_codec = FieldCodec.ForMessage(10u, ProMail.Parser);

	private readonly RepeatedField<ProMail> Mails_ = new RepeatedField<ProMail>();

	[DebuggerNonUserCode]
	public static MessageParser<MailsGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProMail> Mails => Mails_;

	[DebuggerNonUserCode]
	public MailsGetAck()
	{
	}

	[DebuggerNonUserCode]
	public MailsGetAck(MailsGetAck p1)
		: this()
	{
		Mails_ = p1.Mails_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailsGetAck Clone()
	{
		return new MailsGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MailsGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailsGetAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Mails_.Equals(p1.Mails_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Mails_.GetHashCode();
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
		Mails_.WriteTo(p1, _repeated_Mails_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Mails_.CalculateSize(_repeated_Mails_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailsGetAck p1)
	{
		if (p1 != null)
		{
			Mails_.Add(p1.Mails_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Mails_.AddEntriesFrom(p1, _repeated_Mails_codec);
			}
		}
	}
}
