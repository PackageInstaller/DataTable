using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterStargazingLevelInfo : IMessage<ConfigDataCharacterStargazingLevelInfo>, IMessage, IEquatable<ConfigDataCharacterStargazingLevelInfo>, IDeepCloneable<ConfigDataCharacterStargazingLevelInfo>
{
	private static readonly MessageParser<ConfigDataCharacterStargazingLevelInfo> _parser = new MessageParser<ConfigDataCharacterStargazingLevelInfo>(() => new ConfigDataCharacterStargazingLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StepIdFieldNumber = 3;

	private int StepId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int FootprintFieldNumber = 5;

	private int Footprint_;

	public const int MaterialsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_Materials_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Materials_ = CommonFields.DefaultItemInfos;

	public const int PropertiesFieldNumber = 7;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(58u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int BuffsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_Buffs_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> Buffs_ = CommonFields.DefaultInts;

	public const int Descript2StrKeyFieldNumber = 9;

	private string Descript2StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterStargazingLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterStargazingLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StepId
	{
		get
		{
			return StepId_;
		}
		set
		{
			StepId_ = value;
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
	public int Footprint
	{
		get
		{
			return Footprint_;
		}
		set
		{
			Footprint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Materials => Materials_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Buffs => Buffs_;

	[DebuggerNonUserCode]
	public string Descript2StrKey
	{
		get
		{
			return Descript2StrKey_;
		}
		set
		{
			Descript2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Descript2 => ConfigDataUtils._0024MGb(Descript2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingLevelInfo(ConfigDataCharacterStargazingLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StepId_ = _1.StepId_;
		Level_ = _1.Level_;
		Footprint_ = _1.Footprint_;
		Materials_ = _1.Materials_.Clone();
		Properties_ = _1.Properties_.Clone();
		Buffs_ = _1.Buffs_.Clone();
		Descript2StrKey_ = _1.Descript2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingLevelInfo Clone()
	{
		return new ConfigDataCharacterStargazingLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterStargazingLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStargazingLevelInfo _1)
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
		if (StepId != _1.StepId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Footprint != _1.Footprint)
		{
			return false;
		}
		if (!Materials_.Equals(_1.Materials_))
		{
			return false;
		}
		if (!Properties_.Equals(_1.Properties_))
		{
			return false;
		}
		if (!Buffs_.Equals(_1.Buffs_))
		{
			return false;
		}
		if (Descript2StrKey != _1.Descript2StrKey)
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
		if (StepId != 0)
		{
			num ^= StepId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Footprint != 0)
		{
			num ^= Footprint.GetHashCode();
		}
		num ^= Materials_.GetHashCode();
		num ^= Properties_.GetHashCode();
		num ^= Buffs_.GetHashCode();
		if (Descript2StrKey.Length != 0)
		{
			num ^= Descript2StrKey.GetHashCode();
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
		if (StepId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StepId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (Footprint != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Footprint);
		}
		Materials_.WriteTo(_1, _repeated_Materials_codec);
		Properties_.WriteTo(_1, _repeated_Properties_codec);
		Buffs_.WriteTo(_1, _repeated_Buffs_codec);
		if (Descript2StrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Descript2StrKey);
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
		if (StepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Footprint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Footprint);
		}
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		num += Buffs_.CalculateSize(_repeated_Buffs_codec);
		if (Descript2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Descript2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterStargazingLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StepId != 0)
		{
			StepId = _1.StepId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Footprint != 0)
		{
			Footprint = _1.Footprint;
		}
		if (Materials_ == CommonFields.DefaultItemInfos)
		{
			Materials_ = CommonFields.TempItemInfos;
			Materials_.Add(_1.Materials_);
			if (Materials_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Materials_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Materials_.Add(_1.Materials_);
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(_1.Properties_);
			if (Properties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				Properties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			Properties_.Add(_1.Properties_);
		}
		if (Buffs_ == CommonFields.DefaultInts)
		{
			Buffs_ = CommonFields.TempInts;
			Buffs_.Add(_1.Buffs_);
			if (Buffs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Buffs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Buffs_.Add(_1.Buffs_);
		}
		if (_1.Descript2StrKey.Length != 0)
		{
			Descript2StrKey = _1.Descript2StrKey;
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
				StepId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				Footprint = _1.ReadInt32();
				break;
			case 50u:
				if (Materials_ == CommonFields.DefaultItemInfos)
				{
					Materials_ = CommonFields.TempItemInfos;
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
					if (Materials_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Materials_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
				}
				break;
			case 58u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
					if (Properties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						Properties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					Properties_.AddEntriesFrom(_1, _repeated_Properties_codec);
				}
				break;
			case 64u:
			case 66u:
				if (Buffs_ == CommonFields.DefaultInts)
				{
					Buffs_ = CommonFields.TempInts;
					Buffs_.AddEntriesFrom(_1, _repeated_Buffs_codec);
					if (Buffs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Buffs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Buffs_.AddEntriesFrom(_1, _repeated_Buffs_codec);
				}
				break;
			case 74u:
				Descript2StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
