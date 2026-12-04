using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ViewFriend : IMessage<SC_ViewFriend>, IMessage, IEquatable<SC_ViewFriend>, IDeepCloneable<SC_ViewFriend>
{
	private static readonly MessageParser<SC_ViewFriend> _parser = new MessageParser<SC_ViewFriend>(() => new SC_ViewFriend());

	private UnknownFieldSet _unknownFields;

	public const int ViewTypeFieldNumber = 1;

	private int viewType_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<FriendBaseInfo> _repeated_infos_codec = FieldCodec.ForMessage(18u, FriendBaseInfo.Parser);

	private readonly RepeatedField<FriendBaseInfo> infos_ = new RepeatedField<FriendBaseInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ViewFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ViewType
	{
		get
		{
			return viewType_;
		}
		set
		{
			viewType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FriendBaseInfo> Infos => infos_;

	[DebuggerNonUserCode]
	public SC_ViewFriend()
	{
	}

	[DebuggerNonUserCode]
	public SC_ViewFriend(SC_ViewFriend other)
		: this()
	{
		viewType_ = other.viewType_;
		infos_ = other.infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ViewFriend Clone()
	{
		return new SC_ViewFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ViewFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ViewFriend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ViewType != other.ViewType)
		{
			return false;
		}
		if (!infos_.Equals(other.infos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ViewType != 0)
		{
			num ^= ViewType.GetHashCode();
		}
		num ^= infos_.GetHashCode();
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
		if (ViewType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ViewType);
		}
		infos_.WriteTo(output, _repeated_infos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ViewType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ViewType);
		}
		num += infos_.CalculateSize(_repeated_infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ViewFriend other)
	{
		if (other != null)
		{
			if (other.ViewType != 0)
			{
				ViewType = other.ViewType;
			}
			infos_.Add(other.infos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ViewType = input.ReadInt32();
				break;
			case 18u:
				infos_.AddEntriesFrom(input, _repeated_infos_codec);
				break;
			}
		}
	}
}
