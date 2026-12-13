using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CampDataSectionNtf : IMessage<CampDataSectionNtf>, IMessage, IEquatable<CampDataSectionNtf>, IDeepCloneable<CampDataSectionNtf>
{
	private static readonly MessageParser<CampDataSectionNtf> _parser = new MessageParser<CampDataSectionNtf>(() => new CampDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int PlayerLevelFieldNumber = 2;

	private int PlayerLevel_;

	public const int PlayerExpFieldNumber = 3;

	private int PlayerExp_;

	public const int StageId2PlayedTimesFieldNumber = 4;

	private static readonly FieldCodec<ProDictionary> _repeated_StageId2PlayedTimes_codec = FieldCodec.ForMessage(34u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> StageId2PlayedTimes_ = new RepeatedField<ProDictionary>();

	public const int OperateInCampBitsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_OperateInCampBits_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> OperateInCampBits_ = new RepeatedField<int>();

	public const int OperateInCampId2IndexFieldNumber = 6;

	private static readonly FieldCodec<ProDictionary> _repeated_OperateInCampId2Index_codec = FieldCodec.ForMessage(50u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> OperateInCampId2Index_ = new RepeatedField<ProDictionary>();

	public const int CharInCampGroupFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_CharInCampGroup_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> CharInCampGroup_ = new RepeatedField<int>();

	public const int RewardReceivedCampGroupFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_RewardReceivedCampGroup_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> RewardReceivedCampGroup_ = new RepeatedField<int>();

	public const int SelectedCampIdFieldNumber = 9;

	private int SelectedCampId_;

	public const int UnlockCampIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_UnlockCampIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> UnlockCampIds_ = new RepeatedField<int>();

	public const int CurrentMusicIdFieldNumber = 11;

	private int CurrentMusicId_;

	[DebuggerNonUserCode]
	public static MessageParser<CampDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerLevel
	{
		get
		{
			return PlayerLevel_;
		}
		set
		{
			PlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> StageId2PlayedTimes => StageId2PlayedTimes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OperateInCampBits => OperateInCampBits_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> OperateInCampId2Index => OperateInCampId2Index_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CharInCampGroup => CharInCampGroup_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardReceivedCampGroup => RewardReceivedCampGroup_;

	[DebuggerNonUserCode]
	public int SelectedCampId
	{
		get
		{
			return SelectedCampId_;
		}
		set
		{
			SelectedCampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockCampIds => UnlockCampIds_;

	[DebuggerNonUserCode]
	public int CurrentMusicId
	{
		get
		{
			return CurrentMusicId_;
		}
		set
		{
			CurrentMusicId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CampDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CampDataSectionNtf(CampDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		PlayerLevel_ = _1.PlayerLevel_;
		PlayerExp_ = _1.PlayerExp_;
		StageId2PlayedTimes_ = _1.StageId2PlayedTimes_.Clone();
		OperateInCampBits_ = _1.OperateInCampBits_.Clone();
		OperateInCampId2Index_ = _1.OperateInCampId2Index_.Clone();
		CharInCampGroup_ = _1.CharInCampGroup_.Clone();
		RewardReceivedCampGroup_ = _1.RewardReceivedCampGroup_.Clone();
		SelectedCampId_ = _1.SelectedCampId_;
		UnlockCampIds_ = _1.UnlockCampIds_.Clone();
		CurrentMusicId_ = _1.CurrentMusicId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CampDataSectionNtf Clone()
	{
		return new CampDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CampDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CampDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (PlayerLevel != _1.PlayerLevel)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (!StageId2PlayedTimes_.Equals(_1.StageId2PlayedTimes_))
		{
			return false;
		}
		if (!OperateInCampBits_.Equals(_1.OperateInCampBits_))
		{
			return false;
		}
		if (!OperateInCampId2Index_.Equals(_1.OperateInCampId2Index_))
		{
			return false;
		}
		if (!CharInCampGroup_.Equals(_1.CharInCampGroup_))
		{
			return false;
		}
		if (!RewardReceivedCampGroup_.Equals(_1.RewardReceivedCampGroup_))
		{
			return false;
		}
		if (SelectedCampId != _1.SelectedCampId)
		{
			return false;
		}
		if (!UnlockCampIds_.Equals(_1.UnlockCampIds_))
		{
			return false;
		}
		if (CurrentMusicId != _1.CurrentMusicId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (PlayerLevel != 0)
		{
			num ^= PlayerLevel.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		num ^= StageId2PlayedTimes_.GetHashCode();
		num ^= OperateInCampBits_.GetHashCode();
		num ^= OperateInCampId2Index_.GetHashCode();
		num ^= CharInCampGroup_.GetHashCode();
		num ^= RewardReceivedCampGroup_.GetHashCode();
		if (SelectedCampId != 0)
		{
			num ^= SelectedCampId.GetHashCode();
		}
		num ^= UnlockCampIds_.GetHashCode();
		if (CurrentMusicId != 0)
		{
			num ^= CurrentMusicId.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (PlayerLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PlayerLevel);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayerExp);
		}
		StageId2PlayedTimes_.WriteTo(_1, _repeated_StageId2PlayedTimes_codec);
		OperateInCampBits_.WriteTo(_1, _repeated_OperateInCampBits_codec);
		OperateInCampId2Index_.WriteTo(_1, _repeated_OperateInCampId2Index_codec);
		CharInCampGroup_.WriteTo(_1, _repeated_CharInCampGroup_codec);
		RewardReceivedCampGroup_.WriteTo(_1, _repeated_RewardReceivedCampGroup_codec);
		if (SelectedCampId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SelectedCampId);
		}
		UnlockCampIds_.WriteTo(_1, _repeated_UnlockCampIds_codec);
		if (CurrentMusicId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CurrentMusicId);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (PlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerLevel);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		num += StageId2PlayedTimes_.CalculateSize(_repeated_StageId2PlayedTimes_codec);
		num += OperateInCampBits_.CalculateSize(_repeated_OperateInCampBits_codec);
		num += OperateInCampId2Index_.CalculateSize(_repeated_OperateInCampId2Index_codec);
		num += CharInCampGroup_.CalculateSize(_repeated_CharInCampGroup_codec);
		num += RewardReceivedCampGroup_.CalculateSize(_repeated_RewardReceivedCampGroup_codec);
		if (SelectedCampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedCampId);
		}
		num += UnlockCampIds_.CalculateSize(_repeated_UnlockCampIds_codec);
		if (CurrentMusicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentMusicId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CampDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.PlayerLevel != 0)
			{
				PlayerLevel = _1.PlayerLevel;
			}
			if (_1.PlayerExp != 0)
			{
				PlayerExp = _1.PlayerExp;
			}
			StageId2PlayedTimes_.Add(_1.StageId2PlayedTimes_);
			OperateInCampBits_.Add(_1.OperateInCampBits_);
			OperateInCampId2Index_.Add(_1.OperateInCampId2Index_);
			CharInCampGroup_.Add(_1.CharInCampGroup_);
			RewardReceivedCampGroup_.Add(_1.RewardReceivedCampGroup_);
			if (_1.SelectedCampId != 0)
			{
				SelectedCampId = _1.SelectedCampId;
			}
			UnlockCampIds_.Add(_1.UnlockCampIds_);
			if (_1.CurrentMusicId != 0)
			{
				CurrentMusicId = _1.CurrentMusicId;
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
				Version = _1.ReadInt32();
				break;
			case 16u:
				PlayerLevel = _1.ReadInt32();
				break;
			case 24u:
				PlayerExp = _1.ReadInt32();
				break;
			case 34u:
				StageId2PlayedTimes_.AddEntriesFrom(_1, _repeated_StageId2PlayedTimes_codec);
				break;
			case 40u:
			case 42u:
				OperateInCampBits_.AddEntriesFrom(_1, _repeated_OperateInCampBits_codec);
				break;
			case 50u:
				OperateInCampId2Index_.AddEntriesFrom(_1, _repeated_OperateInCampId2Index_codec);
				break;
			case 56u:
			case 58u:
				CharInCampGroup_.AddEntriesFrom(_1, _repeated_CharInCampGroup_codec);
				break;
			case 64u:
			case 66u:
				RewardReceivedCampGroup_.AddEntriesFrom(_1, _repeated_RewardReceivedCampGroup_codec);
				break;
			case 72u:
				SelectedCampId = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				UnlockCampIds_.AddEntriesFrom(_1, _repeated_UnlockCampIds_codec);
				break;
			case 88u:
				CurrentMusicId = _1.ReadInt32();
				break;
			}
		}
	}
}
