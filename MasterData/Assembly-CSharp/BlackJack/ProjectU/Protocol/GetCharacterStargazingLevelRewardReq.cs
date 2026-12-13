using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetCharacterStargazingLevelRewardReq : IMessage<GetCharacterStargazingLevelRewardReq>, IMessage, IEquatable<GetCharacterStargazingLevelRewardReq>, IDeepCloneable<GetCharacterStargazingLevelRewardReq>
{
	private static readonly MessageParser<GetCharacterStargazingLevelRewardReq> _parser = new MessageParser<GetCharacterStargazingLevelRewardReq>(() => new GetCharacterStargazingLevelRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int RewardLevelFieldNumber = 2;

	private int RewardLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<GetCharacterStargazingLevelRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int RewardLevel
	{
		get
		{
			return RewardLevel_;
		}
		set
		{
			RewardLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetCharacterStargazingLevelRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GetCharacterStargazingLevelRewardReq(GetCharacterStargazingLevelRewardReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		RewardLevel_ = _1.RewardLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetCharacterStargazingLevelRewardReq Clone()
	{
		return new GetCharacterStargazingLevelRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetCharacterStargazingLevelRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetCharacterStargazingLevelRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (RewardLevel != _1.RewardLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (RewardLevel != 0)
		{
			num ^= RewardLevel.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (RewardLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardLevel);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (RewardLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetCharacterStargazingLevelRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.RewardLevel != 0)
			{
				RewardLevel = _1.RewardLevel;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				RewardLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
