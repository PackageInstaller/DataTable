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
	public GetCharacterStargazingLevelRewardReq(GetCharacterStargazingLevelRewardReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		RewardLevel_ = p1.RewardLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetCharacterStargazingLevelRewardReq Clone()
	{
		return new GetCharacterStargazingLevelRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetCharacterStargazingLevelRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetCharacterStargazingLevelRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (RewardLevel != p1.RewardLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (RewardLevel != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardLevel);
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
	public void MergeFrom(GetCharacterStargazingLevelRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.RewardLevel != 0)
			{
				RewardLevel = p1.RewardLevel;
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
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 16u:
				RewardLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
