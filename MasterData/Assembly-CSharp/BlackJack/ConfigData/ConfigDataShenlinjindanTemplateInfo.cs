using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShenlinjindanTemplateInfo : IMessage<ConfigDataShenlinjindanTemplateInfo>, IMessage, IEquatable<ConfigDataShenlinjindanTemplateInfo>, IDeepCloneable<ConfigDataShenlinjindanTemplateInfo>
{
	private static readonly MessageParser<ConfigDataShenlinjindanTemplateInfo> _parser = new MessageParser<ConfigDataShenlinjindanTemplateInfo>(() => new ConfigDataShenlinjindanTemplateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedPlayerLevelFieldNumber = 3;

	private int NeedPlayerLevel_;

	public const int CharLevelFieldNumber = 4;

	private int CharLevel_;

	public const int InnerPowerMainLevelFieldNumber = 5;

	private int InnerPowerMainLevel_;

	public const int WeaponEnhanceLevelFieldNumber = 6;

	private int WeaponEnhanceLevel_;

	public const int EquipEnhanceLevelFieldNumber = 7;

	private int EquipEnhanceLevel_;

	public const int StargazingStarLevelFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_StargazingStarLevel_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> StargazingStarLevel_ = CommonFields.DefaultInts;

	public const int StargazingBigStarLevelFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_StargazingBigStarLevel_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> StargazingBigStarLevel_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShenlinjindanTemplateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShenlinjindanTemplateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedPlayerLevel
	{
		get
		{
			return NeedPlayerLevel_;
		}
		set
		{
			NeedPlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharLevel
	{
		get
		{
			return CharLevel_;
		}
		set
		{
			CharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerPowerMainLevel
	{
		get
		{
			return InnerPowerMainLevel_;
		}
		set
		{
			InnerPowerMainLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponEnhanceLevel
	{
		get
		{
			return WeaponEnhanceLevel_;
		}
		set
		{
			WeaponEnhanceLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipEnhanceLevel
	{
		get
		{
			return EquipEnhanceLevel_;
		}
		set
		{
			EquipEnhanceLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> StargazingStarLevel => StargazingStarLevel_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StargazingBigStarLevel => StargazingBigStarLevel_;

	[DebuggerNonUserCode]
	public ConfigDataShenlinjindanTemplateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShenlinjindanTemplateInfo(ConfigDataShenlinjindanTemplateInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NeedPlayerLevel_ = _1.NeedPlayerLevel_;
		CharLevel_ = _1.CharLevel_;
		InnerPowerMainLevel_ = _1.InnerPowerMainLevel_;
		WeaponEnhanceLevel_ = _1.WeaponEnhanceLevel_;
		EquipEnhanceLevel_ = _1.EquipEnhanceLevel_;
		StargazingStarLevel_ = _1.StargazingStarLevel_.Clone();
		StargazingBigStarLevel_ = _1.StargazingBigStarLevel_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShenlinjindanTemplateInfo Clone()
	{
		return new ConfigDataShenlinjindanTemplateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataShenlinjindanTemplateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShenlinjindanTemplateInfo _1)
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
		if (NeedPlayerLevel != _1.NeedPlayerLevel)
		{
			return false;
		}
		if (CharLevel != _1.CharLevel)
		{
			return false;
		}
		if (InnerPowerMainLevel != _1.InnerPowerMainLevel)
		{
			return false;
		}
		if (WeaponEnhanceLevel != _1.WeaponEnhanceLevel)
		{
			return false;
		}
		if (EquipEnhanceLevel != _1.EquipEnhanceLevel)
		{
			return false;
		}
		if (!StargazingStarLevel_.Equals(_1.StargazingStarLevel_))
		{
			return false;
		}
		if (!StargazingBigStarLevel_.Equals(_1.StargazingBigStarLevel_))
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
		if (NeedPlayerLevel != 0)
		{
			num ^= NeedPlayerLevel.GetHashCode();
		}
		if (CharLevel != 0)
		{
			num ^= CharLevel.GetHashCode();
		}
		if (InnerPowerMainLevel != 0)
		{
			num ^= InnerPowerMainLevel.GetHashCode();
		}
		if (WeaponEnhanceLevel != 0)
		{
			num ^= WeaponEnhanceLevel.GetHashCode();
		}
		if (EquipEnhanceLevel != 0)
		{
			num ^= EquipEnhanceLevel.GetHashCode();
		}
		num ^= StargazingStarLevel_.GetHashCode();
		num ^= StargazingBigStarLevel_.GetHashCode();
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
		if (NeedPlayerLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NeedPlayerLevel);
		}
		if (CharLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharLevel);
		}
		if (InnerPowerMainLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(InnerPowerMainLevel);
		}
		if (WeaponEnhanceLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(WeaponEnhanceLevel);
		}
		if (EquipEnhanceLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(EquipEnhanceLevel);
		}
		StargazingStarLevel_.WriteTo(_1, _repeated_StargazingStarLevel_codec);
		StargazingBigStarLevel_.WriteTo(_1, _repeated_StargazingBigStarLevel_codec);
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
		if (NeedPlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedPlayerLevel);
		}
		if (CharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharLevel);
		}
		if (InnerPowerMainLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerMainLevel);
		}
		if (WeaponEnhanceLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponEnhanceLevel);
		}
		if (EquipEnhanceLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipEnhanceLevel);
		}
		num += StargazingStarLevel_.CalculateSize(_repeated_StargazingStarLevel_codec);
		num += StargazingBigStarLevel_.CalculateSize(_repeated_StargazingBigStarLevel_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShenlinjindanTemplateInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NeedPlayerLevel != 0)
		{
			NeedPlayerLevel = _1.NeedPlayerLevel;
		}
		if (_1.CharLevel != 0)
		{
			CharLevel = _1.CharLevel;
		}
		if (_1.InnerPowerMainLevel != 0)
		{
			InnerPowerMainLevel = _1.InnerPowerMainLevel;
		}
		if (_1.WeaponEnhanceLevel != 0)
		{
			WeaponEnhanceLevel = _1.WeaponEnhanceLevel;
		}
		if (_1.EquipEnhanceLevel != 0)
		{
			EquipEnhanceLevel = _1.EquipEnhanceLevel;
		}
		if (StargazingStarLevel_ == CommonFields.DefaultInts)
		{
			StargazingStarLevel_ = CommonFields.TempInts;
			StargazingStarLevel_.Add(_1.StargazingStarLevel_);
			if (StargazingStarLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StargazingStarLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StargazingStarLevel_.Add(_1.StargazingStarLevel_);
		}
		if (StargazingBigStarLevel_ == CommonFields.DefaultInts)
		{
			StargazingBigStarLevel_ = CommonFields.TempInts;
			StargazingBigStarLevel_.Add(_1.StargazingBigStarLevel_);
			if (StargazingBigStarLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StargazingBigStarLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StargazingBigStarLevel_.Add(_1.StargazingBigStarLevel_);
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
				NeedPlayerLevel = _1.ReadInt32();
				break;
			case 32u:
				CharLevel = _1.ReadInt32();
				break;
			case 40u:
				InnerPowerMainLevel = _1.ReadInt32();
				break;
			case 48u:
				WeaponEnhanceLevel = _1.ReadInt32();
				break;
			case 56u:
				EquipEnhanceLevel = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (StargazingStarLevel_ == CommonFields.DefaultInts)
				{
					StargazingStarLevel_ = CommonFields.TempInts;
					StargazingStarLevel_.AddEntriesFrom(_1, _repeated_StargazingStarLevel_codec);
					if (StargazingStarLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StargazingStarLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StargazingStarLevel_.AddEntriesFrom(_1, _repeated_StargazingStarLevel_codec);
				}
				break;
			case 72u:
			case 74u:
				if (StargazingBigStarLevel_ == CommonFields.DefaultInts)
				{
					StargazingBigStarLevel_ = CommonFields.TempInts;
					StargazingBigStarLevel_.AddEntriesFrom(_1, _repeated_StargazingBigStarLevel_codec);
					if (StargazingBigStarLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StargazingBigStarLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StargazingBigStarLevel_.AddEntriesFrom(_1, _repeated_StargazingBigStarLevel_codec);
				}
				break;
			}
		}
	}
}
