using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziBossScore : IMessage<ConfigDataMoziBossScore>, IMessage, IEquatable<ConfigDataMoziBossScore>, IDeepCloneable<ConfigDataMoziBossScore>
{
	private static readonly MessageParser<ConfigDataMoziBossScore> _parser = new MessageParser<ConfigDataMoziBossScore>(() => new ConfigDataMoziBossScore());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int KillScoreFieldNumber = 3;

	private int KillScore_;

	public const int TurnScoreFieldNumber = 4;

	private static readonly FieldCodec<TurnScore> _repeated_TurnScore_codec = FieldCodec.ForMessage(34u, BlackJack.ConfigData.TurnScore.Parser);

	private RepeatedField<TurnScore> TurnScore_ = CommonFields.DefaultTurnScores;

	public const int SkillCountScoreFieldNumber = 5;

	private static readonly FieldCodec<SkillCountScore> _repeated_SkillCountScore_codec = FieldCodec.ForMessage(42u, BlackJack.ConfigData.SkillCountScore.Parser);

	private RepeatedField<SkillCountScore> SkillCountScore_ = CommonFields.DefaultSkillCountScores;

	public const int SurvivalCountScoreFieldNumber = 6;

	private static readonly FieldCodec<SurvivalCountScore> _repeated_SurvivalCountScore_codec = FieldCodec.ForMessage(50u, BlackJack.ConfigData.SurvivalCountScore.Parser);

	private RepeatedField<SurvivalCountScore> SurvivalCountScore_ = CommonFields.DefaultSurvivalCountScores;

	public const int RoundRatioFieldNumber = 7;

	private int RoundRatio_;

	public const int TurnRatioFieldNumber = 8;

	private int TurnRatio_;

	public const int TeamRatioFieldNumber = 9;

	private int TeamRatio_;

	public const int DeathRatioFieldNumber = 10;

	private int DeathRatio_;

	public const int EnlargeRatioFieldNumber = 11;

	private int EnlargeRatio_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziBossScore> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziBossScoreReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillScore
	{
		get
		{
			return KillScore_;
		}
		set
		{
			KillScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TurnScore> TurnScore => TurnScore_;

	[DebuggerNonUserCode]
	public RepeatedField<SkillCountScore> SkillCountScore => SkillCountScore_;

	[DebuggerNonUserCode]
	public RepeatedField<SurvivalCountScore> SurvivalCountScore => SurvivalCountScore_;

	[DebuggerNonUserCode]
	public int RoundRatio
	{
		get
		{
			return RoundRatio_;
		}
		set
		{
			RoundRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnRatio
	{
		get
		{
			return TurnRatio_;
		}
		set
		{
			TurnRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamRatio
	{
		get
		{
			return TeamRatio_;
		}
		set
		{
			TeamRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeathRatio
	{
		get
		{
			return DeathRatio_;
		}
		set
		{
			DeathRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnlargeRatio
	{
		get
		{
			return EnlargeRatio_;
		}
		set
		{
			EnlargeRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossScore()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossScore(ConfigDataMoziBossScore _1)
		: this()
	{
		ID_ = _1.ID_;
		KillScore_ = _1.KillScore_;
		TurnScore_ = _1.TurnScore_.Clone();
		SkillCountScore_ = _1.SkillCountScore_.Clone();
		SurvivalCountScore_ = _1.SurvivalCountScore_.Clone();
		RoundRatio_ = _1.RoundRatio_;
		TurnRatio_ = _1.TurnRatio_;
		TeamRatio_ = _1.TeamRatio_;
		DeathRatio_ = _1.DeathRatio_;
		EnlargeRatio_ = _1.EnlargeRatio_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossScore Clone()
	{
		return new ConfigDataMoziBossScore(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziBossScore);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBossScore _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (KillScore != _1.KillScore)
		{
			return false;
		}
		if (!TurnScore_.Equals(_1.TurnScore_))
		{
			return false;
		}
		if (!SkillCountScore_.Equals(_1.SkillCountScore_))
		{
			return false;
		}
		if (!SurvivalCountScore_.Equals(_1.SurvivalCountScore_))
		{
			return false;
		}
		if (RoundRatio != _1.RoundRatio)
		{
			return false;
		}
		if (TurnRatio != _1.TurnRatio)
		{
			return false;
		}
		if (TeamRatio != _1.TeamRatio)
		{
			return false;
		}
		if (DeathRatio != _1.DeathRatio)
		{
			return false;
		}
		if (EnlargeRatio != _1.EnlargeRatio)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (KillScore != 0)
		{
			num ^= KillScore.GetHashCode();
		}
		num ^= TurnScore_.GetHashCode();
		num ^= SkillCountScore_.GetHashCode();
		num ^= SurvivalCountScore_.GetHashCode();
		if (RoundRatio != 0)
		{
			num ^= RoundRatio.GetHashCode();
		}
		if (TurnRatio != 0)
		{
			num ^= TurnRatio.GetHashCode();
		}
		if (TeamRatio != 0)
		{
			num ^= TeamRatio.GetHashCode();
		}
		if (DeathRatio != 0)
		{
			num ^= DeathRatio.GetHashCode();
		}
		if (EnlargeRatio != 0)
		{
			num ^= EnlargeRatio.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (KillScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(KillScore);
		}
		TurnScore_.WriteTo(_1, _repeated_TurnScore_codec);
		SkillCountScore_.WriteTo(_1, _repeated_SkillCountScore_codec);
		SurvivalCountScore_.WriteTo(_1, _repeated_SurvivalCountScore_codec);
		if (RoundRatio != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RoundRatio);
		}
		if (TurnRatio != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TurnRatio);
		}
		if (TeamRatio != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TeamRatio);
		}
		if (DeathRatio != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DeathRatio);
		}
		if (EnlargeRatio != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(EnlargeRatio);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (KillScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillScore);
		}
		num += TurnScore_.CalculateSize(_repeated_TurnScore_codec);
		num += SkillCountScore_.CalculateSize(_repeated_SkillCountScore_codec);
		num += SurvivalCountScore_.CalculateSize(_repeated_SurvivalCountScore_codec);
		if (RoundRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundRatio);
		}
		if (TurnRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnRatio);
		}
		if (TeamRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamRatio);
		}
		if (DeathRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeathRatio);
		}
		if (EnlargeRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnlargeRatio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziBossScore _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.KillScore != 0)
		{
			KillScore = _1.KillScore;
		}
		if (TurnScore_ == CommonFields.DefaultTurnScores)
		{
			TurnScore_ = CommonFields.TempTurnScores;
			TurnScore_.Add(_1.TurnScore_);
			if (TurnScore_.Count != 0)
			{
				CommonFields.TempTurnScores = new RepeatedField<TurnScore>();
			}
			else
			{
				TurnScore_ = CommonFields.DefaultTurnScores;
			}
		}
		else
		{
			TurnScore_.Add(_1.TurnScore_);
		}
		if (SkillCountScore_ == CommonFields.DefaultSkillCountScores)
		{
			SkillCountScore_ = CommonFields.TempSkillCountScores;
			SkillCountScore_.Add(_1.SkillCountScore_);
			if (SkillCountScore_.Count != 0)
			{
				CommonFields.TempSkillCountScores = new RepeatedField<SkillCountScore>();
			}
			else
			{
				SkillCountScore_ = CommonFields.DefaultSkillCountScores;
			}
		}
		else
		{
			SkillCountScore_.Add(_1.SkillCountScore_);
		}
		if (SurvivalCountScore_ == CommonFields.DefaultSurvivalCountScores)
		{
			SurvivalCountScore_ = CommonFields.TempSurvivalCountScores;
			SurvivalCountScore_.Add(_1.SurvivalCountScore_);
			if (SurvivalCountScore_.Count != 0)
			{
				CommonFields.TempSurvivalCountScores = new RepeatedField<SurvivalCountScore>();
			}
			else
			{
				SurvivalCountScore_ = CommonFields.DefaultSurvivalCountScores;
			}
		}
		else
		{
			SurvivalCountScore_.Add(_1.SurvivalCountScore_);
		}
		if (_1.RoundRatio != 0)
		{
			RoundRatio = _1.RoundRatio;
		}
		if (_1.TurnRatio != 0)
		{
			TurnRatio = _1.TurnRatio;
		}
		if (_1.TeamRatio != 0)
		{
			TeamRatio = _1.TeamRatio;
		}
		if (_1.DeathRatio != 0)
		{
			DeathRatio = _1.DeathRatio;
		}
		if (_1.EnlargeRatio != 0)
		{
			EnlargeRatio = _1.EnlargeRatio;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				KillScore = _1.ReadInt32();
				break;
			case 34u:
				if (TurnScore_ == CommonFields.DefaultTurnScores)
				{
					TurnScore_ = CommonFields.TempTurnScores;
					TurnScore_.AddEntriesFrom(_1, _repeated_TurnScore_codec);
					if (TurnScore_.Count != 0)
					{
						CommonFields.TempTurnScores = new RepeatedField<TurnScore>();
					}
					else
					{
						TurnScore_ = CommonFields.DefaultTurnScores;
					}
				}
				else
				{
					TurnScore_.AddEntriesFrom(_1, _repeated_TurnScore_codec);
				}
				break;
			case 42u:
				if (SkillCountScore_ == CommonFields.DefaultSkillCountScores)
				{
					SkillCountScore_ = CommonFields.TempSkillCountScores;
					SkillCountScore_.AddEntriesFrom(_1, _repeated_SkillCountScore_codec);
					if (SkillCountScore_.Count != 0)
					{
						CommonFields.TempSkillCountScores = new RepeatedField<SkillCountScore>();
					}
					else
					{
						SkillCountScore_ = CommonFields.DefaultSkillCountScores;
					}
				}
				else
				{
					SkillCountScore_.AddEntriesFrom(_1, _repeated_SkillCountScore_codec);
				}
				break;
			case 50u:
				if (SurvivalCountScore_ == CommonFields.DefaultSurvivalCountScores)
				{
					SurvivalCountScore_ = CommonFields.TempSurvivalCountScores;
					SurvivalCountScore_.AddEntriesFrom(_1, _repeated_SurvivalCountScore_codec);
					if (SurvivalCountScore_.Count != 0)
					{
						CommonFields.TempSurvivalCountScores = new RepeatedField<SurvivalCountScore>();
					}
					else
					{
						SurvivalCountScore_ = CommonFields.DefaultSurvivalCountScores;
					}
				}
				else
				{
					SurvivalCountScore_.AddEntriesFrom(_1, _repeated_SurvivalCountScore_codec);
				}
				break;
			case 56u:
				RoundRatio = _1.ReadInt32();
				break;
			case 64u:
				TurnRatio = _1.ReadInt32();
				break;
			case 72u:
				TeamRatio = _1.ReadInt32();
				break;
			case 80u:
				DeathRatio = _1.ReadInt32();
				break;
			case 88u:
				EnlargeRatio = _1.ReadInt32();
				break;
			}
		}
	}
}
