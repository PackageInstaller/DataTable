using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTreasureCardStoreEventInfo : IMessage<ConfigDataClimbTowerTreasureCardStoreEventInfo>, IMessage, IEquatable<ConfigDataClimbTowerTreasureCardStoreEventInfo>, IDeepCloneable<ConfigDataClimbTowerTreasureCardStoreEventInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerTreasureCardStoreEventInfo> _parser = new MessageParser<ConfigDataClimbTowerTreasureCardStoreEventInfo>(() => new ConfigDataClimbTowerTreasureCardStoreEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int StoreItemsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_StoreItems_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> StoreItems_ = CommonFields.DefaultInts;

	public const int RatioFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Ratio_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Ratio_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTreasureCardStoreEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTreasureCardStoreEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> StoreItems => StoreItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Ratio => Ratio_;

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

	public string TITLE => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardStoreEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardStoreEventInfo(ConfigDataClimbTowerTreasureCardStoreEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Count_ = _1.Count_;
		StoreItems_ = _1.StoreItems_.Clone();
		Ratio_ = _1.Ratio_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardStoreEventInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardStoreEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerTreasureCardStoreEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardStoreEventInfo _1)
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
		if (Count != _1.Count)
		{
			return false;
		}
		if (!StoreItems_.Equals(_1.StoreItems_))
		{
			return false;
		}
		if (!Ratio_.Equals(_1.Ratio_))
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
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= StoreItems_.GetHashCode();
		num ^= Ratio_.GetHashCode();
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
		if (Count != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Count);
		}
		StoreItems_.WriteTo(_1, _repeated_StoreItems_codec);
		Ratio_.WriteTo(_1, _repeated_Ratio_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += StoreItems_.CalculateSize(_repeated_StoreItems_codec);
		num += Ratio_.CalculateSize(_repeated_Ratio_codec);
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
	public void MergeFrom(ConfigDataClimbTowerTreasureCardStoreEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Count != 0)
		{
			Count = _1.Count;
		}
		if (StoreItems_ == CommonFields.DefaultInts)
		{
			StoreItems_ = CommonFields.TempInts;
			StoreItems_.Add(_1.StoreItems_);
			if (StoreItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				StoreItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			StoreItems_.Add(_1.StoreItems_);
		}
		if (Ratio_ == CommonFields.DefaultInts)
		{
			Ratio_ = CommonFields.TempInts;
			Ratio_.Add(_1.Ratio_);
			if (Ratio_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Ratio_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Ratio_.Add(_1.Ratio_);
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
				Count = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (StoreItems_ == CommonFields.DefaultInts)
				{
					StoreItems_ = CommonFields.TempInts;
					StoreItems_.AddEntriesFrom(_1, _repeated_StoreItems_codec);
					if (StoreItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						StoreItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					StoreItems_.AddEntriesFrom(_1, _repeated_StoreItems_codec);
				}
				break;
			case 40u:
			case 42u:
				if (Ratio_ == CommonFields.DefaultInts)
				{
					Ratio_ = CommonFields.TempInts;
					Ratio_.AddEntriesFrom(_1, _repeated_Ratio_codec);
					if (Ratio_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Ratio_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Ratio_.AddEntriesFrom(_1, _repeated_Ratio_codec);
				}
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
