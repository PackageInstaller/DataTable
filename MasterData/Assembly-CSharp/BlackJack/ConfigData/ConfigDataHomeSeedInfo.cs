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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedInfo(ConfigDataHomeSeedInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CompleteTime_ = _1.CompleteTime_;
		Produce_ = _1.Produce_.Clone();
		Produce2_ = _1.Produce2_;
		SoilIcon_ = _1.SoilIcon_;
		SeedingIcon_ = _1.SeedingIcon_;
		RipeIcon_ = _1.RipeIcon_;
		SeedIcon_ = _1.SeedIcon_;
		SeedType_ = _1.SeedType_;
		Percentage_ = _1.Percentage_;
		SeedItemID_ = _1.SeedItemID_;
		SeedEvents_ = _1.SeedEvents_.Clone();
		IsMutexWithAuto_ = _1.IsMutexWithAuto_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSeedInfo Clone()
	{
		return new ConfigDataHomeSeedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeSeedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSeedInfo _1)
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
		if (CompleteTime != _1.CompleteTime)
		{
			return false;
		}
		if (!Produce_.Equals(_1.Produce_))
		{
			return false;
		}
		if (Produce2 != _1.Produce2)
		{
			return false;
		}
		if (SoilIcon != _1.SoilIcon)
		{
			return false;
		}
		if (SeedingIcon != _1.SeedingIcon)
		{
			return false;
		}
		if (RipeIcon != _1.RipeIcon)
		{
			return false;
		}
		if (SeedIcon != _1.SeedIcon)
		{
			return false;
		}
		if (SeedType != _1.SeedType)
		{
			return false;
		}
		if (Percentage != _1.Percentage)
		{
			return false;
		}
		if (SeedItemID != _1.SeedItemID)
		{
			return false;
		}
		if (!SeedEvents_.Equals(_1.SeedEvents_))
		{
			return false;
		}
		if (IsMutexWithAuto != _1.IsMutexWithAuto)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CompleteTime != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CompleteTime);
		}
		Produce_.WriteTo(_1, _repeated_Produce_codec);
		if (Produce2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Produce2);
		}
		if (SoilIcon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(SoilIcon);
		}
		if (SeedingIcon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(SeedingIcon);
		}
		if (RipeIcon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(RipeIcon);
		}
		if (SeedIcon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(SeedIcon);
		}
		if (SeedType != SeedType.SeedType_None)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)SeedType);
		}
		if (Percentage != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Percentage);
		}
		if (SeedItemID != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SeedItemID);
		}
		SeedEvents_.WriteTo(_1, _repeated_SeedEvents_codec);
		if (IsMutexWithAuto)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(IsMutexWithAuto);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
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
	public void MergeFrom(ConfigDataHomeSeedInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CompleteTime != 0)
		{
			CompleteTime = _1.CompleteTime;
		}
		if (Produce_ == CommonFields.DefaultItemInfos)
		{
			Produce_ = CommonFields.TempItemInfos;
			Produce_.Add(_1.Produce_);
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
			Produce_.Add(_1.Produce_);
		}
		if (_1.Produce2 != 0)
		{
			Produce2 = _1.Produce2;
		}
		if (_1.SoilIcon.Length != 0)
		{
			SoilIcon = _1.SoilIcon;
		}
		if (_1.SeedingIcon.Length != 0)
		{
			SeedingIcon = _1.SeedingIcon;
		}
		if (_1.RipeIcon.Length != 0)
		{
			RipeIcon = _1.RipeIcon;
		}
		if (_1.SeedIcon.Length != 0)
		{
			SeedIcon = _1.SeedIcon;
		}
		if (_1.SeedType != SeedType.SeedType_None)
		{
			SeedType = _1.SeedType;
		}
		if (_1.Percentage != 0)
		{
			Percentage = _1.Percentage;
		}
		if (_1.SeedItemID != 0)
		{
			SeedItemID = _1.SeedItemID;
		}
		if (SeedEvents_ == CommonFields.DefaultInts)
		{
			SeedEvents_ = CommonFields.TempInts;
			SeedEvents_.Add(_1.SeedEvents_);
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
			SeedEvents_.Add(_1.SeedEvents_);
		}
		if (_1.IsMutexWithAuto)
		{
			IsMutexWithAuto = _1.IsMutexWithAuto;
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
				CompleteTime = _1.ReadInt32();
				break;
			case 34u:
				if (Produce_ == CommonFields.DefaultItemInfos)
				{
					Produce_ = CommonFields.TempItemInfos;
					Produce_.AddEntriesFrom(_1, _repeated_Produce_codec);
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
					Produce_.AddEntriesFrom(_1, _repeated_Produce_codec);
				}
				break;
			case 40u:
				Produce2 = _1.ReadInt32();
				break;
			case 50u:
				SoilIcon = string.Intern(_1.ReadString());
				break;
			case 58u:
				SeedingIcon = string.Intern(_1.ReadString());
				break;
			case 66u:
				RipeIcon = string.Intern(_1.ReadString());
				break;
			case 74u:
				SeedIcon = string.Intern(_1.ReadString());
				break;
			case 80u:
				SeedType_ = (SeedType)_1.ReadEnum();
				break;
			case 88u:
				Percentage = _1.ReadInt32();
				break;
			case 96u:
				SeedItemID = _1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (SeedEvents_ == CommonFields.DefaultInts)
				{
					SeedEvents_ = CommonFields.TempInts;
					SeedEvents_.AddEntriesFrom(_1, _repeated_SeedEvents_codec);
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
					SeedEvents_.AddEntriesFrom(_1, _repeated_SeedEvents_codec);
				}
				break;
			case 112u:
				IsMutexWithAuto = _1.ReadBool();
				break;
			case 122u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
