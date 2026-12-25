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
	public ConfigDataMoziBossScore(ConfigDataMoziBossScore p1)
		: this()
	{
		ID_ = p1.ID_;
		KillScore_ = p1.KillScore_;
		TurnScore_ = p1.TurnScore_.Clone();
		SkillCountScore_ = p1.SkillCountScore_.Clone();
		SurvivalCountScore_ = p1.SurvivalCountScore_.Clone();
		RoundRatio_ = p1.RoundRatio_;
		TurnRatio_ = p1.TurnRatio_;
		TeamRatio_ = p1.TeamRatio_;
		DeathRatio_ = p1.DeathRatio_;
		EnlargeRatio_ = p1.EnlargeRatio_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossScore Clone()
	{
		return new ConfigDataMoziBossScore(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziBossScore);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBossScore p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (KillScore != p1.KillScore)
		{
			return false;
		}
		if (!TurnScore_.Equals(p1.TurnScore_))
		{
			return false;
		}
		if (!SkillCountScore_.Equals(p1.SkillCountScore_))
		{
			return false;
		}
		if (!SurvivalCountScore_.Equals(p1.SurvivalCountScore_))
		{
			return false;
		}
		if (RoundRatio != p1.RoundRatio)
		{
			return false;
		}
		if (TurnRatio != p1.TurnRatio)
		{
			return false;
		}
		if (TeamRatio != p1.TeamRatio)
		{
			return false;
		}
		if (DeathRatio != p1.DeathRatio)
		{
			return false;
		}
		if (EnlargeRatio != p1.EnlargeRatio)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (KillScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(KillScore);
		}
		TurnScore_.WriteTo(p1, _repeated_TurnScore_codec);
		SkillCountScore_.WriteTo(p1, _repeated_SkillCountScore_codec);
		SurvivalCountScore_.WriteTo(p1, _repeated_SurvivalCountScore_codec);
		if (RoundRatio != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(RoundRatio);
		}
		if (TurnRatio != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(TurnRatio);
		}
		if (TeamRatio != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TeamRatio);
		}
		if (DeathRatio != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DeathRatio);
		}
		if (EnlargeRatio != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(EnlargeRatio);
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
	public void MergeFrom(ConfigDataMoziBossScore p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.KillScore != 0)
		{
			KillScore = p1.KillScore;
		}
		if (TurnScore_ == CommonFields.DefaultTurnScores)
		{
			TurnScore_ = CommonFields.TempTurnScores;
			TurnScore_.Add(p1.TurnScore_);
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
			TurnScore_.Add(p1.TurnScore_);
		}
		if (SkillCountScore_ == CommonFields.DefaultSkillCountScores)
		{
			SkillCountScore_ = CommonFields.TempSkillCountScores;
			SkillCountScore_.Add(p1.SkillCountScore_);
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
			SkillCountScore_.Add(p1.SkillCountScore_);
		}
		if (SurvivalCountScore_ == CommonFields.DefaultSurvivalCountScores)
		{
			SurvivalCountScore_ = CommonFields.TempSurvivalCountScores;
			SurvivalCountScore_.Add(p1.SurvivalCountScore_);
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
			SurvivalCountScore_.Add(p1.SurvivalCountScore_);
		}
		if (p1.RoundRatio != 0)
		{
			RoundRatio = p1.RoundRatio;
		}
		if (p1.TurnRatio != 0)
		{
			TurnRatio = p1.TurnRatio;
		}
		if (p1.TeamRatio != 0)
		{
			TeamRatio = p1.TeamRatio;
		}
		if (p1.DeathRatio != 0)
		{
			DeathRatio = p1.DeathRatio;
		}
		if (p1.EnlargeRatio != 0)
		{
			EnlargeRatio = p1.EnlargeRatio;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				KillScore = p1.ReadInt32();
				break;
			case 34u:
				if (TurnScore_ == CommonFields.DefaultTurnScores)
				{
					TurnScore_ = CommonFields.TempTurnScores;
					TurnScore_.AddEntriesFrom(p1, _repeated_TurnScore_codec);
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
					TurnScore_.AddEntriesFrom(p1, _repeated_TurnScore_codec);
				}
				break;
			case 42u:
				if (SkillCountScore_ == CommonFields.DefaultSkillCountScores)
				{
					SkillCountScore_ = CommonFields.TempSkillCountScores;
					SkillCountScore_.AddEntriesFrom(p1, _repeated_SkillCountScore_codec);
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
					SkillCountScore_.AddEntriesFrom(p1, _repeated_SkillCountScore_codec);
				}
				break;
			case 50u:
				if (SurvivalCountScore_ == CommonFields.DefaultSurvivalCountScores)
				{
					SurvivalCountScore_ = CommonFields.TempSurvivalCountScores;
					SurvivalCountScore_.AddEntriesFrom(p1, _repeated_SurvivalCountScore_codec);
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
					SurvivalCountScore_.AddEntriesFrom(p1, _repeated_SurvivalCountScore_codec);
				}
				break;
			case 56u:
				RoundRatio = p1.ReadInt32();
				break;
			case 64u:
				TurnRatio = p1.ReadInt32();
				break;
			case 72u:
				TeamRatio = p1.ReadInt32();
				break;
			case 80u:
				DeathRatio = p1.ReadInt32();
				break;
			case 88u:
				EnlargeRatio = p1.ReadInt32();
				break;
			}
		}
	}
}
