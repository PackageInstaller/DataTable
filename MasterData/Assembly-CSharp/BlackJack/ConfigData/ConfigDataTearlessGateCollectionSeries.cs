using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateCollectionSeries : IMessage<ConfigDataTearlessGateCollectionSeries>, IMessage, IEquatable<ConfigDataTearlessGateCollectionSeries>, IDeepCloneable<ConfigDataTearlessGateCollectionSeries>
{
	private static readonly MessageParser<ConfigDataTearlessGateCollectionSeries> _parser = new MessageParser<ConfigDataTearlessGateCollectionSeries>(() => new ConfigDataTearlessGateCollectionSeries());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CompleteConditionFieldNumber = 3;

	private int CompleteCondition_;

	public const int ItemListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ItemList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ItemList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateCollectionSeries> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateCollectionSeriesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CompleteCondition
	{
		get
		{
			return CompleteCondition_;
		}
		set
		{
			CompleteCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ItemList => ItemList_;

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionSeries()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionSeries(ConfigDataTearlessGateCollectionSeries _1)
		: this()
	{
		ID_ = _1.ID_;
		CompleteCondition_ = _1.CompleteCondition_;
		ItemList_ = _1.ItemList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionSeries Clone()
	{
		return new ConfigDataTearlessGateCollectionSeries(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateCollectionSeries);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateCollectionSeries _1)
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
		if (CompleteCondition != _1.CompleteCondition)
		{
			return false;
		}
		if (!ItemList_.Equals(_1.ItemList_))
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
		if (CompleteCondition != 0)
		{
			num ^= CompleteCondition.GetHashCode();
		}
		num ^= ItemList_.GetHashCode();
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
		if (CompleteCondition != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CompleteCondition);
		}
		ItemList_.WriteTo(_1, _repeated_ItemList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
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
		if (CompleteCondition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteCondition);
		}
		num += ItemList_.CalculateSize(_repeated_ItemList_codec);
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
	public void MergeFrom(ConfigDataTearlessGateCollectionSeries _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CompleteCondition != 0)
		{
			CompleteCondition = _1.CompleteCondition;
		}
		if (ItemList_ == CommonFields.DefaultInts)
		{
			ItemList_ = CommonFields.TempInts;
			ItemList_.Add(_1.ItemList_);
			if (ItemList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ItemList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ItemList_.Add(_1.ItemList_);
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
				CompleteCondition = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ItemList_ == CommonFields.DefaultInts)
				{
					ItemList_ = CommonFields.TempInts;
					ItemList_.AddEntriesFrom(_1, _repeated_ItemList_codec);
					if (ItemList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ItemList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ItemList_.AddEntriesFrom(_1, _repeated_ItemList_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
