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
	public FaBaoChallengeBattleFinishAck(FaBaoChallengeBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelDifficulty_ = _1.LevelDifficulty_;
		LevelNumber_ = _1.LevelNumber_;
		IsWin_ = _1.IsWin_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoChallengeBattleFinishAck Clone()
	{
		return new FaBaoChallengeBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FaBaoChallengeBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoChallengeBattleFinishAck _1)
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
		if (LevelDifficulty != _1.LevelDifficulty)
		{
			return false;
		}
		if (LevelNumber != _1.LevelNumber)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (!AchievementIds_.Equals(_1.AchievementIds_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (LevelDifficulty != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelDifficulty);
		}
		if (LevelNumber != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelNumber);
		}
		if (IsWin)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsWin);
		}
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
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
	public void MergeFrom(FaBaoChallengeBattleFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.LevelDifficulty != 0)
			{
				LevelDifficulty = _1.LevelDifficulty;
			}
			if (_1.LevelNumber != 0)
			{
				LevelNumber = _1.LevelNumber;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			AchievementIds_.Add(_1.AchievementIds_);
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
			case 16u:
				LevelDifficulty = _1.ReadInt32();
				break;
			case 24u:
				LevelNumber = _1.ReadInt32();
				break;
			case 32u:
				IsWin = _1.ReadBool();
				break;
			case 40u:
			case 42u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			}
		}
	}
}
