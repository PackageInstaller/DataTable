using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserHead : IMessage<UserHead>, IMessage, IEquatable<UserHead>, IDeepCloneable<UserHead>
{
	private static readonly MessageParser<UserHead> _parser = new MessageParser<UserHead>(() => new UserHead());

	private UnknownFieldSet _unknownFields;

	public const int HeadIdFieldNumber = 1;

	private int headId_;

	public const int FrameIdFieldNumber = 2;

	private int frameId_;

	public const int ChatBubbleIdFieldNumber = 3;

	private int chatBubbleId_;

	public const int ProfileCardIdFieldNumber = 4;

	private int profileCardId_;

	public const int HonorificIdFieldNumber = 5;

	private int honorificId_;

	public const int LoadingBorderIdFieldNumber = 6;

	private int loadingBorderId_;

	public const int NameplateIdFieldNumber = 7;

	private int nameplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserHead> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HeadId
	{
		get
		{
			return headId_;
		}
		set
		{
			headId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FrameId
	{
		get
		{
			return frameId_;
		}
		set
		{
			frameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChatBubbleId
	{
		get
		{
			return chatBubbleId_;
		}
		set
		{
			chatBubbleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProfileCardId
	{
		get
		{
			return profileCardId_;
		}
		set
		{
			profileCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HonorificId
	{
		get
		{
			return honorificId_;
		}
		set
		{
			honorificId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoadingBorderId
	{
		get
		{
			return loadingBorderId_;
		}
		set
		{
			loadingBorderId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NameplateId
	{
		get
		{
			return nameplateId_;
		}
		set
		{
			nameplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserHead()
	{
	}

	[DebuggerNonUserCode]
	public UserHead(UserHead other)
		: this()
	{
		headId_ = other.headId_;
		frameId_ = other.frameId_;
		chatBubbleId_ = other.chatBubbleId_;
		profileCardId_ = other.profileCardId_;
		honorificId_ = other.honorificId_;
		loadingBorderId_ = other.loadingBorderId_;
		nameplateId_ = other.nameplateId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserHead Clone()
	{
		return new UserHead(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserHead);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserHead other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HeadId != other.HeadId)
		{
			return false;
		}
		if (FrameId != other.FrameId)
		{
			return false;
		}
		if (ChatBubbleId != other.ChatBubbleId)
		{
			return false;
		}
		if (ProfileCardId != other.ProfileCardId)
		{
			return false;
		}
		if (HonorificId != other.HonorificId)
		{
			return false;
		}
		if (LoadingBorderId != other.LoadingBorderId)
		{
			return false;
		}
		if (NameplateId != other.NameplateId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HeadId != 0)
		{
			num ^= HeadId.GetHashCode();
		}
		if (FrameId != 0)
		{
			num ^= FrameId.GetHashCode();
		}
		if (ChatBubbleId != 0)
		{
			num ^= ChatBubbleId.GetHashCode();
		}
		if (ProfileCardId != 0)
		{
			num ^= ProfileCardId.GetHashCode();
		}
		if (HonorificId != 0)
		{
			num ^= HonorificId.GetHashCode();
		}
		if (LoadingBorderId != 0)
		{
			num ^= LoadingBorderId.GetHashCode();
		}
		if (NameplateId != 0)
		{
			num ^= NameplateId.GetHashCode();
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
		if (HeadId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(HeadId);
		}
		if (FrameId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(FrameId);
		}
		if (ChatBubbleId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ChatBubbleId);
		}
		if (ProfileCardId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ProfileCardId);
		}
		if (HonorificId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(HonorificId);
		}
		if (LoadingBorderId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(LoadingBorderId);
		}
		if (NameplateId != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(NameplateId);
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
		if (HeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadId);
		}
		if (FrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameId);
		}
		if (ChatBubbleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatBubbleId);
		}
		if (ProfileCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProfileCardId);
		}
		if (HonorificId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HonorificId);
		}
		if (LoadingBorderId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadingBorderId);
		}
		if (NameplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NameplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserHead other)
	{
		if (other != null)
		{
			if (other.HeadId != 0)
			{
				HeadId = other.HeadId;
			}
			if (other.FrameId != 0)
			{
				FrameId = other.FrameId;
			}
			if (other.ChatBubbleId != 0)
			{
				ChatBubbleId = other.ChatBubbleId;
			}
			if (other.ProfileCardId != 0)
			{
				ProfileCardId = other.ProfileCardId;
			}
			if (other.HonorificId != 0)
			{
				HonorificId = other.HonorificId;
			}
			if (other.LoadingBorderId != 0)
			{
				LoadingBorderId = other.LoadingBorderId;
			}
			if (other.NameplateId != 0)
			{
				NameplateId = other.NameplateId;
			}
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
				HeadId = input.ReadInt32();
				break;
			case 16u:
				FrameId = input.ReadInt32();
				break;
			case 24u:
				ChatBubbleId = input.ReadInt32();
				break;
			case 32u:
				ProfileCardId = input.ReadInt32();
				break;
			case 40u:
				HonorificId = input.ReadInt32();
				break;
			case 48u:
				LoadingBorderId = input.ReadInt32();
				break;
			case 56u:
				NameplateId = input.ReadInt32();
				break;
			}
		}
	}
}
