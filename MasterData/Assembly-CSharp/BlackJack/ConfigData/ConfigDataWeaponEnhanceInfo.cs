using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWeaponEnhanceInfo : IMessage<ConfigDataWeaponEnhanceInfo>, IMessage, IEquatable<ConfigDataWeaponEnhanceInfo>, IDeepCloneable<ConfigDataWeaponEnhanceInfo>
{
	public Dictionary<ActorSign, List<ItemInfo>> ActorSign2NeedItems = new Dictionary<ActorSign, List<ItemInfo>>();

	private static readonly MessageParser<ConfigDataWeaponEnhanceInfo> _parser = new MessageParser<ConfigDataWeaponEnhanceInfo>(() => new ConfigDataWeaponEnhanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LightNeedItemsFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_LightNeedItems_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> LightNeedItems_ = CommonFields.DefaultItemInfos;

	public const int ShadowNeedItemsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_ShadowNeedItems_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ShadowNeedItems_ = CommonFields.DefaultItemInfos;

	public const int NoneNeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_NoneNeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NoneNeedItems_ = CommonFields.DefaultItemInfos;

	public const int FireNeedItemsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_FireNeedItems_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> FireNeedItems_ = CommonFields.DefaultItemInfos;

	public const int IceNeedItemsFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_IceNeedItems_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> IceNeedItems_ = CommonFields.DefaultItemInfos;

	public const int ElectricityNeedItemsFieldNumber = 8;

	private static readonly FieldCodec<ItemInfo> _repeated_ElectricityNeedItems_codec = FieldCodec.ForMessage(66u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ElectricityNeedItems_ = CommonFields.DefaultItemInfos;

	public const int DuskNeedItemsFieldNumber = 9;

	private static readonly FieldCodec<ItemInfo> _repeated_DuskNeedItems_codec = FieldCodec.ForMessage(74u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> DuskNeedItems_ = CommonFields.DefaultItemInfos;

	public const int GodNeedItemsFieldNumber = 10;

	private static readonly FieldCodec<ItemInfo> _repeated_GodNeedItems_codec = FieldCodec.ForMessage(82u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> GodNeedItems_ = CommonFields.DefaultItemInfos;

	public const int DemonNeedItemsFieldNumber = 11;

	private static readonly FieldCodec<ItemInfo> _repeated_DemonNeedItems_codec = FieldCodec.ForMessage(90u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> DemonNeedItems_ = CommonFields.DefaultItemInfos;

	public const int PropertiesFieldNumber = 12;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_Properties_codec = FieldCodec.ForMessage(98u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> Properties_ = CommonFields.DefaultCommonPropertyInfos;

	public static int WeaponEnhanceMaxLv { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWeaponEnhanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWeaponEnhanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> LightNeedItems => LightNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ShadowNeedItems => ShadowNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NoneNeedItems => NoneNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> FireNeedItems => FireNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> IceNeedItems => IceNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ElectricityNeedItems => ElectricityNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> DuskNeedItems => DuskNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> GodNeedItems => GodNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> DemonNeedItems => DemonNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> Properties => Properties_;

	[DebuggerNonUserCode]
	public ConfigDataWeaponEnhanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWeaponEnhanceInfo(ConfigDataWeaponEnhanceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LightNeedItems_ = p1.LightNeedItems_.Clone();
		ShadowNeedItems_ = p1.ShadowNeedItems_.Clone();
		NoneNeedItems_ = p1.NoneNeedItems_.Clone();
		FireNeedItems_ = p1.FireNeedItems_.Clone();
		IceNeedItems_ = p1.IceNeedItems_.Clone();
		ElectricityNeedItems_ = p1.ElectricityNeedItems_.Clone();
		DuskNeedItems_ = p1.DuskNeedItems_.Clone();
		GodNeedItems_ = p1.GodNeedItems_.Clone();
		DemonNeedItems_ = p1.DemonNeedItems_.Clone();
		Properties_ = p1.Properties_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWeaponEnhanceInfo Clone()
	{
		return new ConfigDataWeaponEnhanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWeaponEnhanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWeaponEnhanceInfo p1)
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
		if (!LightNeedItems_.Equals(p1.LightNeedItems_))
		{
			return false;
		}
		if (!ShadowNeedItems_.Equals(p1.ShadowNeedItems_))
		{
			return false;
		}
		if (!NoneNeedItems_.Equals(p1.NoneNeedItems_))
		{
			return false;
		}
		if (!FireNeedItems_.Equals(p1.FireNeedItems_))
		{
			return false;
		}
		if (!IceNeedItems_.Equals(p1.IceNeedItems_))
		{
			return false;
		}
		if (!ElectricityNeedItems_.Equals(p1.ElectricityNeedItems_))
		{
			return false;
		}
		if (!DuskNeedItems_.Equals(p1.DuskNeedItems_))
		{
			return false;
		}
		if (!GodNeedItems_.Equals(p1.GodNeedItems_))
		{
			return false;
		}
		if (!DemonNeedItems_.Equals(p1.DemonNeedItems_))
		{
			return false;
		}
		if (!Properties_.Equals(p1.Properties_))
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
		num ^= LightNeedItems_.GetHashCode();
		num ^= ShadowNeedItems_.GetHashCode();
		num ^= NoneNeedItems_.GetHashCode();
		num ^= FireNeedItems_.GetHashCode();
		num ^= IceNeedItems_.GetHashCode();
		num ^= ElectricityNeedItems_.GetHashCode();
		num ^= DuskNeedItems_.GetHashCode();
		num ^= GodNeedItems_.GetHashCode();
		num ^= DemonNeedItems_.GetHashCode();
		num ^= Properties_.GetHashCode();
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
		LightNeedItems_.WriteTo(p1, _repeated_LightNeedItems_codec);
		ShadowNeedItems_.WriteTo(p1, _repeated_ShadowNeedItems_codec);
		NoneNeedItems_.WriteTo(p1, _repeated_NoneNeedItems_codec);
		FireNeedItems_.WriteTo(p1, _repeated_FireNeedItems_codec);
		IceNeedItems_.WriteTo(p1, _repeated_IceNeedItems_codec);
		ElectricityNeedItems_.WriteTo(p1, _repeated_ElectricityNeedItems_codec);
		DuskNeedItems_.WriteTo(p1, _repeated_DuskNeedItems_codec);
		GodNeedItems_.WriteTo(p1, _repeated_GodNeedItems_codec);
		DemonNeedItems_.WriteTo(p1, _repeated_DemonNeedItems_codec);
		Properties_.WriteTo(p1, _repeated_Properties_codec);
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
		num += LightNeedItems_.CalculateSize(_repeated_LightNeedItems_codec);
		num += ShadowNeedItems_.CalculateSize(_repeated_ShadowNeedItems_codec);
		num += NoneNeedItems_.CalculateSize(_repeated_NoneNeedItems_codec);
		num += FireNeedItems_.CalculateSize(_repeated_FireNeedItems_codec);
		num += IceNeedItems_.CalculateSize(_repeated_IceNeedItems_codec);
		num += ElectricityNeedItems_.CalculateSize(_repeated_ElectricityNeedItems_codec);
		num += DuskNeedItems_.CalculateSize(_repeated_DuskNeedItems_codec);
		num += GodNeedItems_.CalculateSize(_repeated_GodNeedItems_codec);
		num += DemonNeedItems_.CalculateSize(_repeated_DemonNeedItems_codec);
		num += Properties_.CalculateSize(_repeated_Properties_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWeaponEnhanceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LightNeedItems_ == CommonFields.DefaultItemInfos)
		{
			LightNeedItems_ = CommonFields.TempItemInfos;
			LightNeedItems_.Add(p1.LightNeedItems_);
			if (LightNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				LightNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			LightNeedItems_.Add(p1.LightNeedItems_);
		}
		if (ShadowNeedItems_ == CommonFields.DefaultItemInfos)
		{
			ShadowNeedItems_ = CommonFields.TempItemInfos;
			ShadowNeedItems_.Add(p1.ShadowNeedItems_);
			if (ShadowNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ShadowNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ShadowNeedItems_.Add(p1.ShadowNeedItems_);
		}
		if (NoneNeedItems_ == CommonFields.DefaultItemInfos)
		{
			NoneNeedItems_ = CommonFields.TempItemInfos;
			NoneNeedItems_.Add(p1.NoneNeedItems_);
			if (NoneNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NoneNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NoneNeedItems_.Add(p1.NoneNeedItems_);
		}
		if (FireNeedItems_ == CommonFields.DefaultItemInfos)
		{
			FireNeedItems_ = CommonFields.TempItemInfos;
			FireNeedItems_.Add(p1.FireNeedItems_);
			if (FireNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				FireNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			FireNeedItems_.Add(p1.FireNeedItems_);
		}
		if (IceNeedItems_ == CommonFields.DefaultItemInfos)
		{
			IceNeedItems_ = CommonFields.TempItemInfos;
			IceNeedItems_.Add(p1.IceNeedItems_);
			if (IceNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				IceNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			IceNeedItems_.Add(p1.IceNeedItems_);
		}
		if (ElectricityNeedItems_ == CommonFields.DefaultItemInfos)
		{
			ElectricityNeedItems_ = CommonFields.TempItemInfos;
			ElectricityNeedItems_.Add(p1.ElectricityNeedItems_);
			if (ElectricityNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ElectricityNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ElectricityNeedItems_.Add(p1.ElectricityNeedItems_);
		}
		if (DuskNeedItems_ == CommonFields.DefaultItemInfos)
		{
			DuskNeedItems_ = CommonFields.TempItemInfos;
			DuskNeedItems_.Add(p1.DuskNeedItems_);
			if (DuskNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				DuskNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			DuskNeedItems_.Add(p1.DuskNeedItems_);
		}
		if (GodNeedItems_ == CommonFields.DefaultItemInfos)
		{
			GodNeedItems_ = CommonFields.TempItemInfos;
			GodNeedItems_.Add(p1.GodNeedItems_);
			if (GodNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				GodNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			GodNeedItems_.Add(p1.GodNeedItems_);
		}
		if (DemonNeedItems_ == CommonFields.DefaultItemInfos)
		{
			DemonNeedItems_ = CommonFields.TempItemInfos;
			DemonNeedItems_.Add(p1.DemonNeedItems_);
			if (DemonNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				DemonNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			DemonNeedItems_.Add(p1.DemonNeedItems_);
		}
		if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			Properties_ = CommonFields.TempCommonPropertyInfos;
			Properties_.Add(p1.Properties_);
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
			Properties_.Add(p1.Properties_);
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
			case 26u:
				if (LightNeedItems_ == CommonFields.DefaultItemInfos)
				{
					LightNeedItems_ = CommonFields.TempItemInfos;
					LightNeedItems_.AddEntriesFrom(p1, _repeated_LightNeedItems_codec);
					if (LightNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						LightNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					LightNeedItems_.AddEntriesFrom(p1, _repeated_LightNeedItems_codec);
				}
				break;
			case 34u:
				if (ShadowNeedItems_ == CommonFields.DefaultItemInfos)
				{
					ShadowNeedItems_ = CommonFields.TempItemInfos;
					ShadowNeedItems_.AddEntriesFrom(p1, _repeated_ShadowNeedItems_codec);
					if (ShadowNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ShadowNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ShadowNeedItems_.AddEntriesFrom(p1, _repeated_ShadowNeedItems_codec);
				}
				break;
			case 42u:
				if (NoneNeedItems_ == CommonFields.DefaultItemInfos)
				{
					NoneNeedItems_ = CommonFields.TempItemInfos;
					NoneNeedItems_.AddEntriesFrom(p1, _repeated_NoneNeedItems_codec);
					if (NoneNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NoneNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NoneNeedItems_.AddEntriesFrom(p1, _repeated_NoneNeedItems_codec);
				}
				break;
			case 50u:
				if (FireNeedItems_ == CommonFields.DefaultItemInfos)
				{
					FireNeedItems_ = CommonFields.TempItemInfos;
					FireNeedItems_.AddEntriesFrom(p1, _repeated_FireNeedItems_codec);
					if (FireNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						FireNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					FireNeedItems_.AddEntriesFrom(p1, _repeated_FireNeedItems_codec);
				}
				break;
			case 58u:
				if (IceNeedItems_ == CommonFields.DefaultItemInfos)
				{
					IceNeedItems_ = CommonFields.TempItemInfos;
					IceNeedItems_.AddEntriesFrom(p1, _repeated_IceNeedItems_codec);
					if (IceNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						IceNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					IceNeedItems_.AddEntriesFrom(p1, _repeated_IceNeedItems_codec);
				}
				break;
			case 66u:
				if (ElectricityNeedItems_ == CommonFields.DefaultItemInfos)
				{
					ElectricityNeedItems_ = CommonFields.TempItemInfos;
					ElectricityNeedItems_.AddEntriesFrom(p1, _repeated_ElectricityNeedItems_codec);
					if (ElectricityNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ElectricityNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ElectricityNeedItems_.AddEntriesFrom(p1, _repeated_ElectricityNeedItems_codec);
				}
				break;
			case 74u:
				if (DuskNeedItems_ == CommonFields.DefaultItemInfos)
				{
					DuskNeedItems_ = CommonFields.TempItemInfos;
					DuskNeedItems_.AddEntriesFrom(p1, _repeated_DuskNeedItems_codec);
					if (DuskNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						DuskNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					DuskNeedItems_.AddEntriesFrom(p1, _repeated_DuskNeedItems_codec);
				}
				break;
			case 82u:
				if (GodNeedItems_ == CommonFields.DefaultItemInfos)
				{
					GodNeedItems_ = CommonFields.TempItemInfos;
					GodNeedItems_.AddEntriesFrom(p1, _repeated_GodNeedItems_codec);
					if (GodNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						GodNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					GodNeedItems_.AddEntriesFrom(p1, _repeated_GodNeedItems_codec);
				}
				break;
			case 90u:
				if (DemonNeedItems_ == CommonFields.DefaultItemInfos)
				{
					DemonNeedItems_ = CommonFields.TempItemInfos;
					DemonNeedItems_.AddEntriesFrom(p1, _repeated_DemonNeedItems_codec);
					if (DemonNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						DemonNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					DemonNeedItems_.AddEntriesFrom(p1, _repeated_DemonNeedItems_codec);
				}
				break;
			case 98u:
				if (Properties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					Properties_ = CommonFields.TempCommonPropertyInfos;
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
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
					Properties_.AddEntriesFrom(p1, _repeated_Properties_codec);
				}
				break;
			}
		}
	}
}
