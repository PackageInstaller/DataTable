using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidSelectCharacterAck : IMessage<FriendAidSelectCharacterAck>, IMessage, IEquatable<FriendAidSelectCharacterAck>, IDeepCloneable<FriendAidSelectCharacterAck>
{
	private static readonly MessageParser<FriendAidSelectCharacterAck> _parser = new MessageParser<FriendAidSelectCharacterAck>(() => new FriendAidSelectCharacterAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int UserNameFieldNumber = 3;

	private string UserName_ = "";

	public const int IsFriendFieldNumber = 4;

	private bool IsFriend_;

	public const int CharIdFieldNumber = 5;

	private int CharId_;

	public const int CharInstanceInfoFieldNumber = 6;

	private ProCharInstanceInfo CharInstanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidSelectCharacterAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(61);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public ProCharInstanceInfo CharInstanceInfo
	{
		get
		{
			return CharInstanceInfo_;
		}
		set
		{
			CharInstanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendAidSelectCharacterAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidSelectCharacterAck(FriendAidSelectCharacterAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_;
		UserName_ = _1.UserName_;
		IsFriend_ = _1.IsFriend_;
		CharId_ = _1.CharId_;
		CharInstanceInfo_ = ((_1.CharInstanceInfo_ != null) ? _1.CharInstanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidSelectCharacterAck Clone()
	{
		return new FriendAidSelectCharacterAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAidSelectCharacterAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidSelectCharacterAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (!object.Equals(CharInstanceInfo, _1.CharInstanceInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (CharInstanceInfo_ != null)
		{
			num ^= CharInstanceInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (UserName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(UserName);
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
		if (CharInstanceInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(CharInstanceInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
		if (CharInstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInstanceInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendAidSelectCharacterAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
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
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.CharInstanceInfo_ != null)
		{
			if (CharInstanceInfo_ == null)
			{
				CharInstanceInfo_ = new ProCharInstanceInfo();
			}
			CharInstanceInfo.MergeFrom(_1.CharInstanceInfo);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 26u:
				UserName = _1.ReadString();
				break;
			case 32u:
				IsFriend = _1.ReadBool();
				break;
			case 40u:
				CharId = _1.ReadInt32();
				break;
			case 50u:
				if (CharInstanceInfo_ == null)
				{
					CharInstanceInfo_ = new ProCharInstanceInfo();
				}
				_1.ReadMessage(CharInstanceInfo_);
				break;
			}
		}
	}
}
