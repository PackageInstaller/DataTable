using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterListStarInfo : IMessage<ProCharacterListStarInfo>, IMessage, IEquatable<ProCharacterListStarInfo>, IDeepCloneable<ProCharacterListStarInfo>
{
	private static readonly MessageParser<ProCharacterListStarInfo> _parser = new MessageParser<ProCharacterListStarInfo>(() => new ProCharacterListStarInfo());

	private UnknownFieldSet _unknownFields;

	public const int StargazingInfosFieldNumber = 1;

	private static readonly FieldCodec<ProCharacterStargazingStepInfo> _repeated_StargazingInfos_codec = FieldCodec.ForMessage(10u, ProCharacterStargazingStepInfo.Parser);

	private readonly RepeatedField<ProCharacterStargazingStepInfo> StargazingInfos_ = new RepeatedField<ProCharacterStargazingStepInfo>();

	public const int AchievementInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCharacterAchievementInfo> _repeated_AchievementInfos_codec = FieldCodec.ForMessage(18u, ProCharacterAchievementInfo.Parser);

	private readonly RepeatedField<ProCharacterAchievementInfo> AchievementInfos_ = new RepeatedField<ProCharacterAchievementInfo>();

	public const int CollectionRewardFieldNumber = 4;

	private bool CollectionReward_;

	public const int FootprintFieldNumber = 5;

	private int Footprint_;

	public const int StargazingLevelRewardStatusFieldNumber = 6;

	private static readonly FieldCodec<ProInt2BoolPair> _repeated_StargazingLevelRewardStatus_codec = FieldCodec.ForMessage(50u, ProInt2BoolPair.Parser);

	private readonly RepeatedField<ProInt2BoolPair> StargazingLevelRewardStatus_ = new RepeatedField<ProInt2BoolPair>();

	public const int BigStarStepInfosFieldNumber = 7;

	private static readonly FieldCodec<ProCharacterStargazingStepInfo> _repeated_BigStarStepInfos_codec = FieldCodec.ForMessage(58u, ProCharacterStargazingStepInfo.Parser);

	private readonly RepeatedField<ProCharacterStargazingStepInfo> BigStarStepInfos_ = new RepeatedField<ProCharacterStargazingStepInfo>();

	public const int SelectBigStarStepIdFieldNumber = 8;

	private int SelectBigStarStepId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterListStarInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterStargazingStepInfo> StargazingInfos => StargazingInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterAchievementInfo> AchievementInfos => AchievementInfos_;

	[DebuggerNonUserCode]
	public bool CollectionReward
	{
		get
		{
			return CollectionReward_;
		}
		set
		{
			CollectionReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Footprint
	{
		get
		{
			return Footprint_;
		}
		set
		{
			Footprint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInt2BoolPair> StargazingLevelRewardStatus => StargazingLevelRewardStatus_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterStargazingStepInfo> BigStarStepInfos => BigStarStepInfos_;

	[DebuggerNonUserCode]
	public int SelectBigStarStepId
	{
		get
		{
			return SelectBigStarStepId_;
		}
		set
		{
			SelectBigStarStepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterListStarInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterListStarInfo(ProCharacterListStarInfo _1)
		: this()
	{
		StargazingInfos_ = _1.StargazingInfos_.Clone();
		AchievementInfos_ = _1.AchievementInfos_.Clone();
		CollectionReward_ = _1.CollectionReward_;
		Footprint_ = _1.Footprint_;
		StargazingLevelRewardStatus_ = _1.StargazingLevelRewardStatus_.Clone();
		BigStarStepInfos_ = _1.BigStarStepInfos_.Clone();
		SelectBigStarStepId_ = _1.SelectBigStarStepId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterListStarInfo Clone()
	{
		return new ProCharacterListStarInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterListStarInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterListStarInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!StargazingInfos_.Equals(_1.StargazingInfos_))
		{
			return false;
		}
		if (!AchievementInfos_.Equals(_1.AchievementInfos_))
		{
			return false;
		}
		if (CollectionReward != _1.CollectionReward)
		{
			return false;
		}
		if (Footprint != _1.Footprint)
		{
			return false;
		}
		if (!StargazingLevelRewardStatus_.Equals(_1.StargazingLevelRewardStatus_))
		{
			return false;
		}
		if (!BigStarStepInfos_.Equals(_1.BigStarStepInfos_))
		{
			return false;
		}
		if (SelectBigStarStepId != _1.SelectBigStarStepId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= StargazingInfos_.GetHashCode();
		num ^= AchievementInfos_.GetHashCode();
		if (CollectionReward)
		{
			num ^= CollectionReward.GetHashCode();
		}
		if (Footprint != 0)
		{
			num ^= Footprint.GetHashCode();
		}
		num ^= StargazingLevelRewardStatus_.GetHashCode();
		num ^= BigStarStepInfos_.GetHashCode();
		if (SelectBigStarStepId != 0)
		{
			num ^= SelectBigStarStepId.GetHashCode();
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
		StargazingInfos_.WriteTo(_1, _repeated_StargazingInfos_codec);
		AchievementInfos_.WriteTo(_1, _repeated_AchievementInfos_codec);
		if (CollectionReward)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(CollectionReward);
		}
		if (Footprint != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Footprint);
		}
		StargazingLevelRewardStatus_.WriteTo(_1, _repeated_StargazingLevelRewardStatus_codec);
		BigStarStepInfos_.WriteTo(_1, _repeated_BigStarStepInfos_codec);
		if (SelectBigStarStepId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SelectBigStarStepId);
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
		num += StargazingInfos_.CalculateSize(_repeated_StargazingInfos_codec);
		num += AchievementInfos_.CalculateSize(_repeated_AchievementInfos_codec);
		if (CollectionReward)
		{
			num += 2;
		}
		if (Footprint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Footprint);
		}
		num += StargazingLevelRewardStatus_.CalculateSize(_repeated_StargazingLevelRewardStatus_codec);
		num += BigStarStepInfos_.CalculateSize(_repeated_BigStarStepInfos_codec);
		if (SelectBigStarStepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectBigStarStepId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterListStarInfo _1)
	{
		if (_1 != null)
		{
			StargazingInfos_.Add(_1.StargazingInfos_);
			AchievementInfos_.Add(_1.AchievementInfos_);
			if (_1.CollectionReward)
			{
				CollectionReward = _1.CollectionReward;
			}
			if (_1.Footprint != 0)
			{
				Footprint = _1.Footprint;
			}
			StargazingLevelRewardStatus_.Add(_1.StargazingLevelRewardStatus_);
			BigStarStepInfos_.Add(_1.BigStarStepInfos_);
			if (_1.SelectBigStarStepId != 0)
			{
				SelectBigStarStepId = _1.SelectBigStarStepId;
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
			case 10u:
				StargazingInfos_.AddEntriesFrom(_1, _repeated_StargazingInfos_codec);
				break;
			case 18u:
				AchievementInfos_.AddEntriesFrom(_1, _repeated_AchievementInfos_codec);
				break;
			case 32u:
				CollectionReward = _1.ReadBool();
				break;
			case 40u:
				Footprint = _1.ReadInt32();
				break;
			case 50u:
				StargazingLevelRewardStatus_.AddEntriesFrom(_1, _repeated_StargazingLevelRewardStatus_codec);
				break;
			case 58u:
				BigStarStepInfos_.AddEntriesFrom(_1, _repeated_BigStarStepInfos_codec);
				break;
			case 64u:
				SelectBigStarStepId = _1.ReadInt32();
				break;
			}
		}
	}
}
