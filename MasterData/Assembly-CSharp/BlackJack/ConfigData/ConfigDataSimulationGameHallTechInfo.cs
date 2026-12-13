using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSimulationGameHallTechInfo : IMessage<ConfigDataSimulationGameHallTechInfo>, IMessage, IEquatable<ConfigDataSimulationGameHallTechInfo>, IDeepCloneable<ConfigDataSimulationGameHallTechInfo>
{
	public static Dictionary<int, List<ConfigDataSimulationGameHallTechInfo>> s_levelOfTechId = new Dictionary<int, List<ConfigDataSimulationGameHallTechInfo>>();

	public static Dictionary<int, int> s_techMaxLeves = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataSimulationGameHallTechInfo> _parser = new MessageParser<ConfigDataSimulationGameHallTechInfo>(() => new ConfigDataSimulationGameHallTechInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TechIdFieldNumber = 3;

	private int TechId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int ConsumeInComeFieldNumber = 5;

	private int ConsumeInCome_;

	public const int EffectInfosFieldNumber = 6;

	private static readonly FieldCodec<HallTechInfo> _repeated_EffectInfos_codec = FieldCodec.ForMessage(50u, HallTechInfo.Parser);

	private RepeatedField<HallTechInfo> EffectInfos_ = CommonFields.DefaultHallTechInfos;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 9;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSimulationGameHallTechInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSimulationGameHallTechInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TechId
	{
		get
		{
			return TechId_;
		}
		set
		{
			TechId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ConsumeInCome
	{
		get
		{
			return ConsumeInCome_;
		}
		set
		{
			ConsumeInCome_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<HallTechInfo> EffectInfos => EffectInfos_;

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	public static List<ConfigDataSimulationGameHallTechInfo> GetLevelsOfTech(int _1)
	{
		List<ConfigDataSimulationGameHallTechInfo> value = null;
		if (!s_levelOfTechId.TryGetValue(_1, out value))
		{
			value = new List<ConfigDataSimulationGameHallTechInfo>();
		}
		return value;
	}

	public static int GetLevel0OfTech(int _1)
	{
		List<ConfigDataSimulationGameHallTechInfo> levelsOfTech = GetLevelsOfTech(_1);
		if (levelsOfTech.Count == 0)
		{
			return 0;
		}
		return levelsOfTech.get_Item(0).ID;
	}

	public static int GetMaxLevelOfTech(int _1)
	{
		int value = 0;
		s_techMaxLeves.TryGetValue(_1, out value);
		return value;
	}

	public static ConfigDataSimulationGameHallTechInfo GetNextLevel(int _1, int _1)
	{
		List<ConfigDataSimulationGameHallTechInfo> levelsOfTech = GetLevelsOfTech(_1);
		if (levelsOfTech == null)
		{
			return null;
		}
		for (int i = 0; i < levelsOfTech.Count; i++)
		{
			if (_1 < levelsOfTech.get_Item(i).Level)
			{
				return levelsOfTech.get_Item(i);
			}
		}
		return null;
	}

	public static void RegistTechLevelInfo(ConfigDataSimulationGameHallTechInfo _1)
	{
		if (_1 != null)
		{
			if (!s_levelOfTechId.TryGetValue(_1.TechId, out var value))
			{
				value = new List<ConfigDataSimulationGameHallTechInfo>();
				s_levelOfTechId.set_Item(_1.TechId, value);
			}
			value.Add(_1);
			value.Sort((ConfigDataSimulationGameHallTechInfo configDataSimulationGameHallTechInfo, ConfigDataSimulationGameHallTechInfo configDataSimulationGameHallTechInfo2) => configDataSimulationGameHallTechInfo.Level - configDataSimulationGameHallTechInfo2.Level);
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameHallTechInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameHallTechInfo(ConfigDataSimulationGameHallTechInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TechId_ = _1.TechId_;
		Level_ = _1.Level_;
		ConsumeInCome_ = _1.ConsumeInCome_;
		EffectInfos_ = _1.EffectInfos_.Clone();
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameHallTechInfo Clone()
	{
		return new ConfigDataSimulationGameHallTechInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSimulationGameHallTechInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameHallTechInfo _1)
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
		if (TechId != _1.TechId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (ConsumeInCome != _1.ConsumeInCome)
		{
			return false;
		}
		if (!EffectInfos_.Equals(_1.EffectInfos_))
		{
			return false;
		}
		if (Icon != _1.Icon)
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
		if (TechId != 0)
		{
			num ^= TechId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (ConsumeInCome != 0)
		{
			num ^= ConsumeInCome.GetHashCode();
		}
		num ^= EffectInfos_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (TechId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TechId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (ConsumeInCome != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ConsumeInCome);
		}
		EffectInfos_.WriteTo(_1, _repeated_EffectInfos_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DescStrKey);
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
		if (TechId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TechId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (ConsumeInCome != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsumeInCome);
		}
		num += EffectInfos_.CalculateSize(_repeated_EffectInfos_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSimulationGameHallTechInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TechId != 0)
		{
			TechId = _1.TechId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.ConsumeInCome != 0)
		{
			ConsumeInCome = _1.ConsumeInCome;
		}
		if (EffectInfos_ == CommonFields.DefaultHallTechInfos)
		{
			EffectInfos_ = CommonFields.TempHallTechInfos;
			EffectInfos_.Add(_1.EffectInfos_);
			if (EffectInfos_.Count != 0)
			{
				CommonFields.TempHallTechInfos = new RepeatedField<HallTechInfo>();
			}
			else
			{
				EffectInfos_ = CommonFields.DefaultHallTechInfos;
			}
		}
		else
		{
			EffectInfos_.Add(_1.EffectInfos_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				TechId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				ConsumeInCome = _1.ReadInt32();
				break;
			case 50u:
				if (EffectInfos_ == CommonFields.DefaultHallTechInfos)
				{
					EffectInfos_ = CommonFields.TempHallTechInfos;
					EffectInfos_.AddEntriesFrom(_1, _repeated_EffectInfos_codec);
					if (EffectInfos_.Count != 0)
					{
						CommonFields.TempHallTechInfos = new RepeatedField<HallTechInfo>();
					}
					else
					{
						EffectInfos_ = CommonFields.DefaultHallTechInfos;
					}
				}
				else
				{
					EffectInfos_.AddEntriesFrom(_1, _repeated_EffectInfos_codec);
				}
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
