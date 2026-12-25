using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MotseTheoryBossBattleFinishAck : IMessage<MotseTheoryBossBattleFinishAck>, IMessage, IEquatable<MotseTheoryBossBattleFinishAck>, IDeepCloneable<MotseTheoryBossBattleFinishAck>
{
	private static readonly MessageParser<MotseTheoryBossBattleFinishAck> _parser = new MessageParser<MotseTheoryBossBattleFinishAck>(() => new MotseTheoryBossBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BossBattleIdFieldNumber = 2;

	private int BossBattleId_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int AchievementRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int TreasureRewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TreasureRewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TreasureRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int CommonRewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CommonRewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CommonRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<MotseTheoryBossBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MotseTheoryReflection.Descriptor.MessageTypes.get_Item(7);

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
	public int BossBattleId
	{
		get
		{
			return BossBattleId_;
		}
		set
		{
			BossBattleId_ = value;
		}
	}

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
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TreasureRewards => TreasureRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CommonRewards => CommonRewards_;

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleFinishAck(MotseTheoryBossBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BossBattleId_ = p1.BossBattleId_;
		Score_ = p1.Score_;
		AchievementRewards_ = p1.AchievementRewards_.Clone();
		TreasureRewards_ = p1.TreasureRewards_.Clone();
		CommonRewards_ = p1.CommonRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleFinishAck Clone()
	{
		return new MotseTheoryBossBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MotseTheoryBossBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryBossBattleFinishAck p1)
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
		if (BossBattleId != p1.BossBattleId)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (!AchievementRewards_.Equals(p1.AchievementRewards_))
		{
			return false;
		}
		if (!TreasureRewards_.Equals(p1.TreasureRewards_))
		{
			return false;
		}
		if (!CommonRewards_.Equals(p1.CommonRewards_))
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
		if (BossBattleId != 0)
		{
			num ^= BossBattleId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= AchievementRewards_.GetHashCode();
		num ^= TreasureRewards_.GetHashCode();
		num ^= CommonRewards_.GetHashCode();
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
		if (BossBattleId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BossBattleId);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Score);
		}
		AchievementRewards_.WriteTo(p1, _repeated_AchievementRewards_codec);
		TreasureRewards_.WriteTo(p1, _repeated_TreasureRewards_codec);
		CommonRewards_.WriteTo(p1, _repeated_CommonRewards_codec);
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
		if (BossBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossBattleId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		num += TreasureRewards_.CalculateSize(_repeated_TreasureRewards_codec);
		num += CommonRewards_.CalculateSize(_repeated_CommonRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MotseTheoryBossBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BossBattleId != 0)
			{
				BossBattleId = p1.BossBattleId;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			AchievementRewards_.Add(p1.AchievementRewards_);
			TreasureRewards_.Add(p1.TreasureRewards_);
			CommonRewards_.Add(p1.CommonRewards_);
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
				BossBattleId = p1.ReadInt32();
				break;
			case 24u:
				Score = p1.ReadInt32();
				break;
			case 34u:
				AchievementRewards_.AddEntriesFrom(p1, _repeated_AchievementRewards_codec);
				break;
			case 42u:
				TreasureRewards_.AddEntriesFrom(p1, _repeated_TreasureRewards_codec);
				break;
			case 50u:
				CommonRewards_.AddEntriesFrom(p1, _repeated_CommonRewards_codec);
				break;
			}
		}
	}
}
