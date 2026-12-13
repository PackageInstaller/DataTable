using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendGetSocialRelationAck : IMessage<FriendGetSocialRelationAck>, IMessage, IEquatable<FriendGetSocialRelationAck>, IDeepCloneable<FriendGetSocialRelationAck>
{
	private static readonly MessageParser<FriendGetSocialRelationAck> _parser = new MessageParser<FriendGetSocialRelationAck>(() => new FriendGetSocialRelationAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FlagFieldNumber = 2;

	private int Flag_;

	public const int UserSocialRelationInfoFieldNumber = 3;

	private ProUserSocialRelationInfo UserSocialRelationInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendGetSocialRelationAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int Flag
	{
		get
		{
			return Flag_;
		}
		set
		{
			Flag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProUserSocialRelationInfo UserSocialRelationInfo
	{
		get
		{
			return UserSocialRelationInfo_;
		}
		set
		{
			UserSocialRelationInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationAck(FriendGetSocialRelationAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Flag_ = _1.Flag_;
		UserSocialRelationInfo_ = ((_1.UserSocialRelationInfo_ != null) ? _1.UserSocialRelationInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationAck Clone()
	{
		return new FriendGetSocialRelationAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendGetSocialRelationAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendGetSocialRelationAck _1)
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
		if (Flag != _1.Flag)
		{
			return false;
		}
		if (!object.Equals(UserSocialRelationInfo, _1.UserSocialRelationInfo))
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
		if (Flag != 0)
		{
			num ^= Flag.GetHashCode();
		}
		if (UserSocialRelationInfo_ != null)
		{
			num ^= UserSocialRelationInfo.GetHashCode();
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
		if (Flag != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Flag);
		}
		if (UserSocialRelationInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(UserSocialRelationInfo);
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
		if (Flag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Flag);
		}
		if (UserSocialRelationInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSocialRelationInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendGetSocialRelationAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Flag != 0)
		{
			Flag = _1.Flag;
		}
		if (_1.UserSocialRelationInfo_ != null)
		{
			if (UserSocialRelationInfo_ == null)
			{
				UserSocialRelationInfo_ = new ProUserSocialRelationInfo();
			}
			UserSocialRelationInfo.MergeFrom(_1.UserSocialRelationInfo);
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
			case 16u:
				Flag = _1.ReadInt32();
				break;
			case 26u:
				if (UserSocialRelationInfo_ == null)
				{
					UserSocialRelationInfo_ = new ProUserSocialRelationInfo();
				}
				_1.ReadMessage(UserSocialRelationInfo_);
				break;
			}
		}
	}
}
