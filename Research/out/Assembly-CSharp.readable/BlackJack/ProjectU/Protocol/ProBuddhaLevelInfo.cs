using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBuddhaLevelInfo : IMessage<ProBuddhaLevelInfo>, IMessage, IEquatable<ProBuddhaLevelInfo>, IDeepCloneable<ProBuddhaLevelInfo>
{
	private static readonly MessageParser<ProBuddhaLevelInfo> _parser = new MessageParser<ProBuddhaLevelInfo>(() => new ProBuddhaLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int HighestDifficultyFieldNumber = 2;

	private int HighestDifficulty_;

	public const int CurSelectedOurAffixIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CurSelectedOurAffixIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CurSelectedOurAffixIds_ = new RepeatedField<int>();

	public const int CurSelectedEnemyAffixIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CurSelectedEnemyAffixIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CurSelectedEnemyAffixIds_ = new RepeatedField<int>();

	public const int ScoreFieldNumber = 5;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBuddhaLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighestDifficulty
	{
		get
		{
			return HighestDifficulty_;
		}
		set
		{
			HighestDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CurSelectedOurAffixIds => CurSelectedOurAffixIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CurSelectedEnemyAffixIds => CurSelectedEnemyAffixIds_;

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
	public ProBuddhaLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBuddhaLevelInfo(ProBuddhaLevelInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		HighestDifficulty_ = p1.HighestDifficulty_;
		CurSelectedOurAffixIds_ = p1.CurSelectedOurAffixIds_.Clone();
		CurSelectedEnemyAffixIds_ = p1.CurSelectedEnemyAffixIds_.Clone();
		Score_ = p1.Score_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBuddhaLevelInfo Clone()
	{
		return new ProBuddhaLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBuddhaLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBuddhaLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (HighestDifficulty != p1.HighestDifficulty)
		{
			return false;
		}
		if (!CurSelectedOurAffixIds_.Equals(p1.CurSelectedOurAffixIds_))
		{
			return false;
		}
		if (!CurSelectedEnemyAffixIds_.Equals(p1.CurSelectedEnemyAffixIds_))
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (HighestDifficulty != 0)
		{
			num ^= HighestDifficulty.GetHashCode();
		}
		num ^= CurSelectedOurAffixIds_.GetHashCode();
		num ^= CurSelectedEnemyAffixIds_.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (HighestDifficulty != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HighestDifficulty);
		}
		CurSelectedOurAffixIds_.WriteTo(p1, _repeated_CurSelectedOurAffixIds_codec);
		CurSelectedEnemyAffixIds_.WriteTo(p1, _repeated_CurSelectedEnemyAffixIds_codec);
		if (Score != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Score);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (HighestDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestDifficulty);
		}
		num += CurSelectedOurAffixIds_.CalculateSize(_repeated_CurSelectedOurAffixIds_codec);
		num += CurSelectedEnemyAffixIds_.CalculateSize(_repeated_CurSelectedEnemyAffixIds_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBuddhaLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.HighestDifficulty != 0)
			{
				HighestDifficulty = p1.HighestDifficulty;
			}
			CurSelectedOurAffixIds_.Add(p1.CurSelectedOurAffixIds_);
			CurSelectedEnemyAffixIds_.Add(p1.CurSelectedEnemyAffixIds_);
			if (p1.Score != 0)
			{
				Score = p1.Score;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				HighestDifficulty = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CurSelectedOurAffixIds_.AddEntriesFrom(p1, _repeated_CurSelectedOurAffixIds_codec);
				break;
			case 32u:
			case 34u:
				CurSelectedEnemyAffixIds_.AddEntriesFrom(p1, _repeated_CurSelectedEnemyAffixIds_codec);
				break;
			case 40u:
				Score = p1.ReadInt32();
				break;
			}
		}
	}
}
