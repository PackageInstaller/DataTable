using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziBattleSectionInfo : IMessage<ConfigDataMoziBattleSectionInfo>, IMessage, IEquatable<ConfigDataMoziBattleSectionInfo>, IDeepCloneable<ConfigDataMoziBattleSectionInfo>
{
	private static readonly MessageParser<ConfigDataMoziBattleSectionInfo> _parser = new MessageParser<ConfigDataMoziBattleSectionInfo>(() => new ConfigDataMoziBattleSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int ContentIdFieldNumber = 4;

	private int ContentId_;

	public const int UIimageFieldNumber = 5;

	private int UIimage_;

	public const int NextFieldNumber = 6;

	private int Next_;

	public const int DaysSinceFuncOpenFieldNumber = 7;

	private int DaysSinceFuncOpen_;

	public const int UnlockUnitsFieldNumber = 8;

	private static readonly FieldCodec<MoziBossUnitUnlockInfo> _repeated_UnlockUnits_codec = FieldCodec.ForMessage(66u, MoziBossUnitUnlockInfo.Parser);

	private RepeatedField<MoziBossUnitUnlockInfo> UnlockUnits_ = CommonFields.DefaultMoziBossUnitUnlockInfos;

	public const int DialogBeforeIdFieldNumber = 9;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 10;

	private int DialogAfterId_;

	public const int FirstEnergySuccessFieldNumber = 11;

	private int FirstEnergySuccess_;

	public const int BattleSceneIdFieldNumber = 12;

	private int BattleSceneId_;

	public const int FirstCharExpFieldNumber = 13;

	private int FirstCharExp_;

	public const int FirstPlayerExpFieldNumber = 14;

	private int FirstPlayerExp_;

	public const int FirstRewardDropIdFieldNumber = 15;

	private int FirstRewardDropId_;

	public const int CheckUIFieldNumber = 16;

	private int CheckUI_;

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	public const int SectionDescStrKeyFieldNumber = 18;

	private string SectionDescStrKey_ = "";

	public ConfigDataMoziContent Belong { get; set; }

	public ConfigDataMoziBattleSectionInfo PreSection { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziBattleSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziBattleSectionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ContentId
	{
		get
		{
			return ContentId_;
		}
		set
		{
			ContentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UIimage
	{
		get
		{
			return UIimage_;
		}
		set
		{
			UIimage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Next
	{
		get
		{
			return Next_;
		}
		set
		{
			Next_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DaysSinceFuncOpen
	{
		get
		{
			return DaysSinceFuncOpen_;
		}
		set
		{
			DaysSinceFuncOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MoziBossUnitUnlockInfo> UnlockUnits => UnlockUnits_;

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
	public int FirstEnergySuccess
	{
		get
		{
			return FirstEnergySuccess_;
		}
		set
		{
			FirstEnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstCharExp
	{
		get
		{
			return FirstCharExp_;
		}
		set
		{
			FirstCharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPlayerExp
	{
		get
		{
			return FirstPlayerExp_;
		}
		set
		{
			FirstPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CheckUI
	{
		get
		{
			return CheckUI_;
		}
		set
		{
			CheckUI_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string SectionDescStrKey
	{
		get
		{
			return SectionDescStrKey_;
		}
		set
		{
			SectionDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SectionDesc => ConfigDataUtils._0024kGb(SectionDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleSectionInfo(ConfigDataMoziBattleSectionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		ContentId_ = _1.ContentId_;
		UIimage_ = _1.UIimage_;
		Next_ = _1.Next_;
		DaysSinceFuncOpen_ = _1.DaysSinceFuncOpen_;
		UnlockUnits_ = _1.UnlockUnits_.Clone();
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogAfterId_ = _1.DialogAfterId_;
		FirstEnergySuccess_ = _1.FirstEnergySuccess_;
		BattleSceneId_ = _1.BattleSceneId_;
		FirstCharExp_ = _1.FirstCharExp_;
		FirstPlayerExp_ = _1.FirstPlayerExp_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		CheckUI_ = _1.CheckUI_;
		NameStrKey_ = _1.NameStrKey_;
		SectionDescStrKey_ = _1.SectionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleSectionInfo Clone()
	{
		return new ConfigDataMoziBattleSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziBattleSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBattleSectionInfo _1)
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
		if (ContentId != _1.ContentId)
		{
			return false;
		}
		if (UIimage != _1.UIimage)
		{
			return false;
		}
		if (Next != _1.Next)
		{
			return false;
		}
		if (DaysSinceFuncOpen != _1.DaysSinceFuncOpen)
		{
			return false;
		}
		if (!UnlockUnits_.Equals(_1.UnlockUnits_))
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
		if (FirstEnergySuccess != _1.FirstEnergySuccess)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (FirstCharExp != _1.FirstCharExp)
		{
			return false;
		}
		if (FirstPlayerExp != _1.FirstPlayerExp)
		{
			return false;
		}
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (CheckUI != _1.CheckUI)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (SectionDescStrKey != _1.SectionDescStrKey)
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
		if (ContentId != 0)
		{
			num ^= ContentId.GetHashCode();
		}
		if (UIimage != 0)
		{
			num ^= UIimage.GetHashCode();
		}
		if (Next != 0)
		{
			num ^= Next.GetHashCode();
		}
		if (DaysSinceFuncOpen != 0)
		{
			num ^= DaysSinceFuncOpen.GetHashCode();
		}
		num ^= UnlockUnits_.GetHashCode();
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (FirstEnergySuccess != 0)
		{
			num ^= FirstEnergySuccess.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (FirstCharExp != 0)
		{
			num ^= FirstCharExp.GetHashCode();
		}
		if (FirstPlayerExp != 0)
		{
			num ^= FirstPlayerExp.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		if (CheckUI != 0)
		{
			num ^= CheckUI.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (SectionDescStrKey.Length != 0)
		{
			num ^= SectionDescStrKey.GetHashCode();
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
		if (ContentId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ContentId);
		}
		if (UIimage != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UIimage);
		}
		if (Next != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Next);
		}
		if (DaysSinceFuncOpen != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DaysSinceFuncOpen);
		}
		UnlockUnits_.WriteTo(_1, _repeated_UnlockUnits_codec);
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DialogAfterId);
		}
		if (FirstEnergySuccess != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FirstEnergySuccess);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(BattleSceneId);
		}
		if (FirstCharExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(FirstCharExp);
		}
		if (FirstPlayerExp != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(FirstPlayerExp);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (CheckUI != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(CheckUI);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
		}
		if (SectionDescStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(SectionDescStrKey);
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
		if (ContentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContentId);
		}
		if (UIimage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UIimage);
		}
		if (Next != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Next);
		}
		if (DaysSinceFuncOpen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DaysSinceFuncOpen);
		}
		num += UnlockUnits_.CalculateSize(_repeated_UnlockUnits_codec);
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (FirstEnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEnergySuccess);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (FirstCharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharExp);
		}
		if (FirstPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExp);
		}
		if (FirstRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (CheckUI != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CheckUI);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (SectionDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SectionDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziBattleSectionInfo _1)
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
		if (_1.ContentId != 0)
		{
			ContentId = _1.ContentId;
		}
		if (_1.UIimage != 0)
		{
			UIimage = _1.UIimage;
		}
		if (_1.Next != 0)
		{
			Next = _1.Next;
		}
		if (_1.DaysSinceFuncOpen != 0)
		{
			DaysSinceFuncOpen = _1.DaysSinceFuncOpen;
		}
		if (UnlockUnits_ == CommonFields.DefaultMoziBossUnitUnlockInfos)
		{
			UnlockUnits_ = CommonFields.TempMoziBossUnitUnlockInfos;
			UnlockUnits_.Add(_1.UnlockUnits_);
			if (UnlockUnits_.Count != 0)
			{
				CommonFields.TempMoziBossUnitUnlockInfos = new RepeatedField<MoziBossUnitUnlockInfo>();
			}
			else
			{
				UnlockUnits_ = CommonFields.DefaultMoziBossUnitUnlockInfos;
			}
		}
		else
		{
			UnlockUnits_.Add(_1.UnlockUnits_);
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (_1.DialogAfterId != 0)
		{
			DialogAfterId = _1.DialogAfterId;
		}
		if (_1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = _1.FirstEnergySuccess;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.FirstCharExp != 0)
		{
			FirstCharExp = _1.FirstCharExp;
		}
		if (_1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = _1.FirstPlayerExp;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (_1.CheckUI != 0)
		{
			CheckUI = _1.CheckUI;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.SectionDescStrKey.Length != 0)
		{
			SectionDescStrKey = _1.SectionDescStrKey;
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
				ContentId = _1.ReadInt32();
				break;
			case 40u:
				UIimage = _1.ReadInt32();
				break;
			case 48u:
				Next = _1.ReadInt32();
				break;
			case 56u:
				DaysSinceFuncOpen = _1.ReadInt32();
				break;
			case 66u:
				if (UnlockUnits_ == CommonFields.DefaultMoziBossUnitUnlockInfos)
				{
					UnlockUnits_ = CommonFields.TempMoziBossUnitUnlockInfos;
					UnlockUnits_.AddEntriesFrom(_1, _repeated_UnlockUnits_codec);
					if (UnlockUnits_.Count != 0)
					{
						CommonFields.TempMoziBossUnitUnlockInfos = new RepeatedField<MoziBossUnitUnlockInfo>();
					}
					else
					{
						UnlockUnits_ = CommonFields.DefaultMoziBossUnitUnlockInfos;
					}
				}
				else
				{
					UnlockUnits_.AddEntriesFrom(_1, _repeated_UnlockUnits_codec);
				}
				break;
			case 72u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 80u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 88u:
				FirstEnergySuccess = _1.ReadInt32();
				break;
			case 96u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 104u:
				FirstCharExp = _1.ReadInt32();
				break;
			case 112u:
				FirstPlayerExp = _1.ReadInt32();
				break;
			case 120u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 128u:
				CheckUI = _1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				SectionDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
