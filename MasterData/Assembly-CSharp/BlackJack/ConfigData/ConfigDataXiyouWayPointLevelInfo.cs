using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouWayPointLevelInfo : IMessage<ConfigDataXiyouWayPointLevelInfo>, IMessage, IEquatable<ConfigDataXiyouWayPointLevelInfo>, IDeepCloneable<ConfigDataXiyouWayPointLevelInfo>
{
	public Dictionary<int, int> GroupId2Weight = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataXiyouWayPointLevelInfo> _parser = new MessageParser<ConfigDataXiyouWayPointLevelInfo>(() => new ConfigDataXiyouWayPointLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int LevelWeightFieldNumber = 4;

	private int LevelWeight_;

	public const int GameIdFieldNumber = 5;

	private int GameId_;

	public const int MinPointCountFieldNumber = 6;

	private int MinPointCount_;

	public const int MaxPointCountFieldNumber = 7;

	private int MaxPointCount_;

	public const int GroupWeightItemListFieldNumber = 8;

	private static readonly FieldCodec<XiyouWeightItem> _repeated_GroupWeightItemList_codec = FieldCodec.ForMessage(66u, XiyouWeightItem.Parser);

	private RepeatedField<XiyouWeightItem> GroupWeightItemList_ = CommonFields.DefaultXiyouWeightItems;

	public const int FixedGroupIdListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_FixedGroupIdList_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> FixedGroupIdList_ = CommonFields.DefaultInts;

	public const int EventAfterCompleteFieldNumber = 10;

	private int EventAfterComplete_;

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouWayPointLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouWayPointLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelWeight
	{
		get
		{
			return LevelWeight_;
		}
		set
		{
			LevelWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameId
	{
		get
		{
			return GameId_;
		}
		set
		{
			GameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinPointCount
	{
		get
		{
			return MinPointCount_;
		}
		set
		{
			MinPointCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxPointCount
	{
		get
		{
			return MaxPointCount_;
		}
		set
		{
			MaxPointCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<XiyouWeightItem> GroupWeightItemList => GroupWeightItemList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FixedGroupIdList => FixedGroupIdList_;

	[DebuggerNonUserCode]
	public int EventAfterComplete
	{
		get
		{
			return EventAfterComplete_;
		}
		set
		{
			EventAfterComplete_ = value;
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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointLevelInfo(ConfigDataXiyouWayPointLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		LevelWeight_ = _1.LevelWeight_;
		GameId_ = _1.GameId_;
		MinPointCount_ = _1.MinPointCount_;
		MaxPointCount_ = _1.MaxPointCount_;
		GroupWeightItemList_ = _1.GroupWeightItemList_.Clone();
		FixedGroupIdList_ = _1.FixedGroupIdList_.Clone();
		EventAfterComplete_ = _1.EventAfterComplete_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointLevelInfo Clone()
	{
		return new ConfigDataXiyouWayPointLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouWayPointLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouWayPointLevelInfo _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (LevelWeight != _1.LevelWeight)
		{
			return false;
		}
		if (GameId != _1.GameId)
		{
			return false;
		}
		if (MinPointCount != _1.MinPointCount)
		{
			return false;
		}
		if (MaxPointCount != _1.MaxPointCount)
		{
			return false;
		}
		if (!GroupWeightItemList_.Equals(_1.GroupWeightItemList_))
		{
			return false;
		}
		if (!FixedGroupIdList_.Equals(_1.FixedGroupIdList_))
		{
			return false;
		}
		if (EventAfterComplete != _1.EventAfterComplete)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (LevelWeight != 0)
		{
			num ^= LevelWeight.GetHashCode();
		}
		if (GameId != 0)
		{
			num ^= GameId.GetHashCode();
		}
		if (MinPointCount != 0)
		{
			num ^= MinPointCount.GetHashCode();
		}
		if (MaxPointCount != 0)
		{
			num ^= MaxPointCount.GetHashCode();
		}
		num ^= GroupWeightItemList_.GetHashCode();
		num ^= FixedGroupIdList_.GetHashCode();
		if (EventAfterComplete != 0)
		{
			num ^= EventAfterComplete.GetHashCode();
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
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (LevelWeight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelWeight);
		}
		if (GameId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GameId);
		}
		if (MinPointCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MinPointCount);
		}
		if (MaxPointCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MaxPointCount);
		}
		GroupWeightItemList_.WriteTo(_1, _repeated_GroupWeightItemList_codec);
		FixedGroupIdList_.WriteTo(_1, _repeated_FixedGroupIdList_codec);
		if (EventAfterComplete != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(EventAfterComplete);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (LevelWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelWeight);
		}
		if (GameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameId);
		}
		if (MinPointCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinPointCount);
		}
		if (MaxPointCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxPointCount);
		}
		num += GroupWeightItemList_.CalculateSize(_repeated_GroupWeightItemList_codec);
		num += FixedGroupIdList_.CalculateSize(_repeated_FixedGroupIdList_codec);
		if (EventAfterComplete != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventAfterComplete);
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
	public void MergeFrom(ConfigDataXiyouWayPointLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.LevelWeight != 0)
		{
			LevelWeight = _1.LevelWeight;
		}
		if (_1.GameId != 0)
		{
			GameId = _1.GameId;
		}
		if (_1.MinPointCount != 0)
		{
			MinPointCount = _1.MinPointCount;
		}
		if (_1.MaxPointCount != 0)
		{
			MaxPointCount = _1.MaxPointCount;
		}
		if (GroupWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			GroupWeightItemList_ = CommonFields.TempXiyouWeightItems;
			GroupWeightItemList_.Add(_1.GroupWeightItemList_);
			if (GroupWeightItemList_.Count != 0)
			{
				CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
			}
			else
			{
				GroupWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
			}
		}
		else
		{
			GroupWeightItemList_.Add(_1.GroupWeightItemList_);
		}
		if (FixedGroupIdList_ == CommonFields.DefaultInts)
		{
			FixedGroupIdList_ = CommonFields.TempInts;
			FixedGroupIdList_.Add(_1.FixedGroupIdList_);
			if (FixedGroupIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FixedGroupIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FixedGroupIdList_.Add(_1.FixedGroupIdList_);
		}
		if (_1.EventAfterComplete != 0)
		{
			EventAfterComplete = _1.EventAfterComplete;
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
				Level = _1.ReadInt32();
				break;
			case 32u:
				LevelWeight = _1.ReadInt32();
				break;
			case 40u:
				GameId = _1.ReadInt32();
				break;
			case 48u:
				MinPointCount = _1.ReadInt32();
				break;
			case 56u:
				MaxPointCount = _1.ReadInt32();
				break;
			case 66u:
				if (GroupWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					GroupWeightItemList_ = CommonFields.TempXiyouWeightItems;
					GroupWeightItemList_.AddEntriesFrom(_1, _repeated_GroupWeightItemList_codec);
					if (GroupWeightItemList_.Count != 0)
					{
						CommonFields.TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();
					}
					else
					{
						GroupWeightItemList_ = CommonFields.DefaultXiyouWeightItems;
					}
				}
				else
				{
					GroupWeightItemList_.AddEntriesFrom(_1, _repeated_GroupWeightItemList_codec);
				}
				break;
			case 72u:
			case 74u:
				if (FixedGroupIdList_ == CommonFields.DefaultInts)
				{
					FixedGroupIdList_ = CommonFields.TempInts;
					FixedGroupIdList_.AddEntriesFrom(_1, _repeated_FixedGroupIdList_codec);
					if (FixedGroupIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FixedGroupIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FixedGroupIdList_.AddEntriesFrom(_1, _repeated_FixedGroupIdList_codec);
				}
				break;
			case 80u:
				EventAfterComplete = _1.ReadInt32();
				break;
			case 90u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
