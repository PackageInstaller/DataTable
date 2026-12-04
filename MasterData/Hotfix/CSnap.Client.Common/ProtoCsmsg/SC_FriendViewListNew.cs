using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_FriendViewListNew : IMessage<SC_FriendViewListNew>, IMessage, IEquatable<SC_FriendViewListNew>, IDeepCloneable<SC_FriendViewListNew>
{
	private static readonly MessageParser<SC_FriendViewListNew> _parser = new MessageParser<SC_FriendViewListNew>(() => new SC_FriendViewListNew());

	private UnknownFieldSet _unknownFields;

	public const int ViewTypeFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_viewType_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> viewType_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_FriendViewListNew> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> ViewType => viewType_;

	[DebuggerNonUserCode]
	public SC_FriendViewListNew()
	{
	}

	[DebuggerNonUserCode]
	public SC_FriendViewListNew(SC_FriendViewListNew other)
		: this()
	{
		viewType_ = other.viewType_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_FriendViewListNew Clone()
	{
		return new SC_FriendViewListNew(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_FriendViewListNew);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_FriendViewListNew other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!viewType_.Equals(other.viewType_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= viewType_.GetHashCode();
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
		viewType_.WriteTo(output, _repeated_viewType_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += viewType_.CalculateSize(_repeated_viewType_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_FriendViewListNew other)
	{
		if (other != null)
		{
			viewType_.Add(other.viewType_);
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
				viewType_.AddEntriesFrom(input, _repeated_viewType_codec);
			}
		}
	}
}
