using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidSelectCharacterReq : IMessage<FriendAidSelectCharacterReq>, IMessage, IEquatable<FriendAidSelectCharacterReq>, IDeepCloneable<FriendAidSelectCharacterReq>
{
	private static readonly MessageParser<FriendAidSelectCharacterReq> _parser = new MessageParser<FriendAidSelectCharacterReq>(() => new FriendAidSelectCharacterReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int UserNameFieldNumber = 2;

	private string UserName_ = "";

	public const int IsFriendFieldNumber = 3;

	private bool IsFriend_;

	public const int CharIdFieldNumber = 4;

	private int CharId_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidSelectCharacterReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(60);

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
	public FriendAidSelectCharacterReq()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidSelectCharacterReq(FriendAidSelectCharacterReq p1)
		: this()
	{
		UserId_ = p1.UserId_;
		UserName_ = p1.UserName_;
		IsFriend_ = p1.IsFriend_;
		CharId_ = p1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidSelectCharacterReq Clone()
	{
		return new FriendAidSelectCharacterReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendAidSelectCharacterReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidSelectCharacterReq p1)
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
		if (CharId != p1.CharId)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidSelectCharacterReq p1)
	{
		if (p1 != null)
		{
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
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				CharId = p1.ReadInt32();
				break;
			}
		}
	}
}
