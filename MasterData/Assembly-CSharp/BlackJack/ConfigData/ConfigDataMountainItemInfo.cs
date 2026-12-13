using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainItemInfo : IMessage<ConfigDataMountainItemInfo>, IMessage, IEquatable<ConfigDataMountainItemInfo>, IDeepCloneable<ConfigDataMountainItemInfo>
{
	private static readonly MessageParser<ConfigDataMountainItemInfo> _parser = new MessageParser<ConfigDataMountainItemInfo>(() => new ConfigDataMountainItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private MountainItemType Type_;

	public const int FuncParam1FieldNumber = 4;

	private int FuncParam1_;

	public const int FuncParam2FieldNumber = 5;

	private bool FuncParam2_;

	public const int FuncParam3FieldNumber = 6;

	private static readonly FieldCodec<IntPair> _repeated_FuncParam3_codec = FieldCodec.ForMessage(50u, IntPair.Parser);

	private RepeatedField<IntPair> FuncParam3_ = CommonFields.DefaultIntPairs;

	public const int PriceFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_Price_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Price_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MountainItemType Type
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
	public int FuncParam1
	{
		get
		{
			return FuncParam1_;
		}
		set
		{
			FuncParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FuncParam2
	{
		get
		{
			return FuncParam2_;
		}
		set
		{
			FuncParam2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> FuncParam3 => FuncParam3_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Price => Price_;

	[DebuggerNonUserCode]
	public ConfigDataMountainItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainItemInfo(ConfigDataMountainItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		FuncParam1_ = _1.FuncParam1_;
		FuncParam2_ = _1.FuncParam2_;
		FuncParam3_ = _1.FuncParam3_.Clone();
		Price_ = _1.Price_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainItemInfo Clone()
	{
		return new ConfigDataMountainItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainItemInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (FuncParam1 != _1.FuncParam1)
		{
			return false;
		}
		if (FuncParam2 != _1.FuncParam2)
		{
			return false;
		}
		if (!FuncParam3_.Equals(_1.FuncParam3_))
		{
			return false;
		}
		if (!Price_.Equals(_1.Price_))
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
		if (Type != MountainItemType.MountainItemType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (FuncParam1 != 0)
		{
			num ^= FuncParam1.GetHashCode();
		}
		if (FuncParam2)
		{
			num ^= FuncParam2.GetHashCode();
		}
		num ^= FuncParam3_.GetHashCode();
		num ^= Price_.GetHashCode();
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
		if (Type != MountainItemType.MountainItemType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (FuncParam1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FuncParam1);
		}
		if (FuncParam2)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(FuncParam2);
		}
		FuncParam3_.WriteTo(_1, _repeated_FuncParam3_codec);
		Price_.WriteTo(_1, _repeated_Price_codec);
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
		if (Type != MountainItemType.MountainItemType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (FuncParam1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncParam1);
		}
		if (FuncParam2)
		{
			num += 2;
		}
		num += FuncParam3_.CalculateSize(_repeated_FuncParam3_codec);
		num += Price_.CalculateSize(_repeated_Price_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != MountainItemType.MountainItemType_None)
		{
			Type = _1.Type;
		}
		if (_1.FuncParam1 != 0)
		{
			FuncParam1 = _1.FuncParam1;
		}
		if (_1.FuncParam2)
		{
			FuncParam2 = _1.FuncParam2;
		}
		if (FuncParam3_ == CommonFields.DefaultIntPairs)
		{
			FuncParam3_ = CommonFields.TempIntPairs;
			FuncParam3_.Add(_1.FuncParam3_);
			if (FuncParam3_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				FuncParam3_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			FuncParam3_.Add(_1.FuncParam3_);
		}
		if (Price_ == CommonFields.DefaultItemInfos)
		{
			Price_ = CommonFields.TempItemInfos;
			Price_.Add(_1.Price_);
			if (Price_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Price_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Price_.Add(_1.Price_);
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
				Type_ = (MountainItemType)_1.ReadEnum();
				break;
			case 32u:
				FuncParam1 = _1.ReadInt32();
				break;
			case 40u:
				FuncParam2 = _1.ReadBool();
				break;
			case 50u:
				if (FuncParam3_ == CommonFields.DefaultIntPairs)
				{
					FuncParam3_ = CommonFields.TempIntPairs;
					FuncParam3_.AddEntriesFrom(_1, _repeated_FuncParam3_codec);
					if (FuncParam3_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						FuncParam3_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					FuncParam3_.AddEntriesFrom(_1, _repeated_FuncParam3_codec);
				}
				break;
			case 58u:
				if (Price_ == CommonFields.DefaultItemInfos)
				{
					Price_ = CommonFields.TempItemInfos;
					Price_.AddEntriesFrom(_1, _repeated_Price_codec);
					if (Price_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Price_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Price_.AddEntriesFrom(_1, _repeated_Price_codec);
				}
				break;
			}
		}
	}
}
