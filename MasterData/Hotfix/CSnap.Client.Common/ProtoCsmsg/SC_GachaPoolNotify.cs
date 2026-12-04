using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_GachaPoolNotify : IMessage<SC_GachaPoolNotify>, IMessage, IEquatable<SC_GachaPoolNotify>, IDeepCloneable<SC_GachaPoolNotify>
{
	private static readonly MessageParser<SC_GachaPoolNotify> _parser = new MessageParser<SC_GachaPoolNotify>(() => new SC_GachaPoolNotify());

	private UnknownFieldSet _unknownFields;

	public const int UserGachaBoxFieldNumber = 1;

	private static readonly FieldCodec<GachaBox> _repeated_userGachaBox_codec = FieldCodec.ForMessage(10u, GachaBox.Parser);

	private readonly RepeatedField<GachaBox> userGachaBox_ = new RepeatedField<GachaBox>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GachaPoolNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GachaBoxReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<GachaBox> UserGachaBox => userGachaBox_;

	[DebuggerNonUserCode]
	public SC_GachaPoolNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_GachaPoolNotify(SC_GachaPoolNotify other)
		: this()
	{
		userGachaBox_ = other.userGachaBox_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GachaPoolNotify Clone()
	{
		return new SC_GachaPoolNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GachaPoolNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GachaPoolNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!userGachaBox_.Equals(other.userGachaBox_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= userGachaBox_.GetHashCode();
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
		userGachaBox_.WriteTo(output, _repeated_userGachaBox_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += userGachaBox_.CalculateSize(_repeated_userGachaBox_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GachaPoolNotify other)
	{
		if (other != null)
		{
			userGachaBox_.Add(other.userGachaBox_);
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
				userGachaBox_.AddEntriesFrom(input, _repeated_userGachaBox_codec);
			}
		}
	}
}
