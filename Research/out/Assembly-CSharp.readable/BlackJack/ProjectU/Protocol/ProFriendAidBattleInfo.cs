using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFriendAidBattleInfo : IMessage<ProFriendAidBattleInfo>, IMessage, IEquatable<ProFriendAidBattleInfo>, IDeepCloneable<ProFriendAidBattleInfo>
{
	private static readonly MessageParser<ProFriendAidBattleInfo> _parser = new MessageParser<ProFriendAidBattleInfo>(() => new ProFriendAidBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int UserNameFieldNumber = 2;

	private string UserName_ = "";

	public const int IsFriendFieldNumber = 3;

	private bool IsFriend_;

	public const int CharInfoFieldNumber = 4;

	private ProCharInstanceInfo CharInfo_;

	public const int IsConfirmFieldNumber = 5;

	private bool IsConfirm_;

	public const int HeadIconFieldNumber = 6;

	private long HeadIcon_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFriendAidBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(74);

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
	public ProCharInstanceInfo CharInfo
	{
		get
		{
			return CharInfo_;
		}
		set
		{
			CharInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsConfirm
	{
		get
		{
			return IsConfirm_;
		}
		set
		{
			IsConfirm_ = value;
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
	public ProFriendAidBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFriendAidBattleInfo(ProFriendAidBattleInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		UserName_ = p1.UserName_;
		IsFriend_ = p1.IsFriend_;
		CharInfo_ = ((p1.CharInfo_ != null) ? p1.CharInfo_.Clone() : null);
		IsConfirm_ = p1.IsConfirm_;
		HeadIcon_ = p1.HeadIcon_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFriendAidBattleInfo Clone()
	{
		return new ProFriendAidBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFriendAidBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFriendAidBattleInfo p1)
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
		if (!object.Equals(CharInfo, p1.CharInfo))
		{
			return false;
		}
		if (IsConfirm != p1.IsConfirm)
		{
			return false;
		}
		if (HeadIcon != p1.HeadIcon)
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
		if (CharInfo_ != null)
		{
			num ^= CharInfo.GetHashCode();
		}
		if (IsConfirm)
		{
			num ^= IsConfirm.GetHashCode();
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
		if (CharInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CharInfo);
		}
		if (IsConfirm)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsConfirm);
		}
		if (HeadIcon != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(HeadIcon);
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
		if (CharInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInfo);
		}
		if (IsConfirm)
		{
			num += 2;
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
	public void MergeFrom(ProFriendAidBattleInfo p1)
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
		if (p1.CharInfo_ != null)
		{
			if (CharInfo_ == null)
			{
				CharInfo_ = new ProCharInstanceInfo();
			}
			CharInfo.MergeFrom(p1.CharInfo);
		}
		if (p1.IsConfirm)
		{
			IsConfirm = p1.IsConfirm;
		}
		if (p1.HeadIcon != 0L)
		{
			HeadIcon = p1.HeadIcon;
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
			case 34u:
				if (CharInfo_ == null)
				{
					CharInfo_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(CharInfo_);
				break;
			case 40u:
				IsConfirm = p1.ReadBool();
				break;
			case 48u:
				HeadIcon = p1.ReadInt64();
				break;
			}
		}
	}
}
