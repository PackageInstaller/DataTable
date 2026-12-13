using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouWayPointGroupInfo : IMessage<ConfigDataXiyouWayPointGroupInfo>, IMessage, IEquatable<ConfigDataXiyouWayPointGroupInfo>, IDeepCloneable<ConfigDataXiyouWayPointGroupInfo>
{
	public Dictionary<int, int> WayPointId2Weight = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataXiyouWayPointGroupInfo> _parser = new MessageParser<ConfigDataXiyouWayPointGroupInfo>(() => new ConfigDataXiyouWayPointGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private XiyouWayPointType Type_;

	public const int WayPointWeightItemListFieldNumber = 4;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_WayPointWeightItemList_codec = FieldCodec.ForMessage(34u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> WayPointWeightItemList_ = CommonFields.DefaultXiyouWeightItems;

	public const int RewardDroupGroupListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RewardDroupGroupList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> RewardDroupGroupList_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouWayPointGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouWayPointGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public XiyouWayPointType Type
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
	public RepeatedField<XiyouWeightItem> WayPointWeightItemList => WayPointWeightItemList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardDroupGroupList => RewardDroupGroupList_;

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointGroupInfo(ConfigDataXiyouWayPointGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		WayPointWeightItemList_ = _1.WayPointWeightItemList_.Clone();
		RewardDroupGroupList_ = _1.RewardDroupGroupList_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointGroupInfo Clone()
	{
		return new ConfigDataXiyouWayPointGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouWayPointGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouWayPointGroupInfo _1)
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
		if (!WayPointWeightItemList_.Equals(_1.WayPointWeightItemList_))
		{
			return false;
		}
		if (!RewardDroupGroupList_.Equals(_1.RewardDroupGroupList_))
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
		if (Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			num ^= Type.GetHashCode();
		}
		num ^= WayPointWeightItemList_.GetHashCode();
		num ^= RewardDroupGroupList_.GetHashCode();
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
		if (Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		WayPointWeightItemList_.WriteTo(_1, _repeated_WayPointWeightItemList_codec);
		RewardDroupGroupList_.WriteTo(_1, _repeated_RewardDroupGroupList_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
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
		if (Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += WayPointWeightItemList_.CalculateSize(_repeated_WayPointWeightItemList_codec);
		num += RewardDroupGroupList_.CalculateSize(_repeated_RewardDroupGroupList_codec);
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
	public void MergeFrom(ConfigDataXiyouWayPointGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != XiyouWayPointType.XiyouWayPointType_None)
		{
			Type = _1.Type;
		}
		if (WayPointWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			WayPointWeightItemList_ = CommonFields.TempXiyouWeightItems;
			WayPointWeightItemList_.Add(_1.WayPointWeightItemList_);
			if (WayPointWeightItemList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				WayPointWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			WayPointWeightItemList_.Add(_1.WayPointWeightItemList_);
		}
		if (RewardDroupGroupList_ == CommonFields.DefaultInts)
		{
			RewardDroupGroupList_ = CommonFields.TempInts;
			RewardDroupGroupList_.Add(_1.RewardDroupGroupList_);
			if (RewardDroupGroupList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RewardDroupGroupList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RewardDroupGroupList_.Add(_1.RewardDroupGroupList_);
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
				Type_ = (XiyouWayPointType)_1.ReadEnum();
				break;
			case 34u:
				if (WayPointWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					WayPointWeightItemList_ = CommonFields.TempXiyouWeightItems;
					WayPointWeightItemList_.AddEntriesFrom(_1, _repeated_WayPointWeightItemList_codec);
					if (WayPointWeightItemList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						WayPointWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					WayPointWeightItemList_.AddEntriesFrom(_1, _repeated_WayPointWeightItemList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (RewardDroupGroupList_ == CommonFields.DefaultInts)
				{
					RewardDroupGroupList_ = CommonFields.TempInts;
					RewardDroupGroupList_.AddEntriesFrom(_1, _repeated_RewardDroupGroupList_codec);
					if (RewardDroupGroupList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RewardDroupGroupList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RewardDroupGroupList_.AddEntriesFrom(_1, _repeated_RewardDroupGroupList_codec);
				}
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
