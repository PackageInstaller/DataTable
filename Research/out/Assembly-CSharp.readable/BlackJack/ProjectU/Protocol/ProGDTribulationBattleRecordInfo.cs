using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGDTribulationBattleRecordInfo : IMessage<ProGDTribulationBattleRecordInfo>, IMessage, IEquatable<ProGDTribulationBattleRecordInfo>, IDeepCloneable<ProGDTribulationBattleRecordInfo>
{
	private static readonly MessageParser<ProGDTribulationBattleRecordInfo> _parser = new MessageParser<ProGDTribulationBattleRecordInfo>(() => new ProGDTribulationBattleRecordInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharInfosFieldNumber = 1;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(10u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int DifficultyFieldNumber = 2;

	private int Difficulty_;

	public const int SPCharIdsFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_SPCharIds_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> SPCharIds_ = new RepeatedField<ProDictionary>();

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int TurnCountFieldNumber = 5;

	private int TurnCount_;

	public const int DiedCharNumFieldNumber = 6;

	private int DiedCharNum_;

	public const int ReInforceSkillsFieldNumber = 7;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceSkills_codec = FieldCodec.ForMessage(58u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceSkills_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGDTribulationBattleRecordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> SPCharIds => SPCharIds_;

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
	public int TurnCount
	{
		get
		{
			return TurnCount_;
		}
		set
		{
			TurnCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiedCharNum
	{
		get
		{
			return DiedCharNum_;
		}
		set
		{
			DiedCharNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceSkills => ReInforceSkills_;

	[DebuggerNonUserCode]
	public ProGDTribulationBattleRecordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGDTribulationBattleRecordInfo(ProGDTribulationBattleRecordInfo p1)
		: this()
	{
		CharInfos_ = p1.CharInfos_.Clone();
		Difficulty_ = p1.Difficulty_;
		SPCharIds_ = p1.SPCharIds_.Clone();
		Score_ = p1.Score_;
		TurnCount_ = p1.TurnCount_;
		DiedCharNum_ = p1.DiedCharNum_;
		ReInforceSkills_ = p1.ReInforceSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationBattleRecordInfo Clone()
	{
		return new ProGDTribulationBattleRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGDTribulationBattleRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationBattleRecordInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (!SPCharIds_.Equals(p1.SPCharIds_))
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (TurnCount != p1.TurnCount)
		{
			return false;
		}
		if (DiedCharNum != p1.DiedCharNum)
		{
			return false;
		}
		if (!ReInforceSkills_.Equals(p1.ReInforceSkills_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharInfos_.GetHashCode();
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		num ^= SPCharIds_.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (TurnCount != 0)
		{
			num ^= TurnCount.GetHashCode();
		}
		if (DiedCharNum != 0)
		{
			num ^= DiedCharNum.GetHashCode();
		}
		num ^= ReInforceSkills_.GetHashCode();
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
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		if (Difficulty != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Difficulty);
		}
		SPCharIds_.WriteTo(p1, _repeated_SPCharIds_codec);
		if (Score != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Score);
		}
		if (TurnCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TurnCount);
		}
		if (DiedCharNum != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DiedCharNum);
		}
		ReInforceSkills_.WriteTo(p1, _repeated_ReInforceSkills_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		num += SPCharIds_.CalculateSize(_repeated_SPCharIds_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (TurnCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnCount);
		}
		if (DiedCharNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiedCharNum);
		}
		num += ReInforceSkills_.CalculateSize(_repeated_ReInforceSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGDTribulationBattleRecordInfo p1)
	{
		if (p1 != null)
		{
			CharInfos_.Add(p1.CharInfos_);
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			SPCharIds_.Add(p1.SPCharIds_);
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.TurnCount != 0)
			{
				TurnCount = p1.TurnCount;
			}
			if (p1.DiedCharNum != 0)
			{
				DiedCharNum = p1.DiedCharNum;
			}
			ReInforceSkills_.Add(p1.ReInforceSkills_);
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
			case 10u:
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			case 16u:
				Difficulty = p1.ReadInt32();
				break;
			case 26u:
				SPCharIds_.AddEntriesFrom(p1, _repeated_SPCharIds_codec);
				break;
			case 32u:
				Score = p1.ReadInt32();
				break;
			case 40u:
				TurnCount = p1.ReadInt32();
				break;
			case 48u:
				DiedCharNum = p1.ReadInt32();
				break;
			case 58u:
				ReInforceSkills_.AddEntriesFrom(p1, _repeated_ReInforceSkills_codec);
				break;
			}
		}
	}
}
