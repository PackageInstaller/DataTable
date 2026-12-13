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
	public MailRemoveReq(MailRemoveReq _1)
		: this()
	{
		InstanceIds_ = _1.InstanceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailRemoveReq Clone()
	{
		return new MailRemoveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MailRemoveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailRemoveReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!InstanceIds_.Equals(_1.InstanceIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		InstanceIds_.WriteTo(_1, _repeated_InstanceIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(MailRemoveReq _1)
	{
		if (_1 != null)
		{
			InstanceIds_.Add(_1.InstanceIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				InstanceIds_.AddEntriesFrom(_1, _repeated_InstanceIds_codec);
			}
		}
	}
}
