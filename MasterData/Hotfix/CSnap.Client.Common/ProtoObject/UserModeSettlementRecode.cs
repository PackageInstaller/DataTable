using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserModeSettlementRecode : IMessage<UserModeSettlementRecode>, IMessage, IEquatable<UserModeSettlementRecode>, IDeepCloneable<UserModeSettlementRecode>
{
	private static readonly MessageParser<UserModeSettlementRecode> _parser = new MessageParser<UserModeSettlementRecode>(() => new UserModeSettlementRecode());

	private UnknownFieldSet _unknownFields;

	public const int LobbyModeIdFieldNumber = 1;

	private int lobbyModeId_;

	public const int WinningStreakFieldNumber = 2;

	private int winningStreak_;

	public const int LosingStreakFieldNumber = 3;

	private int losingStreak_;

	public const int PassGuideFieldNumber = 6;

	private bool passGuide_;

	public const int ExperiencesNumFieldNumber = 7;

	private int experiencesNum_;

	public const int WinningCountFieldNumber = 8;

	private int winningCount_;

	public const int TotalCountFieldNumber = 9;

	private int totalCount_;

	[DebuggerNonUserCode]
	public static MessageParser<UserModeSettlementRecode> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LobbyModeId
	{
		get
		{
			return lobbyModeId_;
		}
		set
		{
			lobbyModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinningStreak
	{
		get
		{
			return winningStreak_;
		}
		set
		{
			winningStreak_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LosingStreak
	{
		get
		{
			return losingStreak_;
		}
		set
		{
			losingStreak_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PassGuide
	{
		get
		{
			return passGuide_;
		}
		set
		{
			passGuide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExperiencesNum
	{
		get
		{
			return experiencesNum_;
		}
		set
		{
			experiencesNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinningCount
	{
		get
		{
			return winningCount_;
		}
		set
		{
			winningCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserModeSettlementRecode()
	{
	}

	[DebuggerNonUserCode]
	public UserModeSettlementRecode(UserModeSettlementRecode other)
		: this()
	{
		lobbyModeId_ = other.lobbyModeId_;
		winningStreak_ = other.winningStreak_;
		losingStreak_ = other.losingStreak_;
		passGuide_ = other.passGuide_;
		experiencesNum_ = other.experiencesNum_;
		winningCount_ = other.winningCount_;
		totalCount_ = other.totalCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserModeSettlementRecode Clone()
	{
		return new UserModeSettlementRecode(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserModeSettlementRecode);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserModeSettlementRecode other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (WinningStreak != other.WinningStreak)
		{
			return false;
		}
		if (LosingStreak != other.LosingStreak)
		{
			return false;
		}
		if (PassGuide != other.PassGuide)
		{
			return false;
		}
		if (ExperiencesNum != other.ExperiencesNum)
		{
			return false;
		}
		if (WinningCount != other.WinningCount)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (WinningStreak != 0)
		{
			num ^= WinningStreak.GetHashCode();
		}
		if (LosingStreak != 0)
		{
			num ^= LosingStreak.GetHashCode();
		}
		if (PassGuide)
		{
			num ^= PassGuide.GetHashCode();
		}
		if (ExperiencesNum != 0)
		{
			num ^= ExperiencesNum.GetHashCode();
		}
		if (WinningCount != 0)
		{
			num ^= WinningCount.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(LobbyModeId);
		}
		if (WinningStreak != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(WinningStreak);
		}
		if (LosingStreak != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(LosingStreak);
		}
		if (PassGuide)
		{
			output.WriteRawTag(48);
			output.WriteBool(PassGuide);
		}
		if (ExperiencesNum != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(ExperiencesNum);
		}
		if (WinningCount != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(WinningCount);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag(72);
			output.WriteInt32(TotalCount);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (WinningStreak != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinningStreak);
		}
		if (LosingStreak != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LosingStreak);
		}
		if (PassGuide)
		{
			num += 2;
		}
		if (ExperiencesNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExperiencesNum);
		}
		if (WinningCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinningCount);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserModeSettlementRecode other)
	{
		if (other != null)
		{
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.WinningStreak != 0)
			{
				WinningStreak = other.WinningStreak;
			}
			if (other.LosingStreak != 0)
			{
				LosingStreak = other.LosingStreak;
			}
			if (other.PassGuide)
			{
				PassGuide = other.PassGuide;
			}
			if (other.ExperiencesNum != 0)
			{
				ExperiencesNum = other.ExperiencesNum;
			}
			if (other.WinningCount != 0)
			{
				WinningCount = other.WinningCount;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				LobbyModeId = input.ReadInt32();
				break;
			case 16u:
				WinningStreak = input.ReadInt32();
				break;
			case 24u:
				LosingStreak = input.ReadInt32();
				break;
			case 48u:
				PassGuide = input.ReadBool();
				break;
			case 56u:
				ExperiencesNum = input.ReadInt32();
				break;
			case 64u:
				WinningCount = input.ReadInt32();
				break;
			case 72u:
				TotalCount = input.ReadInt32();
				break;
			}
		}
	}
}
