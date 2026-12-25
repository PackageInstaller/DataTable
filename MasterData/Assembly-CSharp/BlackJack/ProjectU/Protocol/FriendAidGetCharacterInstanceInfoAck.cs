using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidGetCharacterInstanceInfoAck : IMessage<FriendAidGetCharacterInstanceInfoAck>, IMessage, IEquatable<FriendAidGetCharacterInstanceInfoAck>, IDeepCloneable<FriendAidGetCharacterInstanceInfoAck>
{
	private static readonly MessageParser<FriendAidGetCharacterInstanceInfoAck> _parser = new MessageParser<FriendAidGetCharacterInstanceInfoAck>(() => new FriendAidGetCharacterInstanceInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int CharInstanceInfoFieldNumber = 4;

	private ProCharInstanceInfo CharInstanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidGetCharacterInstanceInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(59);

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
	public FriendAidGetCharacterInstanceInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidGetCharacterInstanceInfoAck(FriendAidGetCharacterInstanceInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		CharId_ = p1.CharId_;
		CharInstanceInfo_ = ((p1.CharInstanceInfo_ != null) ? p1.CharInstanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidGetCharacterInstanceInfoAck Clone()
	{
		return new FriendAidGetCharacterInstanceInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FriendAidGetCharacterInstanceInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidGetCharacterInstanceInfoAck p1)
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
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!object.Equals(CharInstanceInfo, p1.CharInstanceInfo))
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
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (CharInstanceInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(CharInstanceInfo);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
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
	public void MergeFrom(FriendAidGetCharacterInstanceInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.CharInstanceInfo_ != null)
		{
			if (CharInstanceInfo_ == null)
			{
				CharInstanceInfo_ = new ProCharInstanceInfo();
			}
			CharInstanceInfo.MergeFrom(p1.CharInstanceInfo);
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
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				CharId = p1.ReadInt32();
				break;
			case 34u:
				if (CharInstanceInfo_ == null)
				{
					CharInstanceInfo_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(CharInstanceInfo_);
				break;
			}
		}
	}
}
