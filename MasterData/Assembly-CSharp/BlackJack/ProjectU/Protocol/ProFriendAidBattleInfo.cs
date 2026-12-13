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
	public ProFriendAidBattleInfo(ProFriendAidBattleInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		UserName_ = _1.UserName_;
		IsFriend_ = _1.IsFriend_;
		CharInfo_ = ((_1.CharInfo_ != null) ? _1.CharInfo_.Clone() : null);
		IsConfirm_ = _1.IsConfirm_;
		HeadIcon_ = _1.HeadIcon_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFriendAidBattleInfo Clone()
	{
		return new ProFriendAidBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFriendAidBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFriendAidBattleInfo _1)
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
		if (!object.Equals(CharInfo, _1.CharInfo))
		{
			return false;
		}
		if (IsConfirm != _1.IsConfirm)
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
		if (CharInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CharInfo);
		}
		if (IsConfirm)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsConfirm);
		}
		if (HeadIcon != 0L)
		{
			_1.WriteRawTag(48);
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
	public void MergeFrom(ProFriendAidBattleInfo _1)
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
		if (_1.CharInfo_ != null)
		{
			if (CharInfo_ == null)
			{
				CharInfo_ = new ProCharInstanceInfo();
			}
			CharInfo.MergeFrom(_1.CharInfo);
		}
		if (_1.IsConfirm)
		{
			IsConfirm = _1.IsConfirm;
		}
		if (_1.HeadIcon != 0L)
		{
			HeadIcon = _1.HeadIcon;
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
			case 34u:
				if (CharInfo_ == null)
				{
					CharInfo_ = new ProCharInstanceInfo();
				}
				_1.ReadMessage(CharInfo_);
				break;
			case 40u:
				IsConfirm = _1.ReadBool();
				break;
			case 48u:
				HeadIcon = _1.ReadInt64();
				break;
			}
		}
	}
}
