using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSwordCompetitionPointInfo : IMessage<ConfigDataSwordCompetitionPointInfo>, IMessage, IEquatable<ConfigDataSwordCompetitionPointInfo>, IDeepCloneable<ConfigDataSwordCompetitionPointInfo>
{
	private static readonly MessageParser<ConfigDataSwordCompetitionPointInfo> _parser = new MessageParser<ConfigDataSwordCompetitionPointInfo>(() => new ConfigDataSwordCompetitionPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int NameNumsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_NameNums_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> NameNums_ = CommonFields.DefaultInts;

	public const int UnlockPointIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UnlockPointIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> UnlockPointIds_ = CommonFields.DefaultInts;

	public const int SwordCompetitionTypeFieldNumber = 6;

	private SwordCompetitionType SwordCompetitionType_;

	public const int HeadImageFieldNumber = 7;

	private string HeadImage_ = "";

	public const int PointStateFieldNumber = 8;

	private string PointState_ = "";

	public const int SwordCompetitionBattleIdFieldNumber = 9;

	private int SwordCompetitionBattleId_;

	public const int DialogPointIdFieldNumber = 10;

	private int DialogPointId_;

	public const int DialogPointRewardDropIdFieldNumber = 11;

	private int DialogPointRewardDropId_;

	public const int DialogBeforeIdFieldNumber = 12;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 13;

	private int DialogAfterId_;

	public const int LoadInVideoIdFieldNumber = 14;

	private int LoadInVideoId_;

	public const int LoadOutVideoIdFieldNumber = 15;

	private int LoadOutVideoId_;

	public const int NameStrKeyFieldNumber = 16;

	private string NameStrKey_ = "";

	public ConfigDataSwordCompetitionChapterInfo BelongChapterInfo { get; set; }

	public int PrePointId { get; set; }

	public ConfigDataSwordCompetitionBattleInfo BattleInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSwordCompetitionPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSwordCompetitionPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NameNums => NameNums_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockPointIds => UnlockPointIds_;

	[DebuggerNonUserCode]
	public SwordCompetitionType SwordCompetitionType
	{
		get
		{
			return SwordCompetitionType_;
		}
		set
		{
			SwordCompetitionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeadImage
	{
		get
		{
			return HeadImage_;
		}
		set
		{
			HeadImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PointState
	{
		get
		{
			return PointState_;
		}
		set
		{
			PointState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SwordCompetitionBattleId
	{
		get
		{
			return SwordCompetitionBattleId_;
		}
		set
		{
			SwordCompetitionBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogPointId
	{
		get
		{
			return DialogPointId_;
		}
		set
		{
			DialogPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogPointRewardDropId
	{
		get
		{
			return DialogPointRewardDropId_;
		}
		set
		{
			DialogPointRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoadInVideoId
	{
		get
		{
			return LoadInVideoId_;
		}
		set
		{
			LoadInVideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoadOutVideoId
	{
		get
		{
			return LoadOutVideoId_;
		}
		set
		{
			LoadOutVideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionPointInfo(ConfigDataSwordCompetitionPointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		NameNums_ = _1.NameNums_.Clone();
		UnlockPointIds_ = _1.UnlockPointIds_.Clone();
		SwordCompetitionType_ = _1.SwordCompetitionType_;
		HeadImage_ = _1.HeadImage_;
		PointState_ = _1.PointState_;
		SwordCompetitionBattleId_ = _1.SwordCompetitionBattleId_;
		DialogPointId_ = _1.DialogPointId_;
		DialogPointRewardDropId_ = _1.DialogPointRewardDropId_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogAfterId_ = _1.DialogAfterId_;
		LoadInVideoId_ = _1.LoadInVideoId_;
		LoadOutVideoId_ = _1.LoadOutVideoId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionPointInfo Clone()
	{
		return new ConfigDataSwordCompetitionPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSwordCompetitionPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (!NameNums_.Equals(_1.NameNums_))
		{
			return false;
		}
		if (!UnlockPointIds_.Equals(_1.UnlockPointIds_))
		{
			return false;
		}
		if (SwordCompetitionType != _1.SwordCompetitionType)
		{
			return false;
		}
		if (HeadImage != _1.HeadImage)
		{
			return false;
		}
		if (PointState != _1.PointState)
		{
			return false;
		}
		if (SwordCompetitionBattleId != _1.SwordCompetitionBattleId)
		{
			return false;
		}
		if (DialogPointId != _1.DialogPointId)
		{
			return false;
		}
		if (DialogPointRewardDropId != _1.DialogPointRewardDropId)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != _1.DialogAfterId)
		{
			return false;
		}
		if (LoadInVideoId != _1.LoadInVideoId)
		{
			return false;
		}
		if (LoadOutVideoId != _1.LoadOutVideoId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		num ^= NameNums_.GetHashCode();
		num ^= UnlockPointIds_.GetHashCode();
		if (SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			num ^= SwordCompetitionType.GetHashCode();
		}
		if (HeadImage.Length != 0)
		{
			num ^= HeadImage.GetHashCode();
		}
		if (PointState.Length != 0)
		{
			num ^= PointState.GetHashCode();
		}
		if (SwordCompetitionBattleId != 0)
		{
			num ^= SwordCompetitionBattleId.GetHashCode();
		}
		if (DialogPointId != 0)
		{
			num ^= DialogPointId.GetHashCode();
		}
		if (DialogPointRewardDropId != 0)
		{
			num ^= DialogPointRewardDropId.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (LoadInVideoId != 0)
		{
			num ^= LoadInVideoId.GetHashCode();
		}
		if (LoadOutVideoId != 0)
		{
			num ^= LoadOutVideoId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		NameNums_.WriteTo(_1, _repeated_NameNums_codec);
		UnlockPointIds_.WriteTo(_1, _repeated_UnlockPointIds_codec);
		if (SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)SwordCompetitionType);
		}
		if (HeadImage.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(HeadImage);
		}
		if (PointState.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(PointState);
		}
		if (SwordCompetitionBattleId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SwordCompetitionBattleId);
		}
		if (DialogPointId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DialogPointId);
		}
		if (DialogPointRewardDropId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(DialogPointRewardDropId);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(DialogAfterId);
		}
		if (LoadInVideoId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(LoadInVideoId);
		}
		if (LoadOutVideoId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(LoadOutVideoId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(NameStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		num += NameNums_.CalculateSize(_repeated_NameNums_codec);
		num += UnlockPointIds_.CalculateSize(_repeated_UnlockPointIds_codec);
		if (SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SwordCompetitionType);
		}
		if (HeadImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadImage);
		}
		if (PointState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PointState);
		}
		if (SwordCompetitionBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SwordCompetitionBattleId);
		}
		if (DialogPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogPointId);
		}
		if (DialogPointRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogPointRewardDropId);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (LoadInVideoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadInVideoId);
		}
		if (LoadOutVideoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadOutVideoId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (NameNums_ == CommonFields.DefaultInts)
		{
			NameNums_ = CommonFields.TempInts;
			NameNums_.Add(_1.NameNums_);
			if (NameNums_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NameNums_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NameNums_.Add(_1.NameNums_);
		}
		if (UnlockPointIds_ == CommonFields.DefaultInts)
		{
			UnlockPointIds_ = CommonFields.TempInts;
			UnlockPointIds_.Add(_1.UnlockPointIds_);
			if (UnlockPointIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockPointIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockPointIds_.Add(_1.UnlockPointIds_);
		}
		if (_1.SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			SwordCompetitionType = _1.SwordCompetitionType;
		}
		if (_1.HeadImage.Length != 0)
		{
			HeadImage = _1.HeadImage;
		}
		if (_1.PointState.Length != 0)
		{
			PointState = _1.PointState;
		}
		if (_1.SwordCompetitionBattleId != 0)
		{
			SwordCompetitionBattleId = _1.SwordCompetitionBattleId;
		}
		if (_1.DialogPointId != 0)
		{
			DialogPointId = _1.DialogPointId;
		}
		if (_1.DialogPointRewardDropId != 0)
		{
			DialogPointRewardDropId = _1.DialogPointRewardDropId;
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (_1.DialogAfterId != 0)
		{
			DialogAfterId = _1.DialogAfterId;
		}
		if (_1.LoadInVideoId != 0)
		{
			LoadInVideoId = _1.LoadInVideoId;
		}
		if (_1.LoadOutVideoId != 0)
		{
			LoadOutVideoId = _1.LoadOutVideoId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (NameNums_ == CommonFields.DefaultInts)
				{
					NameNums_ = CommonFields.TempInts;
					NameNums_.AddEntriesFrom(_1, _repeated_NameNums_codec);
					if (NameNums_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NameNums_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NameNums_.AddEntriesFrom(_1, _repeated_NameNums_codec);
				}
				break;
			case 40u:
			case 42u:
				if (UnlockPointIds_ == CommonFields.DefaultInts)
				{
					UnlockPointIds_ = CommonFields.TempInts;
					UnlockPointIds_.AddEntriesFrom(_1, _repeated_UnlockPointIds_codec);
					if (UnlockPointIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockPointIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockPointIds_.AddEntriesFrom(_1, _repeated_UnlockPointIds_codec);
				}
				break;
			case 48u:
				SwordCompetitionType_ = (SwordCompetitionType)_1.ReadEnum();
				break;
			case 58u:
				HeadImage = string.Intern(_1.ReadString());
				break;
			case 66u:
				PointState = string.Intern(_1.ReadString());
				break;
			case 72u:
				SwordCompetitionBattleId = _1.ReadInt32();
				break;
			case 80u:
				DialogPointId = _1.ReadInt32();
				break;
			case 88u:
				DialogPointRewardDropId = _1.ReadInt32();
				break;
			case 96u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 104u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 112u:
				LoadInVideoId = _1.ReadInt32();
				break;
			case 120u:
				LoadOutVideoId = _1.ReadInt32();
				break;
			case 130u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
