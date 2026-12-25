using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalInfo : IMessage<ConfigDataSBSectHuanShouCrystalInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalInfo>
{
	public List<ConfigDataSBSectHuanShouCrystalEvolutionInfo> m_huanshouCrystalEvolutionInfoList = new List<ConfigDataSBSectHuanShouCrystalEvolutionInfo>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalInfo>(() => new ConfigDataSBSectHuanShouCrystalInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private SBSectHuanShouCrystalType Type_;

	public const int MaxLevelFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_MaxLevel_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> MaxLevel_ = CommonFields.DefaultInts;

	public const int InitialElemValueFieldNumber = 5;

	private int InitialElemValue_;

	public const int InitialStatusFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_InitialStatus_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> InitialStatus_ = CommonFields.DefaultInts;

	public const int StatusGrowthRateFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_StatusGrowthRate_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> StatusGrowthRate_ = CommonFields.DefaultInts;

	public const int EvolutionDataFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_EvolutionData_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> EvolutionData_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SBSectHuanShouCrystalType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MaxLevel => MaxLevel_;

	[DebuggerNonUserCode]
	public int InitialElemValue
	{
		get
		{
			return InitialElemValue_;
		}
		set
		{
			InitialElemValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InitialStatus => InitialStatus_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StatusGrowthRate => StatusGrowthRate_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EvolutionData => EvolutionData_;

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

	public int GetMaxLevel(int p1)
	{
		if (MaxLevel.Count == 0)
		{
			return 1;
		}
		if (p1 < MaxLevel.Count)
		{
			return MaxLevel.get_Item(p1);
		}
		return MaxLevel.get_Item(MaxLevel.Count - 1);
	}

	public ConfigDataSBSectHuanShouCrystalEvolutionInfo GetEvolutionDataByEvolveTimes(int p1)
	{
		if (p1 - 1 >= m_huanshouCrystalEvolutionInfoList.Count)
		{
			return null;
		}
		return m_huanshouCrystalEvolutionInfoList.get_Item(p1 - 1);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalInfo(ConfigDataSBSectHuanShouCrystalInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		MaxLevel_ = p1.MaxLevel_.Clone();
		InitialElemValue_ = p1.InitialElemValue_;
		InitialStatus_ = p1.InitialStatus_.Clone();
		StatusGrowthRate_ = p1.StatusGrowthRate_.Clone();
		EvolutionData_ = p1.EvolutionData_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (!MaxLevel_.Equals(p1.MaxLevel_))
		{
			return false;
		}
		if (InitialElemValue != p1.InitialElemValue)
		{
			return false;
		}
		if (!InitialStatus_.Equals(p1.InitialStatus_))
		{
			return false;
		}
		if (!StatusGrowthRate_.Equals(p1.StatusGrowthRate_))
		{
			return false;
		}
		if (!EvolutionData_.Equals(p1.EvolutionData_))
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
		if (Type != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			num ^= Type.GetHashCode();
		}
		num ^= MaxLevel_.GetHashCode();
		if (InitialElemValue != 0)
		{
			num ^= InitialElemValue.GetHashCode();
		}
		num ^= InitialStatus_.GetHashCode();
		num ^= StatusGrowthRate_.GetHashCode();
		num ^= EvolutionData_.GetHashCode();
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
		if (Type != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		MaxLevel_.WriteTo(p1, _repeated_MaxLevel_codec);
		if (InitialElemValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InitialElemValue);
		}
		InitialStatus_.WriteTo(p1, _repeated_InitialStatus_codec);
		StatusGrowthRate_.WriteTo(p1, _repeated_StatusGrowthRate_codec);
		EvolutionData_.WriteTo(p1, _repeated_EvolutionData_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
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
		if (Type != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += MaxLevel_.CalculateSize(_repeated_MaxLevel_codec);
		if (InitialElemValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitialElemValue);
		}
		num += InitialStatus_.CalculateSize(_repeated_InitialStatus_codec);
		num += StatusGrowthRate_.CalculateSize(_repeated_StatusGrowthRate_codec);
		num += EvolutionData_.CalculateSize(_repeated_EvolutionData_codec);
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
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None)
		{
			Type = p1.Type;
		}
		if (MaxLevel_ == CommonFields.DefaultInts)
		{
			MaxLevel_ = CommonFields.TempInts;
			MaxLevel_.Add(p1.MaxLevel_);
			if (MaxLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MaxLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MaxLevel_.Add(p1.MaxLevel_);
		}
		if (p1.InitialElemValue != 0)
		{
			InitialElemValue = p1.InitialElemValue;
		}
		if (InitialStatus_ == CommonFields.DefaultInts)
		{
			InitialStatus_ = CommonFields.TempInts;
			InitialStatus_.Add(p1.InitialStatus_);
			if (InitialStatus_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitialStatus_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitialStatus_.Add(p1.InitialStatus_);
		}
		if (StatusGrowthRate_ == CommonFields.DefaultInts)
		{
			StatusGrowthRate_ = CommonFields.TempInts;
			StatusGrowthRate_.Add(p1.StatusGrowthRate_);
			if (StatusGrowthRate_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StatusGrowthRate_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StatusGrowthRate_.Add(p1.StatusGrowthRate_);
		}
		if (EvolutionData_ == CommonFields.DefaultInts)
		{
			EvolutionData_ = CommonFields.TempInts;
			EvolutionData_.Add(p1.EvolutionData_);
			if (EvolutionData_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EvolutionData_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EvolutionData_.Add(p1.EvolutionData_);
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
				Type_ = (SBSectHuanShouCrystalType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (MaxLevel_ == CommonFields.DefaultInts)
				{
					MaxLevel_ = CommonFields.TempInts;
					MaxLevel_.AddEntriesFrom(p1, _repeated_MaxLevel_codec);
					if (MaxLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MaxLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MaxLevel_.AddEntriesFrom(p1, _repeated_MaxLevel_codec);
				}
				break;
			case 40u:
				InitialElemValue = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (InitialStatus_ == CommonFields.DefaultInts)
				{
					InitialStatus_ = CommonFields.TempInts;
					InitialStatus_.AddEntriesFrom(p1, _repeated_InitialStatus_codec);
					if (InitialStatus_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitialStatus_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitialStatus_.AddEntriesFrom(p1, _repeated_InitialStatus_codec);
				}
				break;
			case 56u:
			case 58u:
				if (StatusGrowthRate_ == CommonFields.DefaultInts)
				{
					StatusGrowthRate_ = CommonFields.TempInts;
					StatusGrowthRate_.AddEntriesFrom(p1, _repeated_StatusGrowthRate_codec);
					if (StatusGrowthRate_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StatusGrowthRate_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StatusGrowthRate_.AddEntriesFrom(p1, _repeated_StatusGrowthRate_codec);
				}
				break;
			case 64u:
			case 66u:
				if (EvolutionData_ == CommonFields.DefaultInts)
				{
					EvolutionData_ = CommonFields.TempInts;
					EvolutionData_.AddEntriesFrom(p1, _repeated_EvolutionData_codec);
					if (EvolutionData_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EvolutionData_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EvolutionData_.AddEntriesFrom(p1, _repeated_EvolutionData_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
