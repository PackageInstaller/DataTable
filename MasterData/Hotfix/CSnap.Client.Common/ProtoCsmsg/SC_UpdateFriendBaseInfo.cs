using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateFriendBaseInfo : IMessage<SC_UpdateFriendBaseInfo>, IMessage, IEquatable<SC_UpdateFriendBaseInfo>, IDeepCloneable<SC_UpdateFriendBaseInfo>
{
	private static readonly MessageParser<SC_UpdateFriendBaseInfo> _parser = new MessageParser<SC_UpdateFriendBaseInfo>(() => new SC_UpdateFriendBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int UpdateTypeFieldNumber = 1;

	private int updateType_;

	public const int FriendBaseInfoFieldNumber = 2;

	private FriendBaseInfo friendBaseInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateFriendBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UpdateType
	{
		get
		{
			return updateType_;
		}
		set
		{
			updateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendBaseInfo FriendBaseInfo
	{
		get
		{
			return friendBaseInfo_;
		}
		set
		{
			friendBaseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateFriendBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateFriendBaseInfo(SC_UpdateFriendBaseInfo other)
		: this()
	{
		updateType_ = other.updateType_;
		friendBaseInfo_ = ((other.friendBaseInfo_ != null) ? other.friendBaseInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateFriendBaseInfo Clone()
	{
		return new SC_UpdateFriendBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateFriendBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateFriendBaseInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UpdateType != other.UpdateType)
		{
			return false;
		}
		if (!object.Equals(FriendBaseInfo, other.FriendBaseInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UpdateType != 0)
		{
			num ^= UpdateType.GetHashCode();
		}
		if (friendBaseInfo_ != null)
		{
			num ^= FriendBaseInfo.GetHashCode();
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
		if (UpdateType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(UpdateType);
		}
		if (friendBaseInfo_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(FriendBaseInfo);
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
		if (UpdateType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UpdateType);
		}
		if (friendBaseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FriendBaseInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateFriendBaseInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UpdateType != 0)
		{
			UpdateType = other.UpdateType;
		}
		if (other.friendBaseInfo_ != null)
		{
			if (friendBaseInfo_ == null)
			{
				FriendBaseInfo = new FriendBaseInfo();
			}
			FriendBaseInfo.MergeFrom(other.FriendBaseInfo);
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
				UpdateType = input.ReadInt32();
				break;
			case 18u:
				if (friendBaseInfo_ == null)
				{
					FriendBaseInfo = new FriendBaseInfo();
				}
				input.ReadMessage(FriendBaseInfo);
				break;
			}
		}
	}
}
