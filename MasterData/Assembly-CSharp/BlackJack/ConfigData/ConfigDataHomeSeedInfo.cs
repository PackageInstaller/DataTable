using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeSeedInfo : IMessage<ConfigDataHomeSeedInfo>, IMessage, IEquatable<ConfigDataHomeSeedInfo>, IDeepCloneable<ConfigDataHomeSeedInfo>
{
	private static readonly MessageParser<ConfigDataHomeSeedInfo> _parser = new MessageParser<ConfigDataHomeSeedInfo>(() => new ConfigDataHomeSeedInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CompleteTimeFieldNumber = 3;

	private int CompleteTime_;

	public const int ProduceFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_Produce_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Produce_ = CommonFields.DefaultItemInfos;

	public const int Produce2FieldNumber = 5;

	private int Produce2_;

	public const int SoilIconFieldNumber = 6;

	private string SoilIcon_ = "";

	public const int SeedingIconFieldNumber = 7;

	private string SeedingIcon_ = "";

	public const int RipeIconFieldNumber = 8;

	private string RipeIcon_ = "";

	public const int SeedIconFieldNumber = 9;

	private string SeedIcon_ = "";

	public const int SeedTypeFieldNumber = 10;

	private SeedType SeedType_;

	public const int PercentageFieldNumber = 11;

	private int Percentage_;

	public const int SeedItemIDFieldNumber = 12;

	private int SeedItemID_;

	public const int SeedEventsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_SeedEvents_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> SeedEvents_ = CommonFields.DefaultInts;

	public const int IsMutexWithAutoFieldNumber = 14;

	private bool IsMutexWithAuto_;

	public const int NameStrKeyFieldNumber = 15;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeSeedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeSeedInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CompleteTime
	{
		get
		{
			return CompleteTime_;
		}
		set
		{
			CompleteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Produce => Produce_;

	[DebuggerNonUserCode]
	public int Produce2
	{
		get
		{
			return Produce2_;
		}
		set
		{
			Produce2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SoilIcon
	{
		get
		{
			return SoilIcon_;
		}
		set
		{
			SoilIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeedingIcon
	{
		get
		{
			return SeedingIcon_;
		}
		set
		{
			SeedingIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RipeIcon
	{
		get
		{
			return RipeIcon_;
		}
		set
		{
			RipeIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SeedIcon
	{
		get
		{
			return SeedIcon_;
		}
		set
		{
			SeedIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SeedType SeedType
	{
		get
		{
			return SeedType_;
		}
		set
		{
			SeedType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Percentage
	{
		get
		{
			return Percentage_;
		}
		set
		{
			Percentage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeedItemID
	{
		get
		{
			return SeedItemID_;
		}
		set
		{
			SeedItemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SeedEvents => SeedEvents_;

	[DebuggerNonUserCode]
	public bool IsMutexWithAuto
	{
		get
		{
			return IsMutexWithAuto_;
		}
		set
		{
			IsMutexWithAuto_ = value;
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
	public ConfigDataHomeSeedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedInfo(ConfigDataHomeSeedInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CompleteTime_ = p1.CompleteTime_;
		Produce_ = p1.Produce_.Clone();
		Produce2_ = p1.Produce2_;
		SoilIcon_ = p1.SoilIcon_;
		SeedingIcon_ = p1.SeedingIcon_;
		RipeIcon_ = p1.RipeIcon_;
		SeedIcon_ = p1.SeedIcon_;
		SeedType_ = p1.SeedType_;
		Percentage_ = p1.Percentage_;
		SeedItemID_ = p1.SeedItemID_;
		SeedEvents_ = p1.SeedEvents_.Clone();
		IsMutexWithAuto_ = p1.IsMutexWithAuto_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedInfo Clone()
	{
		return new ConfigDataHomeSeedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeSeedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSeedInfo p1)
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
		if (CompleteTime != p1.CompleteTime)
		{
			return false;
		}
		if (!Produce_.Equals(p1.Produce_))
		{
			return false;
		}
		if (Produce2 != p1.Produce2)
		{
			return false;
		}
		if (SoilIcon != p1.SoilIcon)
		{
			return false;
		}
		if (SeedingIcon != p1.SeedingIcon)
		{
			return false;
		}
		if (RipeIcon != p1.RipeIcon)
		{
			return false;
		}
		if (SeedIcon != p1.SeedIcon)
		{
			return false;
		}
		if (SeedType != p1.SeedType)
		{
			return false;
		}
		if (Percentage != p1.Percentage)
		{
			return false;
		}
		if (SeedItemID != p1.SeedItemID)
		{
			return false;
		}
		if (!SeedEvents_.Equals(p1.SeedEvents_))
		{
			return false;
		}
		if (IsMutexWithAuto != p1.IsMutexWithAuto)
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
		if (CompleteTime != 0)
		{
			num ^= CompleteTime.GetHashCode();
		}
		num ^= Produce_.GetHashCode();
		if (Produce2 != 0)
		{
			num ^= Produce2.GetHashCode();
		}
		if (SoilIcon.Length != 0)
		{
			num ^= SoilIcon.GetHashCode();
		}
		if (SeedingIcon.Length != 0)
		{
			num ^= SeedingIcon.GetHashCode();
		}
		if (RipeIcon.Length != 0)
		{
			num ^= RipeIcon.GetHashCode();
		}
		if (SeedIcon.Length != 0)
		{
			num ^= SeedIcon.GetHashCode();
		}
		if (SeedType != SeedType.SeedType_None)
		{
			num ^= SeedType.GetHashCode();
		}
		if (Percentage != 0)
		{
			num ^= Percentage.GetHashCode();
		}
		if (SeedItemID != 0)
		{
			num ^= SeedItemID.GetHashCode();
		}
		num ^= SeedEvents_.GetHashCode();
		if (IsMutexWithAuto)
		{
			num ^= IsMutexWithAuto.GetHashCode();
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
		if (CompleteTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CompleteTime);
		}
		Produce_.WriteTo(p1, _repeated_Produce_codec);
		if (Produce2 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Produce2);
		}
		if (SoilIcon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SoilIcon);
		}
		if (SeedingIcon.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SeedingIcon);
		}
		if (RipeIcon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(RipeIcon);
		}
		if (SeedIcon.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(SeedIcon);
		}
		if (SeedType != SeedType.SeedType_None)
		{
			p1.WriteRawTag(80);
			p1.WriteEnum((int)SeedType);
		}
		if (Percentage != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Percentage);
		}
		if (SeedItemID != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SeedItemID);
		}
		SeedEvents_.WriteTo(p1, _repeated_SeedEvents_codec);
		if (IsMutexWithAuto)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(IsMutexWithAuto);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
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
		if (CompleteTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteTime);
		}
		num += Produce_.CalculateSize(_repeated_Produce_codec);
		if (Produce2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Produce2);
		}
		if (SoilIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SoilIcon);
		}
		if (SeedingIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeedingIcon);
		}
		if (RipeIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RipeIcon);
		}
		if (SeedIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SeedIcon);
		}
		if (SeedType != SeedType.SeedType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SeedType);
		}
		if (Percentage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Percentage);
		}
		if (SeedItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeedItemID);
		}
		num += SeedEvents_.CalculateSize(_repeated_SeedEvents_codec);
		if (IsMutexWithAuto)
		{
			num += 2;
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
	public void MergeFrom(ConfigDataHomeSeedInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CompleteTime != 0)
		{
			CompleteTime = p1.CompleteTime;
		}
		if (Produce_ == CommonFields.DefaultItemInfos)
		{
			Produce_ = CommonFields.TempItemInfos;
			Produce_.Add(p1.Produce_);
			if (Produce_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Produce_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Produce_.Add(p1.Produce_);
		}
		if (p1.Produce2 != 0)
		{
			Produce2 = p1.Produce2;
		}
		if (p1.SoilIcon.Length != 0)
		{
			SoilIcon = p1.SoilIcon;
		}
		if (p1.SeedingIcon.Length != 0)
		{
			SeedingIcon = p1.SeedingIcon;
		}
		if (p1.RipeIcon.Length != 0)
		{
			RipeIcon = p1.RipeIcon;
		}
		if (p1.SeedIcon.Length != 0)
		{
			SeedIcon = p1.SeedIcon;
		}
		if (p1.SeedType != SeedType.SeedType_None)
		{
			SeedType = p1.SeedType;
		}
		if (p1.Percentage != 0)
		{
			Percentage = p1.Percentage;
		}
		if (p1.SeedItemID != 0)
		{
			SeedItemID = p1.SeedItemID;
		}
		if (SeedEvents_ == CommonFields.DefaultInts)
		{
			SeedEvents_ = CommonFields.TempInts;
			SeedEvents_.Add(p1.SeedEvents_);
			if (SeedEvents_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SeedEvents_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SeedEvents_.Add(p1.SeedEvents_);
		}
		if (p1.IsMutexWithAuto)
		{
			IsMutexWithAuto = p1.IsMutexWithAuto;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				CompleteTime = p1.ReadInt32();
				break;
			case 34u:
				if (Produce_ == CommonFields.DefaultItemInfos)
				{
					Produce_ = CommonFields.TempItemInfos;
					Produce_.AddEntriesFrom(p1, _repeated_Produce_codec);
					if (Produce_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Produce_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Produce_.AddEntriesFrom(p1, _repeated_Produce_codec);
				}
				break;
			case 40u:
				Produce2 = p1.ReadInt32();
				break;
			case 50u:
				SoilIcon = string.Intern(p1.ReadString());
				break;
			case 58u:
				SeedingIcon = string.Intern(p1.ReadString());
				break;
			case 66u:
				RipeIcon = string.Intern(p1.ReadString());
				break;
			case 74u:
				SeedIcon = string.Intern(p1.ReadString());
				break;
			case 80u:
				SeedType_ = (SeedType)p1.ReadEnum();
				break;
			case 88u:
				Percentage = p1.ReadInt32();
				break;
			case 96u:
				SeedItemID = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (SeedEvents_ == CommonFields.DefaultInts)
				{
					SeedEvents_ = CommonFields.TempInts;
					SeedEvents_.AddEntriesFrom(p1, _repeated_SeedEvents_codec);
					if (SeedEvents_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SeedEvents_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SeedEvents_.AddEntriesFrom(p1, _repeated_SeedEvents_codec);
				}
				break;
			case 112u:
				IsMutexWithAuto = p1.ReadBool();
				break;
			case 122u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
