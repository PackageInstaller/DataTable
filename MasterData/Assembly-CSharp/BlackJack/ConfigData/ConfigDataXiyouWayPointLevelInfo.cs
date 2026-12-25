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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointLevelInfo(ConfigDataXiyouWayPointLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		LevelWeight_ = p1.LevelWeight_;
		GameId_ = p1.GameId_;
		MinPointCount_ = p1.MinPointCount_;
		MaxPointCount_ = p1.MaxPointCount_;
		GroupWeightItemList_ = p1.GroupWeightItemList_.Clone();
		FixedGroupIdList_ = p1.FixedGroupIdList_.Clone();
		EventAfterComplete_ = p1.EventAfterComplete_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouWayPointLevelInfo Clone()
	{
		return new ConfigDataXiyouWayPointLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouWayPointLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouWayPointLevelInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (LevelWeight != p1.LevelWeight)
		{
			return false;
		}
		if (GameId != p1.GameId)
		{
			return false;
		}
		if (MinPointCount != p1.MinPointCount)
		{
			return false;
		}
		if (MaxPointCount != p1.MaxPointCount)
		{
			return false;
		}
		if (!GroupWeightItemList_.Equals(p1.GroupWeightItemList_))
		{
			return false;
		}
		if (!FixedGroupIdList_.Equals(p1.FixedGroupIdList_))
		{
			return false;
		}
		if (EventAfterComplete != p1.EventAfterComplete)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (LevelWeight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelWeight);
		}
		if (GameId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GameId);
		}
		if (MinPointCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MinPointCount);
		}
		if (MaxPointCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MaxPointCount);
		}
		GroupWeightItemList_.WriteTo(p1, _repeated_GroupWeightItemList_codec);
		FixedGroupIdList_.WriteTo(p1, _repeated_FixedGroupIdList_codec);
		if (EventAfterComplete != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(EventAfterComplete);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescStrKey);
		}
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
	public void MergeFrom(ConfigDataXiyouWayPointLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.LevelWeight != 0)
		{
			LevelWeight = p1.LevelWeight;
		}
		if (p1.GameId != 0)
		{
			GameId = p1.GameId;
		}
		if (p1.MinPointCount != 0)
		{
			MinPointCount = p1.MinPointCount;
		}
		if (p1.MaxPointCount != 0)
		{
			MaxPointCount = p1.MaxPointCount;
		}
		if (GroupWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
		{
			GroupWeightItemList_ = CommonFields.TempXiyouWeightItems;
			GroupWeightItemList_.Add(p1.GroupWeightItemList_);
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
			GroupWeightItemList_.Add(p1.GroupWeightItemList_);
		}
		if (FixedGroupIdList_ == CommonFields.DefaultInts)
		{
			FixedGroupIdList_ = CommonFields.TempInts;
			FixedGroupIdList_.Add(p1.FixedGroupIdList_);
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
			FixedGroupIdList_.Add(p1.FixedGroupIdList_);
		}
		if (p1.EventAfterComplete != 0)
		{
			EventAfterComplete = p1.EventAfterComplete;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				Level = p1.ReadInt32();
				break;
			case 32u:
				LevelWeight = p1.ReadInt32();
				break;
			case 40u:
				GameId = p1.ReadInt32();
				break;
			case 48u:
				MinPointCount = p1.ReadInt32();
				break;
			case 56u:
				MaxPointCount = p1.ReadInt32();
				break;
			case 66u:
				if (GroupWeightItemList_ == CommonFields.DefaultXiyouWeightItems)
				{
					GroupWeightItemList_ = CommonFields.TempXiyouWeightItems;
					GroupWeightItemList_.AddEntriesFrom(p1, _repeated_GroupWeightItemList_codec);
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
					GroupWeightItemList_.AddEntriesFrom(p1, _repeated_GroupWeightItemList_codec);
				}
				break;
			case 72u:
			case 74u:
				if (FixedGroupIdList_ == CommonFields.DefaultInts)
				{
					FixedGroupIdList_ = CommonFields.TempInts;
					FixedGroupIdList_.AddEntriesFrom(p1, _repeated_FixedGroupIdList_codec);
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
					FixedGroupIdList_.AddEntriesFrom(p1, _repeated_FixedGroupIdList_codec);
				}
				break;
			case 80u:
				EventAfterComplete = p1.ReadInt32();
				break;
			case 90u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
