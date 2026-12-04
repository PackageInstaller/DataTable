using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_SearchFriend : IMessage<SC_SearchFriend>, IMessage, IEquatable<SC_SearchFriend>, IDeepCloneable<SC_SearchFriend>
{
	private static readonly MessageParser<SC_SearchFriend> _parser = new MessageParser<SC_SearchFriend>(() => new SC_SearchFriend());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private uint targetUserId_;

	public const int SearchFriendFieldNumber = 2;

	private FriendBaseInfo searchFriend_;

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SearchFriend> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint TargetUserId
	{
		get
		{
			return targetUserId_;
		}
		set
		{
			targetUserId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendBaseInfo SearchFriend
	{
		get
		{
			return searchFriend_;
		}
		set
		{
			searchFriend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_SearchFriend()
	{
	}

	[DebuggerNonUserCode]
	public SC_SearchFriend(SC_SearchFriend other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		searchFriend_ = ((other.searchFriend_ != null) ? other.searchFriend_.Clone() : null);
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SearchFriend Clone()
	{
		return new SC_SearchFriend(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SearchFriend);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SearchFriend other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUserId != other.TargetUserId)
		{
			return false;
		}
		if (!object.Equals(SearchFriend, other.SearchFriend))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetUserId != 0)
		{
			num ^= TargetUserId.GetHashCode();
		}
		if (searchFriend_ != null)
		{
			num ^= SearchFriend.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		if (TargetUserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(TargetUserId);
		}
		if (searchFriend_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(SearchFriend);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TargetUserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TargetUserId);
		}
		if (searchFriend_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SearchFriend);
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SearchFriend other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TargetUserId != 0)
		{
			TargetUserId = other.TargetUserId;
		}
		if (other.searchFriend_ != null)
		{
			if (searchFriend_ == null)
			{
				SearchFriend = new FriendBaseInfo();
			}
			SearchFriend.MergeFrom(other.SearchFriend);
		}
		if (other.ErrorCode != 0)
		{
			ErrorCode = other.ErrorCode;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				TargetUserId = input.ReadUInt32();
				break;
			case 18u:
				if (searchFriend_ == null)
				{
					SearchFriend = new FriendBaseInfo();
				}
				input.ReadMessage(SearchFriend);
				break;
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
