using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_PendingApplications : IMessage<SC_PendingApplications>, IMessage, IEquatable<SC_PendingApplications>, IDeepCloneable<SC_PendingApplications>
{
	private static readonly MessageParser<SC_PendingApplications> _parser = new MessageParser<SC_PendingApplications>(() => new SC_PendingApplications());

	private UnknownFieldSet _unknownFields;

	public const int ApplyInfosFieldNumber = 1;

	private static readonly FieldCodec<FriendBaseInfo> _repeated_applyInfos_codec = FieldCodec.ForMessage(10u, FriendBaseInfo.Parser);

	private readonly RepeatedField<FriendBaseInfo> applyInfos_ = new RepeatedField<FriendBaseInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_PendingApplications> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<FriendBaseInfo> ApplyInfos => applyInfos_;

	[DebuggerNonUserCode]
	public SC_PendingApplications()
	{
	}

	[DebuggerNonUserCode]
	public SC_PendingApplications(SC_PendingApplications other)
		: this()
	{
		applyInfos_ = other.applyInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_PendingApplications Clone()
	{
		return new SC_PendingApplications(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_PendingApplications);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_PendingApplications other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!applyInfos_.Equals(other.applyInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= applyInfos_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		applyInfos_.WriteTo(output, _repeated_applyInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += applyInfos_.CalculateSize(_repeated_applyInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_PendingApplications other)
	{
		if (other != null)
		{
			applyInfos_.Add(other.applyInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				applyInfos_.AddEntriesFrom(input, _repeated_applyInfos_codec);
			}
		}
	}
}
