using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFriendAidCharSimpleInfo : IMessage<ProFriendAidCharSimpleInfo>, IMessage, IEquatable<ProFriendAidCharSimpleInfo>, IDeepCloneable<ProFriendAidCharSimpleInfo>
{
	private static readonly MessageParser<ProFriendAidCharSimpleInfo> _parser = new MessageParser<ProFriendAidCharSimpleInfo>(() => new ProFriendAidCharSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int UserNameFieldNumber = 2;

	private string UserName_ = "";

	public const int IsFriendFieldNumber = 3;

	private bool IsFriend_;

	public const int LogoutTimeFieldNumber = 4;

	private long LogoutTime_;

	public const int CharSimpleInfoFieldNumber = 5;

	private ProCharSimpleInfo CharSimpleInfo_;

	public const int OnlineFieldNumber = 6;

	private bool Online_;

	public const int EquipTitleIdFieldNumber = 7;

	private int EquipTitleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFriendAidCharSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(56);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string UserName
	{
		get
		{
			return UserName_;
		}
		set
		{
			UserName_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public long LogoutTime
	{
		get
		{
			return LogoutTime_;
		}
		set
		{
			LogoutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharSimpleInfo CharSimpleInfo
	{
		get
		{
			return CharSimpleInfo_;
		}
		set
		{
			CharSimpleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Online
	{
		get
		{
			return Online_;
		}
		set
		{
			Online_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipTitleId
	{
		get
		{
			return EquipTitleId_;
		}
		set
		{
			EquipTitleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFriendAidCharSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFriendAidCharSimpleInfo(ProFriendAidCharSimpleInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		UserName_ = _1.UserName_;
		IsFriend_ = _1.IsFriend_;
		LogoutTime_ = _1.LogoutTime_;
		CharSimpleInfo_ = ((_1.CharSimpleInfo_ != null) ? _1.CharSimpleInfo_.Clone() : null);
		Online_ = _1.Online_;
		EquipTitleId_ = _1.EquipTitleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFriendAidCharSimpleInfo Clone()
	{
		return new ProFriendAidCharSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFriendAidCharSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFriendAidCharSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (UserName != _1.UserName)
		{
			return false;
		}
		if (IsFriend != _1.IsFriend)
		{
			return false;
		}
		if (LogoutTime != _1.LogoutTime)
		{
			return false;
		}
		if (!object.Equals(CharSimpleInfo, _1.CharSimpleInfo))
		{
			return false;
		}
		if (Online != _1.Online)
		{
			return false;
		}
		if (EquipTitleId != _1.EquipTitleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (IsFriend)
		{
			num ^= IsFriend.GetHashCode();
		}
		if (LogoutTime != 0L)
		{
			num ^= LogoutTime.GetHashCode();
		}
		if (CharSimpleInfo_ != null)
		{
			num ^= CharSimpleInfo.GetHashCode();
		}
		if (Online)
		{
			num ^= Online.GetHashCode();
		}
		if (EquipTitleId != 0)
		{
			num ^= EquipTitleId.GetHashCode();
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
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (UserName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserName);
		}
		if (IsFriend)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsFriend);
		}
		if (LogoutTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(LogoutTime);
		}
		if (CharSimpleInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(CharSimpleInfo);
		}
		if (Online)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(Online);
		}
		if (EquipTitleId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EquipTitleId);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (IsFriend)
		{
			num += 2;
		}
		if (LogoutTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LogoutTime);
		}
		if (CharSimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharSimpleInfo);
		}
		if (Online)
		{
			num += 2;
		}
		if (EquipTitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTitleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFriendAidCharSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.UserName.Length != 0)
		{
			UserName = _1.UserName;
		}
		if (_1.IsFriend)
		{
			IsFriend = _1.IsFriend;
		}
		if (_1.LogoutTime != 0L)
		{
			LogoutTime = _1.LogoutTime;
		}
		if (_1.CharSimpleInfo_ != null)
		{
			if (CharSimpleInfo_ == null)
			{
				CharSimpleInfo_ = new ProCharSimpleInfo();
			}
			CharSimpleInfo.MergeFrom(_1.CharSimpleInfo);
		}
		if (_1.Online)
		{
			Online = _1.Online;
		}
		if (_1.EquipTitleId != 0)
		{
			EquipTitleId = _1.EquipTitleId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 18u:
				UserName = _1.ReadString();
				break;
			case 24u:
				IsFriend = _1.ReadBool();
				break;
			case 32u:
				LogoutTime = _1.ReadInt64();
				break;
			case 42u:
				if (CharSimpleInfo_ == null)
				{
					CharSimpleInfo_ = new ProCharSimpleInfo();
				}
				_1.ReadMessage(CharSimpleInfo_);
				break;
			case 48u:
				Online = _1.ReadBool();
				break;
			case 56u:
				EquipTitleId = _1.ReadInt32();
				break;
			}
		}
	}
}
