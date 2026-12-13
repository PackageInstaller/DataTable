using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaBattleSectionFinishAck : IMessage<UnrealSeaBattleSectionFinishAck>, IMessage, IEquatable<UnrealSeaBattleSectionFinishAck>, IDeepCloneable<UnrealSeaBattleSectionFinishAck>
{
	private static readonly MessageParser<UnrealSeaBattleSectionFinishAck> _parser = new MessageParser<UnrealSeaBattleSectionFinishAck>(() => new UnrealSeaBattleSectionFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int IsWinFieldNumber = 3;

	private bool IsWin_;

	public const int AchievementIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int RewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int ActivityIdFieldNumber = 6;

	private int ActivityId_;

	public const int AchievementRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaBattleSectionFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionFinishAck(UnrealSeaBattleSectionFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		IsWin_ = _1.IsWin_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		Rewards_ = _1.Rewards_.Clone();
		ActivityId_ = _1.ActivityId_;
		AchievementRewards_ = _1.AchievementRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionFinishAck Clone()
	{
		return new UnrealSeaBattleSectionFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaBattleSectionFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaBattleSectionFinishAck _1)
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
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
		num ^= Rewards_.GetHashCode();
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsWin);
		}
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (ActivityId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ActivityId);
		}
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaBattleSectionFinishAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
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
			Rewards_.Add(_1.Rewards_);
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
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
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				IsWin = _1.ReadBool();
				break;
			case 32u:
			case 34u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 42u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 48u:
				ActivityId = _1.ReadInt32();
				break;
			case 58u:
				AchievementRewards_.AddEntriesFrom(_1, _repeated_AchievementRewards_codec);
				break;
			}
		}
	}
}
