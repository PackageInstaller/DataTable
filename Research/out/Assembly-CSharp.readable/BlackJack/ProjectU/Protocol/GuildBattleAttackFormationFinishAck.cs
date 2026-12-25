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
	public GuildBattleAttackFormationFinishAck(GuildBattleAttackFormationFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TargetGuildId_ = p1.TargetGuildId_;
		AttackIdx_ = p1.AttackIdx_;
		TeamIdx_ = p1.TeamIdx_;
		AchievementIds_ = p1.AchievementIds_.Clone();
		CompletedRewards_ = p1.CompletedRewards_.Clone();
		Score_ = p1.Score_;
		IsWin_ = p1.IsWin_;
		IsUseTeam_ = p1.IsUseTeam_;
		AddSweepStorageCount_ = p1.AddSweepStorageCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleAttackFormationFinishAck Clone()
	{
		return new GuildBattleAttackFormationFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleAttackFormationFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleAttackFormationFinishAck p1)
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
		if (TargetGuildId != p1.TargetGuildId)
		{
			return false;
		}
		if (AttackIdx != p1.AttackIdx)
		{
			return false;
		}
		if (TeamIdx != p1.TeamIdx)
		{
			return false;
		}
		if (!AchievementIds_.Equals(p1.AchievementIds_))
		{
			return false;
		}
		if (!CompletedRewards_.Equals(p1.CompletedRewards_))
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (IsUseTeam != p1.IsUseTeam)
		{
			return false;
		}
		if (AddSweepStorageCount != p1.AddSweepStorageCount)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TargetGuildId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(TargetGuildId);
		}
		if (AttackIdx != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AttackIdx);
		}
		if (TeamIdx != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TeamIdx);
		}
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		CompletedRewards_.WriteTo(p1, _repeated_CompletedRewards_codec);
		if (Score != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Score);
		}
		if (IsWin)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsWin);
		}
		if (IsUseTeam)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsUseTeam);
		}
		if (AddSweepStorageCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(AddSweepStorageCount);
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
	public void MergeFrom(GuildBattleAttackFormationFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.TargetGuildId != 0L)
			{
				TargetGuildId = p1.TargetGuildId;
			}
			if (p1.AttackIdx != 0)
			{
				AttackIdx = p1.AttackIdx;
			}
			if (p1.TeamIdx != 0)
			{
				TeamIdx = p1.TeamIdx;
			}
			AchievementIds_.Add(p1.AchievementIds_);
			CompletedRewards_.Add(p1.CompletedRewards_);
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			if (p1.IsUseTeam)
			{
				IsUseTeam = p1.IsUseTeam;
			}
			if (p1.AddSweepStorageCount != 0)
			{
				AddSweepStorageCount = p1.AddSweepStorageCount;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				TargetGuildId = p1.ReadUInt64();
				break;
			case 24u:
				AttackIdx = p1.ReadInt32();
				break;
			case 32u:
				TeamIdx = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			case 50u:
				CompletedRewards_.AddEntriesFrom(p1, _repeated_CompletedRewards_codec);
				break;
			case 56u:
				Score = p1.ReadInt32();
				break;
			case 64u:
				IsWin = p1.ReadBool();
				break;
			case 72u:
				IsUseTeam = p1.ReadBool();
				break;
			case 80u:
				AddSweepStorageCount = p1.ReadInt32();
				break;
			}
		}
	}
}
