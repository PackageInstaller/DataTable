using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleAttackFormationFinishAck : IMessage<GuildBattleAttackFormationFinishAck>, IMessage, IEquatable<GuildBattleAttackFormationFinishAck>, IDeepCloneable<GuildBattleAttackFormationFinishAck>
{
	private static readonly MessageParser<GuildBattleAttackFormationFinishAck> _parser = new MessageParser<GuildBattleAttackFormationFinishAck>(() => new GuildBattleAttackFormationFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TargetGuildIdFieldNumber = 2;

	private ulong TargetGuildId_;

	public const int AttackIdxFieldNumber = 3;

	private int AttackIdx_;

	public const int TeamIdxFieldNumber = 4;

	private int TeamIdx_;

	public const int AchievementIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int CompletedRewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int ScoreFieldNumber = 7;

	private int Score_;

	public const int IsWinFieldNumber = 8;

	private bool IsWin_;

	public const int IsUseTeamFieldNumber = 9;

	private bool IsUseTeam_;

	public const int AddSweepStorageCountFieldNumber = 10;

	private int AddSweepStorageCount_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleAttackFormationFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(23);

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
	public ulong TargetGuildId
	{
		get
		{
			return TargetGuildId_;
		}
		set
		{
			TargetGuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AttackIdx
	{
		get
		{
			return AttackIdx_;
		}
		set
		{
			AttackIdx_ = value;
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
	public GuildBattleAttackFormationFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationFinishAck(GuildBattleAttackFormationFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TargetGuildId_ = _1.TargetGuildId_;
		AttackIdx_ = _1.AttackIdx_;
		TeamIdx_ = _1.TeamIdx_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		Score_ = _1.Score_;
		IsWin_ = _1.IsWin_;
		IsUseTeam_ = _1.IsUseTeam_;
		AddSweepStorageCount_ = _1.AddSweepStorageCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationFinishAck Clone()
	{
		return new GuildBattleAttackFormationFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleAttackFormationFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleAttackFormationFinishAck _1)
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
		if (TargetGuildId != _1.TargetGuildId)
		{
			return false;
		}
		if (AttackIdx != _1.AttackIdx)
		{
			return false;
		}
		if (TeamIdx != _1.TeamIdx)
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
		if (TargetGuildId != 0L)
		{
			num ^= TargetGuildId.GetHashCode();
		}
		if (AttackIdx != 0)
		{
			num ^= AttackIdx.GetHashCode();
		}
		if (TeamIdx != 0)
		{
			num ^= TeamIdx.GetHashCode();
		}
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
		if (TargetGuildId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(TargetGuildId);
		}
		if (AttackIdx != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AttackIdx);
		}
		if (TeamIdx != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TeamIdx);
		}
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		if (Score != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Score);
		}
		if (IsWin)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsWin);
		}
		if (IsUseTeam)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsUseTeam);
		}
		if (AddSweepStorageCount != 0)
		{
			_1.WriteRawTag(80);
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
		if (TargetGuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TargetGuildId);
		}
		if (AttackIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackIdx);
		}
		if (TeamIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIdx);
		}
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
	public void MergeFrom(GuildBattleAttackFormationFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.TargetGuildId != 0L)
			{
				TargetGuildId = _1.TargetGuildId;
			}
			if (_1.AttackIdx != 0)
			{
				AttackIdx = _1.AttackIdx;
			}
			if (_1.TeamIdx != 0)
			{
				TeamIdx = _1.TeamIdx;
			}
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
				TargetGuildId = _1.ReadUInt64();
				break;
			case 24u:
				AttackIdx = _1.ReadInt32();
				break;
			case 32u:
				TeamIdx = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 50u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			case 56u:
				Score = _1.ReadInt32();
				break;
			case 64u:
				IsWin = _1.ReadBool();
				break;
			case 72u:
				IsUseTeam = _1.ReadBool();
				break;
			case 80u:
				AddSweepStorageCount = _1.ReadInt32();
				break;
			}
		}
	}
}
