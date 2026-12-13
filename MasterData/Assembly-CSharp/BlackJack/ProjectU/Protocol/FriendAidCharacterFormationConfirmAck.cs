using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FriendAidCharacterFormationConfirmAck : IMessage<FriendAidCharacterFormationConfirmAck>, IMessage, IEquatable<FriendAidCharacterFormationConfirmAck>, IDeepCloneable<FriendAidCharacterFormationConfirmAck>
{
	private static readonly MessageParser<FriendAidCharacterFormationConfirmAck> _parser = new MessageParser<FriendAidCharacterFormationConfirmAck>(() => new FriendAidCharacterFormationConfirmAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendAidCharacterFormationConfirmAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(63);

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
	public FriendAidCharacterFormationConfirmAck()
	{
	}

	[DebuggerNonUserCode]
	public FriendAidCharacterFormationConfirmAck(FriendAidCharacterFormationConfirmAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_;
		CharId_ = _1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendAidCharacterFormationConfirmAck Clone()
	{
		return new FriendAidCharacterFormationConfirmAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FriendAidCharacterFormationConfirmAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendAidCharacterFormationConfirmAck _1)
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
		if (CharId != _1.CharId)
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
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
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
	public void MergeFrom(FriendAidCharacterFormationConfirmAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 24u:
				CharId = _1.ReadInt32();
				break;
			}
		}
	}
}
