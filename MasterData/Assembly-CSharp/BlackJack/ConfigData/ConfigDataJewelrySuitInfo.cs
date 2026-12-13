using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJewelrySuitInfo : IMessage<ConfigDataJewelrySuitInfo>, IMessage, IEquatable<ConfigDataJewelrySuitInfo>, IDeepCloneable<ConfigDataJewelrySuitInfo>
{
	private Dictionary<int, ConfigDataEnchantmentScrollInfo> m_jewelryConfs = new Dictionary<int, ConfigDataEnchantmentScrollInfo>();

	private static readonly MessageParser<ConfigDataJewelrySuitInfo> _parser = new MessageParser<ConfigDataJewelrySuitInfo>(() => new ConfigDataJewelrySuitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int JewelriesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Jewelries_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Jewelries_ = CommonFields.DefaultInts;

	public const int EffectBuffId1FieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_EffectBuffId1_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> EffectBuffId1_ = CommonFields.DefaultInts;

	public const int JewelryNum1FieldNumber = 5;

	private int JewelryNum1_;

	public const int EffectBuffId2FieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_EffectBuffId2_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> EffectBuffId2_ = CommonFields.DefaultInts;

	public const int JewelryNum2FieldNumber = 7;

	private int JewelryNum2_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int Effect1NameStrKeyFieldNumber = 9;

	private string Effect1NameStrKey_ = "";

	public const int Effect2NameStrKeyFieldNumber = 10;

	private string Effect2NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJewelrySuitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJewelrySuitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Jewelries => Jewelries_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectBuffId1 => EffectBuffId1_;

	[DebuggerNonUserCode]
	public int JewelryNum1
	{
		get
		{
			return JewelryNum1_;
		}
		set
		{
			JewelryNum1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectBuffId2 => EffectBuffId2_;

	[DebuggerNonUserCode]
	public int JewelryNum2
	{
		get
		{
			return JewelryNum2_;
		}
		set
		{
			JewelryNum2_ = value;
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
	public string Effect1NameStrKey
	{
		get
		{
			return Effect1NameStrKey_;
		}
		set
		{
			Effect1NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc1 => ConfigDataUtils._0024MGb(Effect1NameStrKey);

	[DebuggerNonUserCode]
	public string Effect2NameStrKey
	{
		get
		{
			return Effect2NameStrKey_;
		}
		set
		{
			Effect2NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc2 => ConfigDataUtils._0024MGb(Effect2NameStrKey);

	public bool HaveSecondEffect()
	{
		return EffectBuffId2.Count > 0;
	}

	public bool CheckSuitActive(List<int> _1, out bool _1)
	{
		_1 = false;
		int num = 0;
		foreach (int item in _1)
		{
			if (m_jewelryConfs.ContainsKey(item))
			{
				num++;
			}
		}
		if (HaveSecondEffect() && num >= JewelryNum2)
		{
			_1 = true;
			return true;
		}
		if (num >= JewelryNum1)
		{
			return true;
		}
		return false;
	}

	public List<int> GetJewelryOfSuit(List<int> _1)
	{
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			if (m_jewelryConfs.ContainsKey(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Dictionary<int, ConfigDataEnchantmentScrollInfo> GetJewelryConf()
	{
		return m_jewelryConfs;
	}

	[DebuggerNonUserCode]
	public ConfigDataJewelrySuitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJewelrySuitInfo(ConfigDataJewelrySuitInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Jewelries_ = _1.Jewelries_.Clone();
		EffectBuffId1_ = _1.EffectBuffId1_.Clone();
		JewelryNum1_ = _1.JewelryNum1_;
		EffectBuffId2_ = _1.EffectBuffId2_.Clone();
		JewelryNum2_ = _1.JewelryNum2_;
		NameStrKey_ = _1.NameStrKey_;
		Effect1NameStrKey_ = _1.Effect1NameStrKey_;
		Effect2NameStrKey_ = _1.Effect2NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJewelrySuitInfo Clone()
	{
		return new ConfigDataJewelrySuitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJewelrySuitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJewelrySuitInfo _1)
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
		if (!Jewelries_.Equals(_1.Jewelries_))
		{
			return false;
		}
		if (!EffectBuffId1_.Equals(_1.EffectBuffId1_))
		{
			return false;
		}
		if (JewelryNum1 != _1.JewelryNum1)
		{
			return false;
		}
		if (!EffectBuffId2_.Equals(_1.EffectBuffId2_))
		{
			return false;
		}
		if (JewelryNum2 != _1.JewelryNum2)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (Effect1NameStrKey != _1.Effect1NameStrKey)
		{
			return false;
		}
		if (Effect2NameStrKey != _1.Effect2NameStrKey)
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
		num ^= Jewelries_.GetHashCode();
		num ^= EffectBuffId1_.GetHashCode();
		if (JewelryNum1 != 0)
		{
			num ^= JewelryNum1.GetHashCode();
		}
		num ^= EffectBuffId2_.GetHashCode();
		if (JewelryNum2 != 0)
		{
			num ^= JewelryNum2.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (Effect1NameStrKey.Length != 0)
		{
			num ^= Effect1NameStrKey.GetHashCode();
		}
		if (Effect2NameStrKey.Length != 0)
		{
			num ^= Effect2NameStrKey.GetHashCode();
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
		Jewelries_.WriteTo(_1, _repeated_Jewelries_codec);
		EffectBuffId1_.WriteTo(_1, _repeated_EffectBuffId1_codec);
		if (JewelryNum1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(JewelryNum1);
		}
		EffectBuffId2_.WriteTo(_1, _repeated_EffectBuffId2_codec);
		if (JewelryNum2 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(JewelryNum2);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (Effect1NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Effect1NameStrKey);
		}
		if (Effect2NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(Effect2NameStrKey);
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
		num += Jewelries_.CalculateSize(_repeated_Jewelries_codec);
		num += EffectBuffId1_.CalculateSize(_repeated_EffectBuffId1_codec);
		if (JewelryNum1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JewelryNum1);
		}
		num += EffectBuffId2_.CalculateSize(_repeated_EffectBuffId2_codec);
		if (JewelryNum2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JewelryNum2);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (Effect1NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Effect1NameStrKey);
		}
		if (Effect2NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Effect2NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJewelrySuitInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Jewelries_ == CommonFields.DefaultInts)
		{
			Jewelries_ = CommonFields.TempInts;
			Jewelries_.Add(_1.Jewelries_);
			if (Jewelries_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Jewelries_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Jewelries_.Add(_1.Jewelries_);
		}
		if (EffectBuffId1_ == CommonFields.DefaultInts)
		{
			EffectBuffId1_ = CommonFields.TempInts;
			EffectBuffId1_.Add(_1.EffectBuffId1_);
			if (EffectBuffId1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectBuffId1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectBuffId1_.Add(_1.EffectBuffId1_);
		}
		if (_1.JewelryNum1 != 0)
		{
			JewelryNum1 = _1.JewelryNum1;
		}
		if (EffectBuffId2_ == CommonFields.DefaultInts)
		{
			EffectBuffId2_ = CommonFields.TempInts;
			EffectBuffId2_.Add(_1.EffectBuffId2_);
			if (EffectBuffId2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectBuffId2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectBuffId2_.Add(_1.EffectBuffId2_);
		}
		if (_1.JewelryNum2 != 0)
		{
			JewelryNum2 = _1.JewelryNum2;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.Effect1NameStrKey.Length != 0)
		{
			Effect1NameStrKey = _1.Effect1NameStrKey;
		}
		if (_1.Effect2NameStrKey.Length != 0)
		{
			Effect2NameStrKey = _1.Effect2NameStrKey;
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
			case 26u:
				if (Jewelries_ == CommonFields.DefaultInts)
				{
					Jewelries_ = CommonFields.TempInts;
					Jewelries_.AddEntriesFrom(_1, _repeated_Jewelries_codec);
					if (Jewelries_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Jewelries_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Jewelries_.AddEntriesFrom(_1, _repeated_Jewelries_codec);
				}
				break;
			case 32u:
			case 34u:
				if (EffectBuffId1_ == CommonFields.DefaultInts)
				{
					EffectBuffId1_ = CommonFields.TempInts;
					EffectBuffId1_.AddEntriesFrom(_1, _repeated_EffectBuffId1_codec);
					if (EffectBuffId1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectBuffId1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectBuffId1_.AddEntriesFrom(_1, _repeated_EffectBuffId1_codec);
				}
				break;
			case 40u:
				JewelryNum1 = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (EffectBuffId2_ == CommonFields.DefaultInts)
				{
					EffectBuffId2_ = CommonFields.TempInts;
					EffectBuffId2_.AddEntriesFrom(_1, _repeated_EffectBuffId2_codec);
					if (EffectBuffId2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectBuffId2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectBuffId2_.AddEntriesFrom(_1, _repeated_EffectBuffId2_codec);
				}
				break;
			case 56u:
				JewelryNum2 = _1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				Effect1NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				Effect2NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
