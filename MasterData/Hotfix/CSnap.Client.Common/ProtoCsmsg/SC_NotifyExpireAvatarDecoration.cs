using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyExpireAvatarDecoration : IMessage<SC_NotifyExpireAvatarDecoration>, IMessage, IEquatable<SC_NotifyExpireAvatarDecoration>, IDeepCloneable<SC_NotifyExpireAvatarDecoration>
{
	private static readonly MessageParser<SC_NotifyExpireAvatarDecoration> _parser = new MessageParser<SC_NotifyExpireAvatarDecoration>(() => new SC_NotifyExpireAvatarDecoration());

	private UnknownFieldSet _unknownFields;

	public const int AvatarDecorationIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_avatarDecorationIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> avatarDecorationIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyExpireAvatarDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> AvatarDecorationIds => avatarDecorationIds_;

	[DebuggerNonUserCode]
	public SC_NotifyExpireAvatarDecoration()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireAvatarDecoration(SC_NotifyExpireAvatarDecoration other)
		: this()
	{
		avatarDecorationIds_ = other.avatarDecorationIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyExpireAvatarDecoration Clone()
	{
		return new SC_NotifyExpireAvatarDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyExpireAvatarDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyExpireAvatarDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!avatarDecorationIds_.Equals(other.avatarDecorationIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= avatarDecorationIds_.GetHashCode();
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
		avatarDecorationIds_.WriteTo(output, _repeated_avatarDecorationIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += avatarDecorationIds_.CalculateSize(_repeated_avatarDecorationIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyExpireAvatarDecoration other)
	{
		if (other != null)
		{
			avatarDecorationIds_.Add(other.avatarDecorationIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				avatarDecorationIds_.AddEntriesFrom(input, _repeated_avatarDecorationIds_codec);
			}
		}
	}
}
