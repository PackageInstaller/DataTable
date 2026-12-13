using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PreviewLevelBattleFinishAck : IMessage<PreviewLevelBattleFinishAck>, IMessage, IEquatable<PreviewLevelBattleFinishAck>, IDeepCloneable<PreviewLevelBattleFinishAck>
{
	private static readonly MessageParser<PreviewLevelBattleFinishAck> _parser = new MessageParser<PreviewLevelBattleFinishAck>(() => new PreviewLevelBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CardPoolIdFieldNumber = 2;

	private int CardPoolId_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int IsWinFieldNumber = 4;

	private bool IsWin_;

	public const int AchievementIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int CompletedRewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int AchievementRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<PreviewLevelBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PreviewLevelReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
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
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

	[DebuggerNonUserCode]
	public PreviewLevelBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public PreviewLevelBattleFinishAck(PreviewLevelBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CardPoolId_ = _1.CardPoolId_;
		LevelId_ = _1.LevelId_;
		IsWin_ = _1.IsWin_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		AchievementRewards_ = _1.AchievementRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PreviewLevelBattleFinishAck Clone()
	{
		return new PreviewLevelBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PreviewLevelBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PreviewLevelBattleFinishAck _1)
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
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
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
		if (!AchievementRewards_.Equals(_1.AchievementRewards_))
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
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
		num ^= CompletedRewards_.GetHashCode();
		num ^= AchievementRewards_.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardPoolId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsWin);
		}
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		AchievementRewards_.WriteTo(_1, _repeated_AchievementRewards_codec);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PreviewLevelBattleFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CardPoolId != 0)
			{
				CardPoolId = _1.CardPoolId;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			AchievementIds_.Add(_1.AchievementIds_);
			CompletedRewards_.Add(_1.CompletedRewards_);
			AchievementRewards_.Add(_1.AchievementRewards_);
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
				CardPoolId = _1.ReadInt32();
				break;
			case 24u:
				LevelId = _1.ReadInt32();
				break;
			case 32u:
				IsWin = _1.ReadBool();
				break;
			case 40u:
			case 42u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 50u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			case 58u:
				AchievementRewards_.AddEntriesFrom(_1, _repeated_AchievementRewards_codec);
				break;
			}
		}
	}
}
