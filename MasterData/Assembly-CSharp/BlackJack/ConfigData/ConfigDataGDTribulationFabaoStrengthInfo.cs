using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationFabaoStrengthInfo : IMessage<ConfigDataGDTribulationFabaoStrengthInfo>, IMessage, IEquatable<ConfigDataGDTribulationFabaoStrengthInfo>, IDeepCloneable<ConfigDataGDTribulationFabaoStrengthInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationFabaoStrengthInfo> _parser = new MessageParser<ConfigDataGDTribulationFabaoStrengthInfo>(() => new ConfigDataGDTribulationFabaoStrengthInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int STypeFieldNumber = 3;

	private GDTribulationFabaoStrengthType SType_;

	public const int DescEffectsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DescEffects_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DescEffects_ = CommonFields.DefaultInts;

	public const int LevelInfosFieldNumber = 5;

	private static readonly FieldCodec<FaBaoStrengthLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(42u, FaBaoStrengthLevelInfo.Parser);

	private RepeatedField<FaBaoStrengthLevelInfo> LevelInfos_ = CommonFields.DefaultFaBaoStrengthLevelInfos;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	public const int DescFullStrKeyFieldNumber = 8;

	private string DescFullStrKey_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationFabaoStrengthInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationFabaoStrengthInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GDTribulationFabaoStrengthType SType
	{
		get
		{
			return SType_;
		}
		set
		{
			SType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DescEffects => DescEffects_;

	[DebuggerNonUserCode]
	public RepeatedField<FaBaoStrengthLevelInfo> LevelInfos => LevelInfos_;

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

	[DebuggerNonUserCode]
	public string DescFullStrKey
	{
		get
		{
			return DescFullStrKey_;
		}
		set
		{
			DescFullStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DescFull => ConfigDataUtils._0024MGb(DescFullStrKey);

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
	public ConfigDataGDTribulationFabaoStrengthInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFabaoStrengthInfo(ConfigDataGDTribulationFabaoStrengthInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SType_ = _1.SType_;
		DescEffects_ = _1.DescEffects_.Clone();
		LevelInfos_ = _1.LevelInfos_.Clone();
		Icon_ = _1.Icon_;
		DescStrKey_ = _1.DescStrKey_;
		DescFullStrKey_ = _1.DescFullStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFabaoStrengthInfo Clone()
	{
		return new ConfigDataGDTribulationFabaoStrengthInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationFabaoStrengthInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationFabaoStrengthInfo _1)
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
		if (SType != _1.SType)
		{
			return false;
		}
		if (!DescEffects_.Equals(_1.DescEffects_))
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (DescFullStrKey != _1.DescFullStrKey)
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
		if (SType != GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_Unknow)
		{
			num ^= SType.GetHashCode();
		}
		num ^= DescEffects_.GetHashCode();
		num ^= LevelInfos_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (DescFullStrKey.Length != 0)
		{
			num ^= DescFullStrKey.GetHashCode();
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
		if (SType != GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SType);
		}
		DescEffects_.WriteTo(_1, _repeated_DescEffects_codec);
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescStrKey);
		}
		if (DescFullStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescFullStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
		if (SType != GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SType);
		}
		num += DescEffects_.CalculateSize(_repeated_DescEffects_codec);
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (DescFullStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescFullStrKey);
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
	public void MergeFrom(ConfigDataGDTribulationFabaoStrengthInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SType != GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_Unknow)
		{
			SType = _1.SType;
		}
		if (DescEffects_ == CommonFields.DefaultInts)
		{
			DescEffects_ = CommonFields.TempInts;
			DescEffects_.Add(_1.DescEffects_);
			if (DescEffects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DescEffects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DescEffects_.Add(_1.DescEffects_);
		}
		if (LevelInfos_ == CommonFields.DefaultFaBaoStrengthLevelInfos)
		{
			LevelInfos_ = CommonFields.TempFaBaoStrengthLevelInfos;
			LevelInfos_.Add(_1.LevelInfos_);
			if (LevelInfos_.Count != 0)
			{
				CommonFields.TempFaBaoStrengthLevelInfos = new RepeatedField<FaBaoStrengthLevelInfo>();
			}
			else
			{
				LevelInfos_ = CommonFields.DefaultFaBaoStrengthLevelInfos;
			}
		}
		else
		{
			LevelInfos_.Add(_1.LevelInfos_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.DescFullStrKey.Length != 0)
		{
			DescFullStrKey = _1.DescFullStrKey;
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
				SType_ = (GDTribulationFabaoStrengthType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (DescEffects_ == CommonFields.DefaultInts)
				{
					DescEffects_ = CommonFields.TempInts;
					DescEffects_.AddEntriesFrom(_1, _repeated_DescEffects_codec);
					if (DescEffects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DescEffects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DescEffects_.AddEntriesFrom(_1, _repeated_DescEffects_codec);
				}
				break;
			case 42u:
				if (LevelInfos_ == CommonFields.DefaultFaBaoStrengthLevelInfos)
				{
					LevelInfos_ = CommonFields.TempFaBaoStrengthLevelInfos;
					LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
					if (LevelInfos_.Count != 0)
					{
						CommonFields.TempFaBaoStrengthLevelInfos = new RepeatedField<FaBaoStrengthLevelInfo>();
					}
					else
					{
						LevelInfos_ = CommonFields.DefaultFaBaoStrengthLevelInfos;
					}
				}
				else
				{
					LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				}
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescFullStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
