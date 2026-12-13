using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerBattleFinishAck : IMessage<JiuruTowerBattleFinishAck>, IMessage, IEquatable<JiuruTowerBattleFinishAck>, IDeepCloneable<JiuruTowerBattleFinishAck>
{
	private static readonly MessageParser<JiuruTowerBattleFinishAck> _parser = new MessageParser<JiuruTowerBattleFinishAck>(() => new JiuruTowerBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerTypeFieldNumber = 2;

	private int TowerType_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int SubLevelIdFieldNumber = 4;

	private int SubLevelId_;

	public const int IsWinFieldNumber = 5;

	private bool IsWin_;

	public const int AchievementIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int CompletedRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruTowerReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int TowerType
	{
		get
		{
			return TowerType_;
		}
		set
		{
			TowerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SubLevelId
	{
		get
		{
			return SubLevelId_;
		}
		set
		{
			SubLevelId_ = value;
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
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public JiuruTowerBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerBattleFinishAck(JiuruTowerBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TowerType_ = _1.TowerType_;
		LevelId_ = _1.LevelId_;
		SubLevelId_ = _1.SubLevelId_;
		IsWin_ = _1.IsWin_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerBattleFinishAck Clone()
	{
		return new JiuruTowerBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JiuruTowerBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerBattleFinishAck _1)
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
		if (TowerType != _1.TowerType)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (SubLevelId != _1.SubLevelId)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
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
		if (TowerType != 0)
		{
			num ^= TowerType.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (SubLevelId != 0)
		{
			num ^= SubLevelId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
		num ^= CompletedRewards_.GetHashCode();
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
		if (TowerType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TowerType);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelId);
		}
		if (SubLevelId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SubLevelId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsWin);
		}
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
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
		if (TowerType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerType);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (SubLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelId);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruTowerBattleFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.TowerType != 0)
			{
				TowerType = _1.TowerType;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.SubLevelId != 0)
			{
				SubLevelId = _1.SubLevelId;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			AchievementIds_.Add(_1.AchievementIds_);
			CompletedRewards_.Add(_1.CompletedRewards_);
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
				TowerType = _1.ReadInt32();
				break;
			case 24u:
				LevelId = _1.ReadInt32();
				break;
			case 32u:
				SubLevelId = _1.ReadInt32();
				break;
			case 40u:
				IsWin = _1.ReadBool();
				break;
			case 48u:
			case 50u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 58u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			}
		}
	}
}
