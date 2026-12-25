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
	public ProFriendAidCharSimpleInfo(ProFriendAidCharSimpleInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		UserName_ = p1.UserName_;
		IsFriend_ = p1.IsFriend_;
		LogoutTime_ = p1.LogoutTime_;
		CharSimpleInfo_ = ((p1.CharSimpleInfo_ != null) ? p1.CharSimpleInfo_.Clone() : null);
		Online_ = p1.Online_;
		EquipTitleId_ = p1.EquipTitleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFriendAidCharSimpleInfo Clone()
	{
		return new ProFriendAidCharSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFriendAidCharSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFriendAidCharSimpleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (UserName != p1.UserName)
		{
			return false;
		}
		if (IsFriend != p1.IsFriend)
		{
			return false;
		}
		if (LogoutTime != p1.LogoutTime)
		{
			return false;
		}
		if (!object.Equals(CharSimpleInfo, p1.CharSimpleInfo))
		{
			return false;
		}
		if (Online != p1.Online)
		{
			return false;
		}
		if (EquipTitleId != p1.EquipTitleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (UserName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserName);
		}
		if (IsFriend)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsFriend);
		}
		if (LogoutTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(LogoutTime);
		}
		if (CharSimpleInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CharSimpleInfo);
		}
		if (Online)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(Online);
		}
		if (EquipTitleId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EquipTitleId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProFriendAidCharSimpleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.UserName.Length != 0)
		{
			UserName = p1.UserName;
		}
		if (p1.IsFriend)
		{
			IsFriend = p1.IsFriend;
		}
		if (p1.LogoutTime != 0L)
		{
			LogoutTime = p1.LogoutTime;
		}
		if (p1.CharSimpleInfo_ != null)
		{
			if (CharSimpleInfo_ == null)
			{
				CharSimpleInfo_ = new ProCharSimpleInfo();
			}
			CharSimpleInfo.MergeFrom(p1.CharSimpleInfo);
		}
		if (p1.Online)
		{
			Online = p1.Online;
		}
		if (p1.EquipTitleId != 0)
		{
			EquipTitleId = p1.EquipTitleId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				UserId = p1.ReadString();
				break;
			case 18u:
				UserName = p1.ReadString();
				break;
			case 24u:
				IsFriend = p1.ReadBool();
				break;
			case 32u:
				LogoutTime = p1.ReadInt64();
				break;
			case 42u:
				if (CharSimpleInfo_ == null)
				{
					CharSimpleInfo_ = new ProCharSimpleInfo();
				}
				p1.ReadMessage(CharSimpleInfo_);
				break;
			case 48u:
				Online = p1.ReadBool();
				break;
			case 56u:
				EquipTitleId = p1.ReadInt32();
				break;
			}
		}
	}
}
