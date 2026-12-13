using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFriendAidRewardInfo : IMessage<ProFriendAidRewardInfo>, IMessage, IEquatable<ProFriendAidRewardInfo>, IDeepCloneable<ProFriendAidRewardInfo>
{
	private static readonly MessageParser<ProFriendAidRewardInfo> _parser = new MessageParser<ProFriendAidRewardInfo>(() => new ProFriendAidRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int ReputationFieldNumber = 1;

	private int Reputation_;

	public const int FriendUserIdFieldNumber = 2;

	private string FriendUserId_ = "";

	public const int FriendUserNameFieldNumber = 3;

	private string FriendUserName_ = "";

	public const int IsFriendFieldNumber = 4;

	private bool IsFriend_;

	public const int CharIdFieldNumber = 5;

	private int CharId_;

	public const int CharLevelFieldNumber = 6;

	private int CharLevel_;

	public const int HeadIconFieldNumber = 7;

	private long HeadIcon_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFriendAidRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(75);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Reputation
	{
		get
		{
			return Reputation_;
		}
		set
		{
			Reputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FriendUserId
	{
		get
		{
			return FriendUserId_;
		}
		set
		{
			FriendUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FriendUserName
	{
		get
		{
			return FriendUserName_;
		}
		set
		{
			FriendUserName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsFriend
	{
		get
		{
			return IsFriend_;
		}
		set
		{
			IsFriend_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharLevel
	{
		get
		{
			return CharLevel_;
		}
		set
		{
			CharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long HeadIcon
	{
		get
		{
			return HeadIcon_;
		}
		set
		{
			HeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFriendAidRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFriendAidRewardInfo(ProFriendAidRewardInfo _1)
		: this()
	{
		Reputation_ = _1.Reputation_;
		FriendUserId_ = _1.FriendUserId_;
		FriendUserName_ = _1.FriendUserName_;
		IsFriend_ = _1.IsFriend_;
		CharId_ = _1.CharId_;
		CharLevel_ = _1.CharLevel_;
		HeadIcon_ = _1.HeadIcon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFriendAidRewardInfo Clone()
	{
		return new ProFriendAidRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFriendAidRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFriendAidRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Reputation != _1.Reputation)
		{
			return false;
		}
		if (FriendUserId != _1.FriendUserId)
		{
			return false;
		}
		if (FriendUserName != _1.FriendUserName)
		{
			return false;
		}
		if (IsFriend != _1.IsFriend)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (CharLevel != _1.CharLevel)
		{
			return false;
		}
		if (HeadIcon != _1.HeadIcon)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Reputation != 0)
		{
			num ^= Reputation.GetHashCode();
		}
		if (FriendUserId.Length != 0)
		{
			num ^= FriendUserId.GetHashCode();
		}
		if (FriendUserName.Length != 0)
		{
			num ^= FriendUserName.GetHashCode();
		}
		if (IsFriend)
		{
			num ^= IsFriend.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (CharLevel != 0)
		{
			num ^= CharLevel.GetHashCode();
		}
		if (HeadIcon != 0L)
		{
			num ^= HeadIcon.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Reputation != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Reputation);
		}
		if (FriendUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(FriendUserId);
		}
		if (FriendUserName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(FriendUserName);
		}
		if (IsFriend)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsFriend);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharId);
		}
		if (CharLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharLevel);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(HeadIcon);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Reputation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reputation);
		}
		if (FriendUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FriendUserId);
		}
		if (FriendUserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FriendUserName);
		}
		if (IsFriend)
		{
			num += 2;
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (CharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharLevel);
		}
		if (HeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HeadIcon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFriendAidRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Reputation != 0)
			{
				Reputation = _1.Reputation;
			}
			if (_1.FriendUserId.Length != 0)
			{
				FriendUserId = _1.FriendUserId;
			}
			if (_1.FriendUserName.Length != 0)
			{
				FriendUserName = _1.FriendUserName;
			}
			if (_1.IsFriend)
			{
				IsFriend = _1.IsFriend;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.CharLevel != 0)
			{
				CharLevel = _1.CharLevel;
			}
			if (_1.HeadIcon != 0L)
			{
				HeadIcon = _1.HeadIcon;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Reputation = _1.ReadInt32();
				break;
			case 18u:
				FriendUserId = _1.ReadString();
				break;
			case 26u:
				FriendUserName = _1.ReadString();
				break;
			case 32u:
				IsFriend = _1.ReadBool();
				break;
			case 40u:
				CharId = _1.ReadInt32();
				break;
			case 48u:
				CharLevel = _1.ReadInt32();
				break;
			case 56u:
				HeadIcon = _1.ReadInt64();
				break;
			}
		}
	}
}
