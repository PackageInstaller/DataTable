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
	public ProBuddhaLevelInfo(ProBuddhaLevelInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		HighestDifficulty_ = _1.HighestDifficulty_;
		CurSelectedOurAffixIds_ = _1.CurSelectedOurAffixIds_.Clone();
		CurSelectedEnemyAffixIds_ = _1.CurSelectedEnemyAffixIds_.Clone();
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBuddhaLevelInfo Clone()
	{
		return new ProBuddhaLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBuddhaLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBuddhaLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (HighestDifficulty != _1.HighestDifficulty)
		{
			return false;
		}
		if (!CurSelectedOurAffixIds_.Equals(_1.CurSelectedOurAffixIds_))
		{
			return false;
		}
		if (!CurSelectedEnemyAffixIds_.Equals(_1.CurSelectedEnemyAffixIds_))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (HighestDifficulty != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HighestDifficulty);
		}
		CurSelectedOurAffixIds_.WriteTo(_1, _repeated_CurSelectedOurAffixIds_codec);
		CurSelectedEnemyAffixIds_.WriteTo(_1, _repeated_CurSelectedEnemyAffixIds_codec);
		if (Score != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Score);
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
	public void MergeFrom(ProBuddhaLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.HighestDifficulty != 0)
			{
				HighestDifficulty = _1.HighestDifficulty;
			}
			CurSelectedOurAffixIds_.Add(_1.CurSelectedOurAffixIds_);
			CurSelectedEnemyAffixIds_.Add(_1.CurSelectedEnemyAffixIds_);
			if (_1.Score != 0)
			{
				Score = _1.Score;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				HighestDifficulty = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CurSelectedOurAffixIds_.AddEntriesFrom(_1, _repeated_CurSelectedOurAffixIds_codec);
				break;
			case 32u:
			case 34u:
				CurSelectedEnemyAffixIds_.AddEntriesFrom(_1, _repeated_CurSelectedEnemyAffixIds_codec);
				break;
			case 40u:
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
