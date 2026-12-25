using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbyssChallengeRoundGlobalInfo : IMessage<ProAbyssChallengeRoundGlobalInfo>, IMessage, IEquatable<ProAbyssChallengeRoundGlobalInfo>, IDeepCloneable<ProAbyssChallengeRoundGlobalInfo>
{
	private static readonly MessageParser<ProAbyssChallengeRoundGlobalInfo> _parser = new MessageParser<ProAbyssChallengeRoundGlobalInfo>(() => new ProAbyssChallengeRoundGlobalInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int IsLoopResetFieldNumber = 2;

	private bool IsLoopReset_;

	public const int FirstHalfConfIdFieldNumber = 3;

	private int FirstHalfConfId_;

	public const int FirstBattlePoolIdFieldNumber = 4;

	private int FirstBattlePoolId_;

	public const int FirstRandomEffectIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_FirstRandomEffectIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> FirstRandomEffectIds_ = new RepeatedField<int>();

	public const int AchievementRandomEffectsFieldNumber = 6;

	private static readonly FieldCodec<ProDictionary> _repeated_AchievementRandomEffects_codec = FieldCodec.ForMessage(50u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> AchievementRandomEffects_ = new RepeatedField<ProDictionary>();

	public const int FirstHalfRandomEffectsFieldNumber = 7;

	private static readonly FieldCodec<ProDictionary> _repeated_FirstHalfRandomEffects_codec = FieldCodec.ForMessage(58u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> FirstHalfRandomEffects_ = new RepeatedField<ProDictionary>();

	public const int SecondHalfConfIdFieldNumber = 8;

	private int SecondHalfConfId_;

	public const int SecondBattleSceneIdFieldNumber = 9;

	private int SecondBattleSceneId_;

	public const int SecondPosEffectsFieldNumber = 10;

	private static readonly FieldCodec<ProAbyssChallengePosEffectInfo> _repeated_SecondPosEffects_codec = FieldCodec.ForMessage(82u, ProAbyssChallengePosEffectInfo.Parser);

	private readonly RepeatedField<ProAbyssChallengePosEffectInfo> SecondPosEffects_ = new RepeatedField<ProAbyssChallengePosEffectInfo>();

	public const int StartTimeFieldNumber = 11;

	private long StartTime_;

	public const int EndTimeFieldNumber = 12;

	private long EndTime_;

	public const int RankTypeP1FieldNumber = 13;

	private int RankTypeP1_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAbyssChallengeRoundGlobalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(313);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLoopReset
	{
		get
		{
			return IsLoopReset_;
		}
		set
		{
			IsLoopReset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstHalfConfId
	{
		get
		{
			return FirstHalfConfId_;
		}
		set
		{
			FirstHalfConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstBattlePoolId
	{
		get
		{
			return FirstBattlePoolId_;
		}
		set
		{
			FirstBattlePoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FirstRandomEffectIds => FirstRandomEffectIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> AchievementRandomEffects => AchievementRandomEffects_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> FirstHalfRandomEffects => FirstHalfRandomEffects_;

	[DebuggerNonUserCode]
	public int SecondHalfConfId
	{
		get
		{
			return SecondHalfConfId_;
		}
		set
		{
			SecondHalfConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SecondBattleSceneId
	{
		get
		{
			return SecondBattleSceneId_;
		}
		set
		{
			SecondBattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProAbyssChallengePosEffectInfo> SecondPosEffects => SecondPosEffects_;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankTypeP1
	{
		get
		{
			return RankTypeP1_;
		}
		set
		{
			RankTypeP1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeRoundGlobalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeRoundGlobalInfo(ProAbyssChallengeRoundGlobalInfo p1)
		: this()
	{
		Round_ = p1.Round_;
		IsLoopReset_ = p1.IsLoopReset_;
		FirstHalfConfId_ = p1.FirstHalfConfId_;
		FirstBattlePoolId_ = p1.FirstBattlePoolId_;
		FirstRandomEffectIds_ = p1.FirstRandomEffectIds_.Clone();
		AchievementRandomEffects_ = p1.AchievementRandomEffects_.Clone();
		FirstHalfRandomEffects_ = p1.FirstHalfRandomEffects_.Clone();
		SecondHalfConfId_ = p1.SecondHalfConfId_;
		SecondBattleSceneId_ = p1.SecondBattleSceneId_;
		SecondPosEffects_ = p1.SecondPosEffects_.Clone();
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		RankTypeP1_ = p1.RankTypeP1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeRoundGlobalInfo Clone()
	{
		return new ProAbyssChallengeRoundGlobalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAbyssChallengeRoundGlobalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbyssChallengeRoundGlobalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (IsLoopReset != p1.IsLoopReset)
		{
			return false;
		}
		if (FirstHalfConfId != p1.FirstHalfConfId)
		{
			return false;
		}
		if (FirstBattlePoolId != p1.FirstBattlePoolId)
		{
			return false;
		}
		if (!FirstRandomEffectIds_.Equals(p1.FirstRandomEffectIds_))
		{
			return false;
		}
		if (!AchievementRandomEffects_.Equals(p1.AchievementRandomEffects_))
		{
			return false;
		}
		if (!FirstHalfRandomEffects_.Equals(p1.FirstHalfRandomEffects_))
		{
			return false;
		}
		if (SecondHalfConfId != p1.SecondHalfConfId)
		{
			return false;
		}
		if (SecondBattleSceneId != p1.SecondBattleSceneId)
		{
			return false;
		}
		if (!SecondPosEffects_.Equals(p1.SecondPosEffects_))
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (RankTypeP1 != p1.RankTypeP1)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (IsLoopReset)
		{
			num ^= IsLoopReset.GetHashCode();
		}
		if (FirstHalfConfId != 0)
		{
			num ^= FirstHalfConfId.GetHashCode();
		}
		if (FirstBattlePoolId != 0)
		{
			num ^= FirstBattlePoolId.GetHashCode();
		}
		num ^= FirstRandomEffectIds_.GetHashCode();
		num ^= AchievementRandomEffects_.GetHashCode();
		num ^= FirstHalfRandomEffects_.GetHashCode();
		if (SecondHalfConfId != 0)
		{
			num ^= SecondHalfConfId.GetHashCode();
		}
		if (SecondBattleSceneId != 0)
		{
			num ^= SecondBattleSceneId.GetHashCode();
		}
		num ^= SecondPosEffects_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (RankTypeP1 != 0)
		{
			num ^= RankTypeP1.GetHashCode();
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
		if (Round != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Round);
		}
		if (IsLoopReset)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsLoopReset);
		}
		if (FirstHalfConfId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FirstHalfConfId);
		}
		if (FirstBattlePoolId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FirstBattlePoolId);
		}
		FirstRandomEffectIds_.WriteTo(p1, _repeated_FirstRandomEffectIds_codec);
		AchievementRandomEffects_.WriteTo(p1, _repeated_AchievementRandomEffects_codec);
		FirstHalfRandomEffects_.WriteTo(p1, _repeated_FirstHalfRandomEffects_codec);
		if (SecondHalfConfId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SecondHalfConfId);
		}
		if (SecondBattleSceneId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SecondBattleSceneId);
		}
		SecondPosEffects_.WriteTo(p1, _repeated_SecondPosEffects_codec);
		if (StartTime != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(96);
			p1.WriteInt64(EndTime);
		}
		if (RankTypeP1 != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(RankTypeP1);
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
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (IsLoopReset)
		{
			num += 2;
		}
		if (FirstHalfConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstHalfConfId);
		}
		if (FirstBattlePoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstBattlePoolId);
		}
		num += FirstRandomEffectIds_.CalculateSize(_repeated_FirstRandomEffectIds_codec);
		num += AchievementRandomEffects_.CalculateSize(_repeated_AchievementRandomEffects_codec);
		num += FirstHalfRandomEffects_.CalculateSize(_repeated_FirstHalfRandomEffects_codec);
		if (SecondHalfConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondHalfConfId);
		}
		if (SecondBattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondBattleSceneId);
		}
		num += SecondPosEffects_.CalculateSize(_repeated_SecondPosEffects_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (RankTypeP1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankTypeP1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbyssChallengeRoundGlobalInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			if (p1.IsLoopReset)
			{
				IsLoopReset = p1.IsLoopReset;
			}
			if (p1.FirstHalfConfId != 0)
			{
				FirstHalfConfId = p1.FirstHalfConfId;
			}
			if (p1.FirstBattlePoolId != 0)
			{
				FirstBattlePoolId = p1.FirstBattlePoolId;
			}
			FirstRandomEffectIds_.Add(p1.FirstRandomEffectIds_);
			AchievementRandomEffects_.Add(p1.AchievementRandomEffects_);
			FirstHalfRandomEffects_.Add(p1.FirstHalfRandomEffects_);
			if (p1.SecondHalfConfId != 0)
			{
				SecondHalfConfId = p1.SecondHalfConfId;
			}
			if (p1.SecondBattleSceneId != 0)
			{
				SecondBattleSceneId = p1.SecondBattleSceneId;
			}
			SecondPosEffects_.Add(p1.SecondPosEffects_);
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			if (p1.RankTypeP1 != 0)
			{
				RankTypeP1 = p1.RankTypeP1;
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
				Round = p1.ReadInt32();
				break;
			case 16u:
				IsLoopReset = p1.ReadBool();
				break;
			case 24u:
				FirstHalfConfId = p1.ReadInt32();
				break;
			case 32u:
				FirstBattlePoolId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				FirstRandomEffectIds_.AddEntriesFrom(p1, _repeated_FirstRandomEffectIds_codec);
				break;
			case 50u:
				AchievementRandomEffects_.AddEntriesFrom(p1, _repeated_AchievementRandomEffects_codec);
				break;
			case 58u:
				FirstHalfRandomEffects_.AddEntriesFrom(p1, _repeated_FirstHalfRandomEffects_codec);
				break;
			case 64u:
				SecondHalfConfId = p1.ReadInt32();
				break;
			case 72u:
				SecondBattleSceneId = p1.ReadInt32();
				break;
			case 82u:
				SecondPosEffects_.AddEntriesFrom(p1, _repeated_SecondPosEffects_codec);
				break;
			case 88u:
				StartTime = p1.ReadInt64();
				break;
			case 96u:
				EndTime = p1.ReadInt64();
				break;
			case 104u:
				RankTypeP1 = p1.ReadInt32();
				break;
			}
		}
	}
}
