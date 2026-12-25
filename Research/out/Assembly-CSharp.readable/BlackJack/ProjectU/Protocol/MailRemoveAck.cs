using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MailRemoveAck : IMessage<MailRemoveAck>, IMessage, IEquatable<MailRemoveAck>, IDeepCloneable<MailRemoveAck>
{
	private static readonly MessageParser<MailRemoveAck> _parser = new MessageParser<MailRemoveAck>(() => new MailRemoveAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdsFieldNumber = 2;

	private static readonly FieldCodec<ulong> _repeated_InstanceIds_codec = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> InstanceIds_ = new RepeatedField<ulong>();

	public const int RemoveSucessInstanceIdsFieldNumber = 3;

	private static readonly FieldCodec<ulong> _repeated_RemoveSucessInstanceIds_codec = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> RemoveSucessInstanceIds_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<MailRemoveAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(11);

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
	public RepeatedField<ulong> InstanceIds => InstanceIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ulong> RemoveSucessInstanceIds => RemoveSucessInstanceIds_;

	[DebuggerNonUserCode]
	public MailRemoveAck()
	{
	}

	[DebuggerNonUserCode]
	public MailRemoveAck(MailRemoveAck p1)
		: this()
	{
		Result_ = p1.Result_;
		InstanceIds_ = p1.InstanceIds_.Clone();
		RemoveSucessInstanceIds_ = p1.RemoveSucessInstanceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailRemoveAck Clone()
	{
		return new MailRemoveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MailRemoveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailRemoveAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!InstanceIds_.Equals(p1.InstanceIds_))
		{
			return false;
		}
		if (!RemoveSucessInstanceIds_.Equals(p1.RemoveSucessInstanceIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= InstanceIds_.GetHashCode();
		num ^= RemoveSucessInstanceIds_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		InstanceIds_.WriteTo(p1, _repeated_InstanceIds_codec);
		RemoveSucessInstanceIds_.WriteTo(p1, _repeated_RemoveSucessInstanceIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += InstanceIds_.CalculateSize(_repeated_InstanceIds_codec);
		num += RemoveSucessInstanceIds_.CalculateSize(_repeated_RemoveSucessInstanceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailRemoveAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			InstanceIds_.Add(p1.InstanceIds_);
			RemoveSucessInstanceIds_.Add(p1.RemoveSucessInstanceIds_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				InstanceIds_.AddEntriesFrom(p1, _repeated_InstanceIds_codec);
				break;
			case 24u:
			case 26u:
				RemoveSucessInstanceIds_.AddEntriesFrom(p1, _repeated_RemoveSucessInstanceIds_codec);
				break;
			}
		}
	}
}
