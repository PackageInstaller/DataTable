using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStoreCatDialogs : IMessage<ConfigDataStoreCatDialogs>, IMessage, IEquatable<ConfigDataStoreCatDialogs>, IDeepCloneable<ConfigDataStoreCatDialogs>
{
	private static readonly MessageParser<ConfigDataStoreCatDialogs> _parser = new MessageParser<ConfigDataStoreCatDialogs>(() => new ConfigDataStoreCatDialogs());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StoreIDFieldNumber = 3;

	private StoreId StoreID_;

	public const int RecmFieldNumber = 4;

	private int Recm_;

	public const int PerformanceIDFieldNumber = 5;

	private int PerformanceID_;

	public const int GoodsIDFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_GoodsID_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> GoodsID_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStoreCatDialogs> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStoreCatDialogsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public StoreId StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Recm
	{
		get
		{
			return Recm_;
		}
		set
		{
			Recm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PerformanceID
	{
		get
		{
			return PerformanceID_;
		}
		set
		{
			PerformanceID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GoodsID => GoodsID_;

	[DebuggerNonUserCode]
	public ConfigDataStoreCatDialogs()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreCatDialogs(ConfigDataStoreCatDialogs _1)
		: this()
	{
		ID_ = _1.ID_;
		StoreID_ = _1.StoreID_;
		Recm_ = _1.Recm_;
		PerformanceID_ = _1.PerformanceID_;
		GoodsID_ = _1.GoodsID_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreCatDialogs Clone()
	{
		return new ConfigDataStoreCatDialogs(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStoreCatDialogs);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStoreCatDialogs _1)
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
		if (StoreID != _1.StoreID)
		{
			return false;
		}
		if (Recm != _1.Recm)
		{
			return false;
		}
		if (PerformanceID != _1.PerformanceID)
		{
			return false;
		}
		if (!GoodsID_.Equals(_1.GoodsID_))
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
		if (StoreID != StoreId.StoreId_None)
		{
			num ^= StoreID.GetHashCode();
		}
		if (Recm != 0)
		{
			num ^= Recm.GetHashCode();
		}
		if (PerformanceID != 0)
		{
			num ^= PerformanceID.GetHashCode();
		}
		num ^= GoodsID_.GetHashCode();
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
		if (StoreID != StoreId.StoreId_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)StoreID);
		}
		if (Recm != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Recm);
		}
		if (PerformanceID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PerformanceID);
		}
		GoodsID_.WriteTo(_1, _repeated_GoodsID_codec);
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
		if (StoreID != StoreId.StoreId_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StoreID);
		}
		if (Recm != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Recm);
		}
		if (PerformanceID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerformanceID);
		}
		num += GoodsID_.CalculateSize(_repeated_GoodsID_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStoreCatDialogs _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StoreID != StoreId.StoreId_None)
		{
			StoreID = _1.StoreID;
		}
		if (_1.Recm != 0)
		{
			Recm = _1.Recm;
		}
		if (_1.PerformanceID != 0)
		{
			PerformanceID = _1.PerformanceID;
		}
		if (GoodsID_ == CommonFields.DefaultInts)
		{
			GoodsID_ = CommonFields.TempInts;
			GoodsID_.Add(_1.GoodsID_);
			if (GoodsID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GoodsID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GoodsID_.Add(_1.GoodsID_);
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
				StoreID_ = (StoreId)_1.ReadEnum();
				break;
			case 32u:
				Recm = _1.ReadInt32();
				break;
			case 40u:
				PerformanceID = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (GoodsID_ == CommonFields.DefaultInts)
				{
					GoodsID_ = CommonFields.TempInts;
					GoodsID_.AddEntriesFrom(_1, _repeated_GoodsID_codec);
					if (GoodsID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GoodsID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GoodsID_.AddEntriesFrom(_1, _repeated_GoodsID_codec);
				}
				break;
			}
		}
	}
}
