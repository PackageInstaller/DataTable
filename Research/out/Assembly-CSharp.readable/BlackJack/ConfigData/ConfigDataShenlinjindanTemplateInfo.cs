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
	public ConfigDataShenlinjindanTemplateInfo(ConfigDataShenlinjindanTemplateInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedPlayerLevel_ = p1.NeedPlayerLevel_;
		CharLevel_ = p1.CharLevel_;
		InnerPowerMainLevel_ = p1.InnerPowerMainLevel_;
		WeaponEnhanceLevel_ = p1.WeaponEnhanceLevel_;
		EquipEnhanceLevel_ = p1.EquipEnhanceLevel_;
		StargazingStarLevel_ = p1.StargazingStarLevel_.Clone();
		StargazingBigStarLevel_ = p1.StargazingBigStarLevel_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShenlinjindanTemplateInfo Clone()
	{
		return new ConfigDataShenlinjindanTemplateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataShenlinjindanTemplateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShenlinjindanTemplateInfo p1)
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
		if (NeedPlayerLevel != p1.NeedPlayerLevel)
		{
			return false;
		}
		if (CharLevel != p1.CharLevel)
		{
			return false;
		}
		if (InnerPowerMainLevel != p1.InnerPowerMainLevel)
		{
			return false;
		}
		if (WeaponEnhanceLevel != p1.WeaponEnhanceLevel)
		{
			return false;
		}
		if (EquipEnhanceLevel != p1.EquipEnhanceLevel)
		{
			return false;
		}
		if (!StargazingStarLevel_.Equals(p1.StargazingStarLevel_))
		{
			return false;
		}
		if (!StargazingBigStarLevel_.Equals(p1.StargazingBigStarLevel_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (NeedPlayerLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NeedPlayerLevel);
		}
		if (CharLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharLevel);
		}
		if (InnerPowerMainLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InnerPowerMainLevel);
		}
		if (WeaponEnhanceLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(WeaponEnhanceLevel);
		}
		if (EquipEnhanceLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(EquipEnhanceLevel);
		}
		StargazingStarLevel_.WriteTo(p1, _repeated_StargazingStarLevel_codec);
		StargazingBigStarLevel_.WriteTo(p1, _repeated_StargazingBigStarLevel_codec);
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
	public void MergeFrom(ConfigDataShenlinjindanTemplateInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NeedPlayerLevel != 0)
		{
			NeedPlayerLevel = p1.NeedPlayerLevel;
		}
		if (p1.CharLevel != 0)
		{
			CharLevel = p1.CharLevel;
		}
		if (p1.InnerPowerMainLevel != 0)
		{
			InnerPowerMainLevel = p1.InnerPowerMainLevel;
		}
		if (p1.WeaponEnhanceLevel != 0)
		{
			WeaponEnhanceLevel = p1.WeaponEnhanceLevel;
		}
		if (p1.EquipEnhanceLevel != 0)
		{
			EquipEnhanceLevel = p1.EquipEnhanceLevel;
		}
		if (StargazingStarLevel_ == CommonFields.DefaultInts)
		{
			StargazingStarLevel_ = CommonFields.TempInts;
			StargazingStarLevel_.Add(p1.StargazingStarLevel_);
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
			StargazingStarLevel_.Add(p1.StargazingStarLevel_);
		}
		if (StargazingBigStarLevel_ == CommonFields.DefaultInts)
		{
			StargazingBigStarLevel_ = CommonFields.TempInts;
			StargazingBigStarLevel_.Add(p1.StargazingBigStarLevel_);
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
			StargazingBigStarLevel_.Add(p1.StargazingBigStarLevel_);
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
				NeedPlayerLevel = p1.ReadInt32();
				break;
			case 32u:
				CharLevel = p1.ReadInt32();
				break;
			case 40u:
				InnerPowerMainLevel = p1.ReadInt32();
				break;
			case 48u:
				WeaponEnhanceLevel = p1.ReadInt32();
				break;
			case 56u:
				EquipEnhanceLevel = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (StargazingStarLevel_ == CommonFields.DefaultInts)
				{
					StargazingStarLevel_ = CommonFields.TempInts;
					StargazingStarLevel_.AddEntriesFrom(p1, _repeated_StargazingStarLevel_codec);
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
					StargazingStarLevel_.AddEntriesFrom(p1, _repeated_StargazingStarLevel_codec);
				}
				break;
			case 72u:
			case 74u:
				if (StargazingBigStarLevel_ == CommonFields.DefaultInts)
				{
					StargazingBigStarLevel_ = CommonFields.TempInts;
					StargazingBigStarLevel_.AddEntriesFrom(p1, _repeated_StargazingBigStarLevel_codec);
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
					StargazingBigStarLevel_.AddEntriesFrom(p1, _repeated_StargazingBigStarLevel_codec);
				}
				break;
			}
		}
	}
}
