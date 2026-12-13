using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGiftItemFilter : IMessage<ConfigDataGiftItemFilter>, IMessage, IEquatable<ConfigDataGiftItemFilter>, IDeepCloneable<ConfigDataGiftItemFilter>
{
	private static readonly MessageParser<ConfigDataGiftItemFilter> _parser = new MessageParser<ConfigDataGiftItemFilter>(() => new ConfigDataGiftItemFilter());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FilterItemsFieldNumber = 3;

	private static readonly FieldCodec<FilterItem> _repeated_FilterItems_codec = FieldCodec.ForMessage(26u, FilterItem.Parser);

	private RepeatedField<FilterItem> FilterItems_ = CommonFields.DefaultFilterItems;

	public const int FilterIconFieldNumber = 4;

	private string FilterIcon_ = "";

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGiftItemFilter> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGiftItemFilterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<FilterItem> FilterItems => FilterItems_;

	[DebuggerNonUserCode]
	public string FilterIcon
	{
		get
		{
			return FilterIcon_;
		}
		set
		{
			FilterIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public ConfigDataGiftItemFilter()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftItemFilter(ConfigDataGiftItemFilter _1)
		: this()
	{
		ID_ = _1.ID_;
		FilterItems_ = _1.FilterItems_.Clone();
		FilterIcon_ = _1.FilterIcon_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGiftItemFilter Clone()
	{
		return new ConfigDataGiftItemFilter(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGiftItemFilter);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGiftItemFilter _1)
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
		if (!FilterItems_.Equals(_1.FilterItems_))
		{
			return false;
		}
		if (FilterIcon != _1.FilterIcon)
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
		num ^= FilterItems_.GetHashCode();
		if (FilterIcon.Length != 0)
		{
			num ^= FilterIcon.GetHashCode();
		}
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
		FilterItems_.WriteTo(_1, _repeated_FilterItems_codec);
		if (FilterIcon.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(FilterIcon);
		}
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
		num += FilterItems_.CalculateSize(_repeated_FilterItems_codec);
		if (FilterIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FilterIcon);
		}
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
	public void MergeFrom(ConfigDataGiftItemFilter _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (FilterItems_ == CommonFields.DefaultFilterItems)
		{
			FilterItems_ = CommonFields.TempFilterItems;
			FilterItems_.Add(_1.FilterItems_);
			if (FilterItems_.Count != 0)
			{
				CommonFields.TempFilterItems = new RepeatedField<FilterItem>();
			}
			else
			{
				FilterItems_ = CommonFields.DefaultFilterItems;
			}
		}
		else
		{
			FilterItems_.Add(_1.FilterItems_);
		}
		if (_1.FilterIcon.Length != 0)
		{
			FilterIcon = _1.FilterIcon;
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
			case 26u:
				if (FilterItems_ == CommonFields.DefaultFilterItems)
				{
					FilterItems_ = CommonFields.TempFilterItems;
					FilterItems_.AddEntriesFrom(_1, _repeated_FilterItems_codec);
					if (FilterItems_.Count != 0)
					{
						CommonFields.TempFilterItems = new RepeatedField<FilterItem>();
					}
					else
					{
						FilterItems_ = CommonFields.DefaultFilterItems;
					}
				}
				else
				{
					FilterItems_.AddEntriesFrom(_1, _repeated_FilterItems_codec);
				}
				break;
			case 34u:
				FilterIcon = string.Intern(_1.ReadString());
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
