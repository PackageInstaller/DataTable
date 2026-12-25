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
	public FriendGetSocialRelationAck(FriendGetSocialRelationAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Flag_ = p1.Flag_;
		UserSocialRelationInfo_ = ((p1.UserSocialRelationInfo_ != null) ? p1.UserSocialRelationInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendGetSocialRelationAck Clone()
	{
		return new FriendGetSocialRelationAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendGetSocialRelationAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendGetSocialRelationAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (Flag != p1.Flag)
		{
			return false;
		}
		if (!object.Equals(UserSocialRelationInfo, p1.UserSocialRelationInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Flag != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Flag);
		}
		if (UserSocialRelationInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(UserSocialRelationInfo);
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
	public void MergeFrom(FriendGetSocialRelationAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Flag != 0)
		{
			Flag = p1.Flag;
		}
		if (p1.UserSocialRelationInfo_ != null)
		{
			if (UserSocialRelationInfo_ == null)
			{
				UserSocialRelationInfo_ = new ProUserSocialRelationInfo();
			}
			UserSocialRelationInfo.MergeFrom(p1.UserSocialRelationInfo);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				Flag = p1.ReadInt32();
				break;
			case 26u:
				if (UserSocialRelationInfo_ == null)
				{
					UserSocialRelationInfo_ = new ProUserSocialRelationInfo();
				}
				p1.ReadMessage(UserSocialRelationInfo_);
				break;
			}
		}
	}
}
