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
	public ConfigDataStoreCatDialogs(ConfigDataStoreCatDialogs p1)
		: this()
	{
		ID_ = p1.ID_;
		StoreID_ = p1.StoreID_;
		Recm_ = p1.Recm_;
		PerformanceID_ = p1.PerformanceID_;
		GoodsID_ = p1.GoodsID_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreCatDialogs Clone()
	{
		return new ConfigDataStoreCatDialogs(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStoreCatDialogs);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStoreCatDialogs p1)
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
		if (StoreID != p1.StoreID)
		{
			return false;
		}
		if (Recm != p1.Recm)
		{
			return false;
		}
		if (PerformanceID != p1.PerformanceID)
		{
			return false;
		}
		if (!GoodsID_.Equals(p1.GoodsID_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StoreID != StoreId.StoreId_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)StoreID);
		}
		if (Recm != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Recm);
		}
		if (PerformanceID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PerformanceID);
		}
		GoodsID_.WriteTo(p1, _repeated_GoodsID_codec);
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
	public void MergeFrom(ConfigDataStoreCatDialogs p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StoreID != StoreId.StoreId_None)
		{
			StoreID = p1.StoreID;
		}
		if (p1.Recm != 0)
		{
			Recm = p1.Recm;
		}
		if (p1.PerformanceID != 0)
		{
			PerformanceID = p1.PerformanceID;
		}
		if (GoodsID_ == CommonFields.DefaultInts)
		{
			GoodsID_ = CommonFields.TempInts;
			GoodsID_.Add(p1.GoodsID_);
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
			GoodsID_.Add(p1.GoodsID_);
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
				StoreID_ = (StoreId)p1.ReadEnum();
				break;
			case 32u:
				Recm = p1.ReadInt32();
				break;
			case 40u:
				PerformanceID = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (GoodsID_ == CommonFields.DefaultInts)
				{
					GoodsID_ = CommonFields.TempInts;
					GoodsID_.AddEntriesFrom(p1, _repeated_GoodsID_codec);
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
					GoodsID_.AddEntriesFrom(p1, _repeated_GoodsID_codec);
				}
				break;
			}
		}
	}
}
