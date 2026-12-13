using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuruTowerInfo : IMessage<ConfigDataJiuruTowerInfo>, IMessage, IEquatable<ConfigDataJiuruTowerInfo>, IDeepCloneable<ConfigDataJiuruTowerInfo>
{
	private static readonly MessageParser<ConfigDataJiuruTowerInfo> _parser = new MessageParser<ConfigDataJiuruTowerInfo>(() => new ConfigDataJiuruTowerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TowerTypeFieldNumber = 3;

	private JiuruTowerType TowerType_;

	public const int LevelListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int StartTimeListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_StartTimeList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> StartTimeList_ = CommonFields.DefaultInts;

	public const int SweepItemUnlockSortOrderFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_SweepItemUnlockSortOrder_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> SweepItemUnlockSortOrder_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	public const int BuffNameStrKeyFieldNumber = 9;

	private string BuffNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuruTowerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuruTowerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JiuruTowerType TowerType
	{
		get
		{
			return TowerType_;
		}
		set
		{
			TowerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StartTimeList => StartTimeList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SweepItemUnlockSortOrder => SweepItemUnlockSortOrder_;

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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public string BuffNameStrKey
	{
		get
		{
			return BuffNameStrKey_;
		}
		set
		{
			BuffNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BuffName => ConfigDataUtils._0024kGb(BuffNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataJiuruTowerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruTowerInfo(ConfigDataJiuruTowerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TowerType_ = _1.TowerType_;
		LevelList_ = _1.LevelList_.Clone();
		StartTimeList_ = _1.StartTimeList_.Clone();
		SweepItemUnlockSortOrder_ = _1.SweepItemUnlockSortOrder_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		BuffNameStrKey_ = _1.BuffNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruTowerInfo Clone()
	{
		return new ConfigDataJiuruTowerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuruTowerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruTowerInfo _1)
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
		if (TowerType != _1.TowerType)
		{
			return false;
		}
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (!StartTimeList_.Equals(_1.StartTimeList_))
		{
			return false;
		}
		if (!SweepItemUnlockSortOrder_.Equals(_1.SweepItemUnlockSortOrder_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (BuffNameStrKey != _1.BuffNameStrKey)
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
		if (TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			num ^= TowerType.GetHashCode();
		}
		num ^= LevelList_.GetHashCode();
		num ^= StartTimeList_.GetHashCode();
		num ^= SweepItemUnlockSortOrder_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (BuffNameStrKey.Length != 0)
		{
			num ^= BuffNameStrKey.GetHashCode();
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
		if (TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)TowerType);
		}
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		StartTimeList_.WriteTo(_1, _repeated_StartTimeList_codec);
		SweepItemUnlockSortOrder_.WriteTo(_1, _repeated_SweepItemUnlockSortOrder_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
		}
		if (BuffNameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(BuffNameStrKey);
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
		if (TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TowerType);
		}
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		num += StartTimeList_.CalculateSize(_repeated_StartTimeList_codec);
		num += SweepItemUnlockSortOrder_.CalculateSize(_repeated_SweepItemUnlockSortOrder_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (BuffNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuffNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuruTowerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			TowerType = _1.TowerType;
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(_1.LevelList_);
		}
		if (StartTimeList_ == CommonFields.DefaultInts)
		{
			StartTimeList_ = CommonFields.TempInts;
			StartTimeList_.Add(_1.StartTimeList_);
			if (StartTimeList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StartTimeList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StartTimeList_.Add(_1.StartTimeList_);
		}
		if (SweepItemUnlockSortOrder_ == CommonFields.DefaultInts)
		{
			SweepItemUnlockSortOrder_ = CommonFields.TempInts;
			SweepItemUnlockSortOrder_.Add(_1.SweepItemUnlockSortOrder_);
			if (SweepItemUnlockSortOrder_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SweepItemUnlockSortOrder_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SweepItemUnlockSortOrder_.Add(_1.SweepItemUnlockSortOrder_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.BuffNameStrKey.Length != 0)
		{
			BuffNameStrKey = _1.BuffNameStrKey;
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
				TowerType_ = (JiuruTowerType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (StartTimeList_ == CommonFields.DefaultInts)
				{
					StartTimeList_ = CommonFields.TempInts;
					StartTimeList_.AddEntriesFrom(_1, _repeated_StartTimeList_codec);
					if (StartTimeList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StartTimeList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StartTimeList_.AddEntriesFrom(_1, _repeated_StartTimeList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (SweepItemUnlockSortOrder_ == CommonFields.DefaultInts)
				{
					SweepItemUnlockSortOrder_ = CommonFields.TempInts;
					SweepItemUnlockSortOrder_.AddEntriesFrom(_1, _repeated_SweepItemUnlockSortOrder_codec);
					if (SweepItemUnlockSortOrder_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SweepItemUnlockSortOrder_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SweepItemUnlockSortOrder_.AddEntriesFrom(_1, _repeated_SweepItemUnlockSortOrder_codec);
				}
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				BuffNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
