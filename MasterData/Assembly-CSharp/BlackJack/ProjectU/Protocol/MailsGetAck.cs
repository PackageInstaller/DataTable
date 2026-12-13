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
	public MailsGetAck(MailsGetAck _1)
		: this()
	{
		Mails_ = _1.Mails_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailsGetAck Clone()
	{
		return new MailsGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MailsGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailsGetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Mails_.Equals(_1.Mails_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		Mails_.WriteTo(_1, _repeated_Mails_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(MailsGetAck _1)
	{
		if (_1 != null)
		{
			Mails_.Add(_1.Mails_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Mails_.AddEntriesFrom(_1, _repeated_Mails_codec);
			}
		}
	}
}
