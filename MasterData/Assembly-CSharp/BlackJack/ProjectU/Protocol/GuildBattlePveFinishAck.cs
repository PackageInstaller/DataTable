using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattlePveFinishAck : IMessage<GuildBattlePveFinishAck>, IMessage, IEquatable<GuildBattlePveFinishAck>, IDeepCloneable<GuildBattlePveFinishAck>
{
	private static readonly MessageParser<GuildBattlePveFinishAck> _parser = new MessageParser<GuildBattlePveFinishAck>(() => new GuildBattlePveFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LibraryIdFieldNumber = 2;

	private int LibraryId_;

	public const int LevelGroupIdFieldNumber = 3;

	private int LevelGroupId_;

	public const int TeamIdxFieldNumber = 4;

	private int TeamIdx_;

	public const int TeamCharIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_TeamCharIdList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> TeamCharIdList_ = new RepeatedField<int>();

	public const int AchievementIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int CompletedRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int ScoreFieldNumber = 8;

	private int Score_;

	public const int IsWinFieldNumber = 9;

	private bool IsWin_;

	public const int IsUseTeamFieldNumber = 10;

	private bool IsUseTeam_;

	public const int AddSweepStorageCountFieldNumber = 11;

	private int AddSweepStorageCount_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattlePveFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(27);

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
	public int LibraryId
	{
		get
		{
			return LibraryId_;
		}
		set
		{
			LibraryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelGroupId
	{
		get
		{
			return LevelGroupId_;
		}
		set
		{
			LevelGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamIdx
	{
		get
		{
			return TeamIdx_;
		}
		set
		{
			TeamIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TeamCharIdList => TeamCharIdList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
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
	public bool IsUseTeam
	{
		get
		{
			return IsUseTeam_;
		}
		set
		{
			IsUseTeam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddSweepStorageCount
	{
		get
		{
			return AddSweepStorageCount_;
		}
		set
		{
			AddSweepStorageCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattlePveFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattlePveFinishAck(GuildBattlePveFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LibraryId_ = _1.LibraryId_;
		LevelGroupId_ = _1.LevelGroupId_;
		TeamIdx_ = _1.TeamIdx_;
		TeamCharIdList_ = _1.TeamCharIdList_.Clone();
		AchievementIds_ = _1.AchievementIds_.Clone();
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		Score_ = _1.Score_;
		IsWin_ = _1.IsWin_;
		IsUseTeam_ = _1.IsUseTeam_;
		AddSweepStorageCount_ = _1.AddSweepStorageCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveFinishAck Clone()
	{
		return new GuildBattlePveFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattlePveFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveFinishAck _1)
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
		if (LibraryId != _1.LibraryId)
		{
			return false;
		}
		if (LevelGroupId != _1.LevelGroupId)
		{
			return false;
		}
		if (TeamIdx != _1.TeamIdx)
		{
			return false;
		}
		if (!TeamCharIdList_.Equals(_1.TeamCharIdList_))
		{
			return false;
		}
		if (!AchievementIds_.Equals(_1.AchievementIds_))
		{
			return false;
		}
		if (!CompletedRewards_.Equals(_1.CompletedRewards_))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (IsUseTeam != _1.IsUseTeam)
		{
			return false;
		}
		if (AddSweepStorageCount != _1.AddSweepStorageCount)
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
		if (LibraryId != 0)
		{
			num ^= LibraryId.GetHashCode();
		}
		if (LevelGroupId != 0)
		{
			num ^= LevelGroupId.GetHashCode();
		}
		if (TeamIdx != 0)
		{
			num ^= TeamIdx.GetHashCode();
		}
		num ^= TeamCharIdList_.GetHashCode();
		num ^= AchievementIds_.GetHashCode();
		num ^= CompletedRewards_.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (IsUseTeam)
		{
			num ^= IsUseTeam.GetHashCode();
		}
		if (AddSweepStorageCount != 0)
		{
			num ^= AddSweepStorageCount.GetHashCode();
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
		if (LibraryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelGroupId);
		}
		if (TeamIdx != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TeamIdx);
		}
		TeamCharIdList_.WriteTo(_1, _repeated_TeamCharIdList_codec);
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		if (Score != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Score);
		}
		if (IsWin)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsWin);
		}
		if (IsUseTeam)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(IsUseTeam);
		}
		if (AddSweepStorageCount != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(AddSweepStorageCount);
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
		if (LibraryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroupId);
		}
		if (TeamIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIdx);
		}
		num += TeamCharIdList_.CalculateSize(_repeated_TeamCharIdList_codec);
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (IsWin)
		{
			num += 2;
		}
		if (IsUseTeam)
		{
			num += 2;
		}
		if (AddSweepStorageCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddSweepStorageCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattlePveFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.LibraryId != 0)
			{
				LibraryId = _1.LibraryId;
			}
			if (_1.LevelGroupId != 0)
			{
				LevelGroupId = _1.LevelGroupId;
			}
			if (_1.TeamIdx != 0)
			{
				TeamIdx = _1.TeamIdx;
			}
			TeamCharIdList_.Add(_1.TeamCharIdList_);
			AchievementIds_.Add(_1.AchievementIds_);
			CompletedRewards_.Add(_1.CompletedRewards_);
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			if (_1.IsUseTeam)
			{
				IsUseTeam = _1.IsUseTeam;
			}
			if (_1.AddSweepStorageCount != 0)
			{
				AddSweepStorageCount = _1.AddSweepStorageCount;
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
			case 16u:
				LibraryId = _1.ReadInt32();
				break;
			case 24u:
				LevelGroupId = _1.ReadInt32();
				break;
			case 32u:
				TeamIdx = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				TeamCharIdList_.AddEntriesFrom(_1, _repeated_TeamCharIdList_codec);
				break;
			case 48u:
			case 50u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 58u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			case 64u:
				Score = _1.ReadInt32();
				break;
			case 72u:
				IsWin = _1.ReadBool();
				break;
			case 80u:
				IsUseTeam = _1.ReadBool();
				break;
			case 88u:
				AddSweepStorageCount = _1.ReadInt32();
				break;
			}
		}
	}
}
