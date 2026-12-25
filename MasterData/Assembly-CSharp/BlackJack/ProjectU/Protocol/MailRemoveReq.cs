using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MailRemoveReq : IMessage<MailRemoveReq>, IMessage, IEquatable<MailRemoveReq>, IDeepCloneable<MailRemoveReq>
{
	private static readonly MessageParser<MailRemoveReq> _parser = new MessageParser<MailRemoveReq>(() => new MailRemoveReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdsFieldNumber = 1;

	private static readonly FieldCodec<ulong> _repeated_InstanceIds_codec = FieldCodec.ForUInt64(10u);

	private readonly RepeatedField<ulong> InstanceIds_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<MailRemoveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ulong> InstanceIds => InstanceIds_;

	[DebuggerNonUserCode]
	public MailRemoveReq()
	{
	}

	[DebuggerNonUserCode]
	public MailRemoveReq(MailRemoveReq p1)
		: this()
	{
		InstanceIds_ = p1.InstanceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailRemoveReq Clone()
	{
		return new MailRemoveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MailRemoveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailRemoveReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!InstanceIds_.Equals(p1.InstanceIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= InstanceIds_.GetHashCode();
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
		InstanceIds_.WriteTo(p1, _repeated_InstanceIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += InstanceIds_.CalculateSize(_repeated_InstanceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailRemoveReq p1)
	{
		if (p1 != null)
		{
			InstanceIds_.Add(p1.InstanceIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				InstanceIds_.AddEntriesFrom(p1, _repeated_InstanceIds_codec);
			}
		}
	}
}
