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
	public ProAbyssChallengeRoundGlobalInfo(ProAbyssChallengeRoundGlobalInfo _1)
		: this()
	{
		Round_ = _1.Round_;
		IsLoopReset_ = _1.IsLoopReset_;
		FirstHalfConfId_ = _1.FirstHalfConfId_;
		FirstBattlePoolId_ = _1.FirstBattlePoolId_;
		FirstRandomEffectIds_ = _1.FirstRandomEffectIds_.Clone();
		AchievementRandomEffects_ = _1.AchievementRandomEffects_.Clone();
		FirstHalfRandomEffects_ = _1.FirstHalfRandomEffects_.Clone();
		SecondHalfConfId_ = _1.SecondHalfConfId_;
		SecondBattleSceneId_ = _1.SecondBattleSceneId_;
		SecondPosEffects_ = _1.SecondPosEffects_.Clone();
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		RankTypeP1_ = _1.RankTypeP1_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengeRoundGlobalInfo Clone()
	{
		return new ProAbyssChallengeRoundGlobalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbyssChallengeRoundGlobalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbyssChallengeRoundGlobalInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (IsLoopReset != _1.IsLoopReset)
		{
			return false;
		}
		if (FirstHalfConfId != _1.FirstHalfConfId)
		{
			return false;
		}
		if (FirstBattlePoolId != _1.FirstBattlePoolId)
		{
			return false;
		}
		if (!FirstRandomEffectIds_.Equals(_1.FirstRandomEffectIds_))
		{
			return false;
		}
		if (!AchievementRandomEffects_.Equals(_1.AchievementRandomEffects_))
		{
			return false;
		}
		if (!FirstHalfRandomEffects_.Equals(_1.FirstHalfRandomEffects_))
		{
			return false;
		}
		if (SecondHalfConfId != _1.SecondHalfConfId)
		{
			return false;
		}
		if (SecondBattleSceneId != _1.SecondBattleSceneId)
		{
			return false;
		}
		if (!SecondPosEffects_.Equals(_1.SecondPosEffects_))
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (RankTypeP1 != _1.RankTypeP1)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Round != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Round);
		}
		if (IsLoopReset)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsLoopReset);
		}
		if (FirstHalfConfId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FirstHalfConfId);
		}
		if (FirstBattlePoolId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FirstBattlePoolId);
		}
		FirstRandomEffectIds_.WriteTo(_1, _repeated_FirstRandomEffectIds_codec);
		AchievementRandomEffects_.WriteTo(_1, _repeated_AchievementRandomEffects_codec);
		FirstHalfRandomEffects_.WriteTo(_1, _repeated_FirstHalfRandomEffects_codec);
		if (SecondHalfConfId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SecondHalfConfId);
		}
		if (SecondBattleSceneId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SecondBattleSceneId);
		}
		SecondPosEffects_.WriteTo(_1, _repeated_SecondPosEffects_codec);
		if (StartTime != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(96);
			_1.WriteInt64(EndTime);
		}
		if (RankTypeP1 != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(RankTypeP1);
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
	public void MergeFrom(ProAbyssChallengeRoundGlobalInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			if (_1.IsLoopReset)
			{
				IsLoopReset = _1.IsLoopReset;
			}
			if (_1.FirstHalfConfId != 0)
			{
				FirstHalfConfId = _1.FirstHalfConfId;
			}
			if (_1.FirstBattlePoolId != 0)
			{
				FirstBattlePoolId = _1.FirstBattlePoolId;
			}
			FirstRandomEffectIds_.Add(_1.FirstRandomEffectIds_);
			AchievementRandomEffects_.Add(_1.AchievementRandomEffects_);
			FirstHalfRandomEffects_.Add(_1.FirstHalfRandomEffects_);
			if (_1.SecondHalfConfId != 0)
			{
				SecondHalfConfId = _1.SecondHalfConfId;
			}
			if (_1.SecondBattleSceneId != 0)
			{
				SecondBattleSceneId = _1.SecondBattleSceneId;
			}
			SecondPosEffects_.Add(_1.SecondPosEffects_);
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
			if (_1.RankTypeP1 != 0)
			{
				RankTypeP1 = _1.RankTypeP1;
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
				Round = _1.ReadInt32();
				break;
			case 16u:
				IsLoopReset = _1.ReadBool();
				break;
			case 24u:
				FirstHalfConfId = _1.ReadInt32();
				break;
			case 32u:
				FirstBattlePoolId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				FirstRandomEffectIds_.AddEntriesFrom(_1, _repeated_FirstRandomEffectIds_codec);
				break;
			case 50u:
				AchievementRandomEffects_.AddEntriesFrom(_1, _repeated_AchievementRandomEffects_codec);
				break;
			case 58u:
				FirstHalfRandomEffects_.AddEntriesFrom(_1, _repeated_FirstHalfRandomEffects_codec);
				break;
			case 64u:
				SecondHalfConfId = _1.ReadInt32();
				break;
			case 72u:
				SecondBattleSceneId = _1.ReadInt32();
				break;
			case 82u:
				SecondPosEffects_.AddEntriesFrom(_1, _repeated_SecondPosEffects_codec);
				break;
			case 88u:
				StartTime = _1.ReadInt64();
				break;
			case 96u:
				EndTime = _1.ReadInt64();
				break;
			case 104u:
				RankTypeP1 = _1.ReadInt32();
				break;
			}
		}
	}
}
