using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBossChallengeEntryInfo : IMessage<ConfigDataBossChallengeEntryInfo>, IMessage, IEquatable<ConfigDataBossChallengeEntryInfo>, IDeepCloneable<ConfigDataBossChallengeEntryInfo>
{
	public List<ConfigDataBossChallengeRewardInfo> ScoreRewardInfos = new List<ConfigDataBossChallengeRewardInfo>();

	private static readonly MessageParser<ConfigDataBossChallengeEntryInfo> _parser = new MessageParser<ConfigDataBossChallengeEntryInfo>(() => new ConfigDataBossChallengeEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DescFieldNumber = 3;

	private string Desc_ = "";

	public const int ModeTypeFieldNumber = 4;

	private BossChallengeModeType ModeType_;

	public const int StartTimeStrFieldNumber = 5;

	private string StartTimeStr_ = "";

	public const int EndTimeStrFieldNumber = 6;

	private string EndTimeStr_ = "";

	public const int UIFieldNumber = 7;

	private BossChallengeUI UI_;

	public const int EquipSeparatorTypeFieldNumber = 8;

	private EquipSeparatorType EquipSeparatorType_;

	public const int StoreIDFieldNumber = 9;

	private int StoreID_;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBossChallengeEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBossChallengeEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public BossChallengeModeType ModeType
	{
		get
		{
			return ModeType_;
		}
		set
		{
			ModeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTimeStr
	{
		get
		{
			return StartTimeStr_;
		}
		set
		{
			StartTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndTimeStr
	{
		get
		{
			return EndTimeStr_;
		}
		set
		{
			EndTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public BossChallengeUI UI
	{
		get
		{
			return UI_;
		}
		set
		{
			UI_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EquipSeparatorType EquipSeparatorType
	{
		get
		{
			return EquipSeparatorType_;
		}
		set
		{
			EquipSeparatorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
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

	public bool IsChineseStyle()
	{
		return ModeType == BossChallengeModeType.BossChallengeModeType_ChineseStyle;
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeEntryInfo(ConfigDataBossChallengeEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Desc_ = p1.Desc_;
		ModeType_ = p1.ModeType_;
		StartTimeStr_ = p1.StartTimeStr_;
		EndTimeStr_ = p1.EndTimeStr_;
		UI_ = p1.UI_;
		EquipSeparatorType_ = p1.EquipSeparatorType_;
		StoreID_ = p1.StoreID_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeEntryInfo Clone()
	{
		return new ConfigDataBossChallengeEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBossChallengeEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeEntryInfo p1)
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
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (ModeType != p1.ModeType)
		{
			return false;
		}
		if (StartTimeStr != p1.StartTimeStr)
		{
			return false;
		}
		if (EndTimeStr != p1.EndTimeStr)
		{
			return false;
		}
		if (UI != p1.UI)
		{
			return false;
		}
		if (EquipSeparatorType != p1.EquipSeparatorType)
		{
			return false;
		}
		if (StoreID != p1.StoreID)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (ModeType != BossChallengeModeType.BossChallengeModeType_NONE)
		{
			num ^= ModeType.GetHashCode();
		}
		if (StartTimeStr.Length != 0)
		{
			num ^= StartTimeStr.GetHashCode();
		}
		if (EndTimeStr.Length != 0)
		{
			num ^= EndTimeStr.GetHashCode();
		}
		if (UI != BossChallengeUI.BossChallengeUI_Default)
		{
			num ^= UI.GetHashCode();
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= EquipSeparatorType.GetHashCode();
		}
		if (StoreID != 0)
		{
			num ^= StoreID.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Desc);
		}
		if (ModeType != BossChallengeModeType.BossChallengeModeType_NONE)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ModeType);
		}
		if (StartTimeStr.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(EndTimeStr);
		}
		if (UI != BossChallengeUI.BossChallengeUI_Default)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)UI);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)EquipSeparatorType);
		}
		if (StoreID != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(StoreID);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NameStrKey);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (ModeType != BossChallengeModeType.BossChallengeModeType_NONE)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ModeType);
		}
		if (StartTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTimeStr);
		}
		if (EndTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndTimeStr);
		}
		if (UI != BossChallengeUI.BossChallengeUI_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UI);
		}
		if (EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EquipSeparatorType);
		}
		if (StoreID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreID);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBossChallengeEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Desc.Length != 0)
			{
				Desc = p1.Desc;
			}
			if (p1.ModeType != BossChallengeModeType.BossChallengeModeType_NONE)
			{
				ModeType = p1.ModeType;
			}
			if (p1.StartTimeStr.Length != 0)
			{
				StartTimeStr = p1.StartTimeStr;
			}
			if (p1.EndTimeStr.Length != 0)
			{
				EndTimeStr = p1.EndTimeStr;
			}
			if (p1.UI != BossChallengeUI.BossChallengeUI_Default)
			{
				UI = p1.UI;
			}
			if (p1.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorType = p1.EquipSeparatorType;
			}
			if (p1.StoreID != 0)
			{
				StoreID = p1.StoreID;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				Desc = string.Intern(p1.ReadString());
				break;
			case 32u:
				ModeType_ = (BossChallengeModeType)p1.ReadEnum();
				break;
			case 42u:
				StartTimeStr = string.Intern(p1.ReadString());
				break;
			case 50u:
				EndTimeStr = string.Intern(p1.ReadString());
				break;
			case 56u:
				UI_ = (BossChallengeUI)p1.ReadEnum();
				break;
			case 64u:
				EquipSeparatorType_ = (EquipSeparatorType)p1.ReadEnum();
				break;
			case 72u:
				StoreID = p1.ReadInt32();
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
