using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouChestEventInfo : IMessage<ConfigDataXiyouChestEventInfo>, IMessage, IEquatable<ConfigDataXiyouChestEventInfo>, IDeepCloneable<ConfigDataXiyouChestEventInfo>
{
	private static readonly MessageParser<ConfigDataXiyouChestEventInfo> _parser = new MessageParser<ConfigDataXiyouChestEventInfo>(() => new ConfigDataXiyouChestEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OptionCountFieldNumber = 3;

	private int OptionCount_;

	public const int RelicWeightItemListFieldNumber = 4;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_RelicWeightItemList_codec = FieldCodec.ForMessage(34u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> RelicWeightItemList_ = CommonFields.DefaultXiyouWeightItems;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouChestEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouChestEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int OptionCount
	{
		get
		{
			return OptionCount_;
		}
		set
		{
			OptionCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<XiyouWeightItem> RelicWeightItemList => RelicWeightItemList_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouChestEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChestEventInfo(ConfigDataXiyouChestEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		OptionCount_ = _1.OptionCount_;
		RelicWeightItemList_ = _1.RelicWeightItemList_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouChestEventInfo Clone()
	{
		return new ConfigDataXiyouChestEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouChestEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouChestEventInfo _1)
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
		if (OptionCount != _1.OptionCount)
		{
			return false;
		}
		if (!RelicWeightItemList_.Equals(_1.RelicWeightItemList_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (OptionCount != 0)
		{
			num ^= OptionCount.GetHashCode();
		}
		num ^= RelicWeightItemList_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (OptionCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(OptionCount);
		}
		RelicWeightItemList_.WriteTo(_1, _repeated_RelicWeightItemList_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescStrKey);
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
		if (OptionCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OptionCount);
		}
		num += RelicWeightItemList_.CalculateSize(_repeated_RelicWeightItemList_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouChestEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.OptionCount != 0)
		{
			OptionCount = _1.OptionCount;
		}
		if (RelicWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			RelicWeightItemList_ = CommonFields.TempXiyouWeightItems;
			RelicWeightItemList_.Add(_1.RelicWeightItemList_);
			if (RelicWeightItemList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				RelicWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			RelicWeightItemList_.Add(_1.RelicWeightItemList_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				OptionCount = _1.ReadInt32();
				break;
			case 34u:
				if (RelicWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					RelicWeightItemList_ = CommonFields.TempXiyouWeightItems;
					RelicWeightItemList_.AddEntriesFrom(_1, _repeated_RelicWeightItemList_codec);
					if (RelicWeightItemList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						RelicWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					RelicWeightItemList_.AddEntriesFrom(_1, _repeated_RelicWeightItemList_codec);
				}
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
