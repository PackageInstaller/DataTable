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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string SectionDesc => ConfigDataUtils._0024Shb(SectionDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleSectionInfo(ConfigDataMoziBattleSectionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		ContentId_ = p1.ContentId_;
		UIimage_ = p1.UIimage_;
		Next_ = p1.Next_;
		DaysSinceFuncOpen_ = p1.DaysSinceFuncOpen_;
		UnlockUnits_ = p1.UnlockUnits_.Clone();
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		BattleSceneId_ = p1.BattleSceneId_;
		FirstCharExp_ = p1.FirstCharExp_;
		FirstPlayerExp_ = p1.FirstPlayerExp_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		CheckUI_ = p1.CheckUI_;
		NameStrKey_ = p1.NameStrKey_;
		SectionDescStrKey_ = p1.SectionDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBattleSectionInfo Clone()
	{
		return new ConfigDataMoziBattleSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziBattleSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBattleSectionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (ContentId != p1.ContentId)
		{
			return false;
		}
		if (UIimage != p1.UIimage)
		{
			return false;
		}
		if (Next != p1.Next)
		{
			return false;
		}
		if (DaysSinceFuncOpen != p1.DaysSinceFuncOpen)
		{
			return false;
		}
		if (!UnlockUnits_.Equals(p1.UnlockUnits_))
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (FirstEnergySuccess != p1.FirstEnergySuccess)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (FirstCharExp != p1.FirstCharExp)
		{
			return false;
		}
		if (FirstPlayerExp != p1.FirstPlayerExp)
		{
			return false;
		}
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (CheckUI != p1.CheckUI)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (SectionDescStrKey != p1.SectionDescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (ContentId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ContentId);
		}
		if (UIimage != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UIimage);
		}
		if (Next != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Next);
		}
		if (DaysSinceFuncOpen != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DaysSinceFuncOpen);
		}
		UnlockUnits_.WriteTo(p1, _repeated_UnlockUnits_codec);
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DialogAfterId);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(BattleSceneId);
		}
		if (FirstCharExp != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(FirstCharExp);
		}
		if (FirstPlayerExp != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(FirstPlayerExp);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(FirstRewardDropId);
		}
		if (CheckUI != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(CheckUI);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
		}
		if (SectionDescStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(SectionDescStrKey);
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
	public void MergeFrom(ConfigDataMoziBattleSectionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.ContentId != 0)
		{
			ContentId = p1.ContentId;
		}
		if (p1.UIimage != 0)
		{
			UIimage = p1.UIimage;
		}
		if (p1.Next != 0)
		{
			Next = p1.Next;
		}
		if (p1.DaysSinceFuncOpen != 0)
		{
			DaysSinceFuncOpen = p1.DaysSinceFuncOpen;
		}
		if (UnlockUnits_ == CommonFields.DefaultMoziBossUnitUnlockInfos)
		{
			UnlockUnits_ = CommonFields.TempMoziBossUnitUnlockInfos;
			UnlockUnits_.Add(p1.UnlockUnits_);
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
			UnlockUnits_.Add(p1.UnlockUnits_);
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = p1.FirstEnergySuccess;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.FirstCharExp != 0)
		{
			FirstCharExp = p1.FirstCharExp;
		}
		if (p1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = p1.FirstPlayerExp;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (p1.CheckUI != 0)
		{
			CheckUI = p1.CheckUI;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.SectionDescStrKey.Length != 0)
		{
			SectionDescStrKey = p1.SectionDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				ContentId = p1.ReadInt32();
				break;
			case 40u:
				UIimage = p1.ReadInt32();
				break;
			case 48u:
				Next = p1.ReadInt32();
				break;
			case 56u:
				DaysSinceFuncOpen = p1.ReadInt32();
				break;
			case 66u:
				if (UnlockUnits_ == CommonFields.DefaultMoziBossUnitUnlockInfos)
				{
					UnlockUnits_ = CommonFields.TempMoziBossUnitUnlockInfos;
					UnlockUnits_.AddEntriesFrom(p1, _repeated_UnlockUnits_codec);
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
					UnlockUnits_.AddEntriesFrom(p1, _repeated_UnlockUnits_codec);
				}
				break;
			case 72u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 80u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 88u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 96u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 104u:
				FirstCharExp = p1.ReadInt32();
				break;
			case 112u:
				FirstPlayerExp = p1.ReadInt32();
				break;
			case 120u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 128u:
				CheckUI = p1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 146u:
				SectionDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
