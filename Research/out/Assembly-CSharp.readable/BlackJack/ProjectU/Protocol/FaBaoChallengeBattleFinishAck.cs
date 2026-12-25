using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoChallengeBattleFinishAck : IMessage<FaBaoChallengeBattleFinishAck>, IMessage, IEquatable<FaBaoChallengeBattleFinishAck>, IDeepCloneable<FaBaoChallengeBattleFinishAck>
{
	private static readonly MessageParser<FaBaoChallengeBattleFinishAck> _parser = new MessageParser<FaBaoChallengeBattleFinishAck>(() => new FaBaoChallengeBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelDifficultyFieldNumber = 2;

	private int LevelDifficulty_;

	public const int LevelNumberFieldNumber = 3;

	private int LevelNumber_;

	public const int IsWinFieldNumber = 4;

	private bool IsWin_;

	public const int AchievementIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoChallengeBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoChallengeReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int LevelDifficulty
	{
		get
		{
			return LevelDifficulty_;
		}
		set
		{
			LevelDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelNumber
	{
		get
		{
			return LevelNumber_;
		}
		set
		{
			LevelNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleFinishAck(FaBaoChallengeBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelDifficulty_ = p1.LevelDifficulty_;
		LevelNumber_ = p1.LevelNumber_;
		IsWin_ = p1.IsWin_;
		AchievementIds_ = p1.AchievementIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleFinishAck Clone()
	{
		return new FaBaoChallengeBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoChallengeBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoChallengeBattleFinishAck p1)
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
		if (LevelDifficulty != p1.LevelDifficulty)
		{
			return false;
		}
		if (LevelNumber != p1.LevelNumber)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (!AchievementIds_.Equals(p1.AchievementIds_))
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
		if (LevelDifficulty != 0)
		{
			num ^= LevelDifficulty.GetHashCode();
		}
		if (LevelNumber != 0)
		{
			num ^= LevelNumber.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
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
		if (LevelDifficulty != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelNumber);
		}
		if (IsWin)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsWin);
		}
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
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
		if (LevelDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelNumber);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoChallengeBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.LevelDifficulty != 0)
			{
				LevelDifficulty = p1.LevelDifficulty;
			}
			if (p1.LevelNumber != 0)
			{
				LevelNumber = p1.LevelNumber;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			AchievementIds_.Add(p1.AchievementIds_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				LevelDifficulty = p1.ReadInt32();
				break;
			case 24u:
				LevelNumber = p1.ReadInt32();
				break;
			case 32u:
				IsWin = p1.ReadBool();
				break;
			case 40u:
			case 42u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			}
		}
	}
}
