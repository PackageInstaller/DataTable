using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWishJewelryPoolInfo : IMessage<ConfigDataWishJewelryPoolInfo>, IMessage, IEquatable<ConfigDataWishJewelryPoolInfo>, IDeepCloneable<ConfigDataWishJewelryPoolInfo>
{
	private static readonly MessageParser<ConfigDataWishJewelryPoolInfo> _parser = new MessageParser<ConfigDataWishJewelryPoolInfo>(() => new ConfigDataWishJewelryPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockConditionsFieldNumber = 3;

	private static readonly FieldCodec<PoolUnlockInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(26u, PoolUnlockInfo.Parser);

	private RepeatedField<PoolUnlockInfo> UnlockConditions_ = CommonFields.DefaultPoolUnlockInfos;

	public const int FillGroupsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FillGroups_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> FillGroups_ = CommonFields.DefaultInts;

	public const int CoreGroupIDFieldNumber = 5;

	private int CoreGroupID_;

	public const int GuaranteeTimesFieldNumber = 6;

	private int GuaranteeTimes_;

	public const int TrackUpTimesFieldNumber = 7;

	private int TrackUpTimes_;

	public const int SingleConsumeItemsFieldNumber = 8;

	private static readonly FieldCodec<ItemInfo> _repeated_SingleConsumeItems_codec = FieldCodec.ForMessage(66u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> SingleConsumeItems_ = CommonFields.DefaultItemInfos;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWishJewelryPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWishJewelryPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<PoolUnlockInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FillGroups => FillGroups_;

	[DebuggerNonUserCode]
	public int CoreGroupID
	{
		get
		{
			return CoreGroupID_;
		}
		set
		{
			CoreGroupID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuaranteeTimes
	{
		get
		{
			return GuaranteeTimes_;
		}
		set
		{
			GuaranteeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrackUpTimes
	{
		get
		{
			return TrackUpTimes_;
		}
		set
		{
			TrackUpTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> SingleConsumeItems => SingleConsumeItems_;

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
	public ConfigDataWishJewelryPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryPoolInfo(ConfigDataWishJewelryPoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockConditions_ = _1.UnlockConditions_.Clone();
		FillGroups_ = _1.FillGroups_.Clone();
		CoreGroupID_ = _1.CoreGroupID_;
		GuaranteeTimes_ = _1.GuaranteeTimes_;
		TrackUpTimes_ = _1.TrackUpTimes_;
		SingleConsumeItems_ = _1.SingleConsumeItems_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryPoolInfo Clone()
	{
		return new ConfigDataWishJewelryPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWishJewelryPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWishJewelryPoolInfo _1)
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
		if (!UnlockConditions_.Equals(_1.UnlockConditions_))
		{
			return false;
		}
		if (!FillGroups_.Equals(_1.FillGroups_))
		{
			return false;
		}
		if (CoreGroupID != _1.CoreGroupID)
		{
			return false;
		}
		if (GuaranteeTimes != _1.GuaranteeTimes)
		{
			return false;
		}
		if (TrackUpTimes != _1.TrackUpTimes)
		{
			return false;
		}
		if (!SingleConsumeItems_.Equals(_1.SingleConsumeItems_))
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
		num ^= UnlockConditions_.GetHashCode();
		num ^= FillGroups_.GetHashCode();
		if (CoreGroupID != 0)
		{
			num ^= CoreGroupID.GetHashCode();
		}
		if (GuaranteeTimes != 0)
		{
			num ^= GuaranteeTimes.GetHashCode();
		}
		if (TrackUpTimes != 0)
		{
			num ^= TrackUpTimes.GetHashCode();
		}
		num ^= SingleConsumeItems_.GetHashCode();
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
		UnlockConditions_.WriteTo(_1, _repeated_UnlockConditions_codec);
		FillGroups_.WriteTo(_1, _repeated_FillGroups_codec);
		if (CoreGroupID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CoreGroupID);
		}
		if (GuaranteeTimes != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GuaranteeTimes);
		}
		if (TrackUpTimes != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TrackUpTimes);
		}
		SingleConsumeItems_.WriteTo(_1, _repeated_SingleConsumeItems_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		num += FillGroups_.CalculateSize(_repeated_FillGroups_codec);
		if (CoreGroupID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoreGroupID);
		}
		if (GuaranteeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuaranteeTimes);
		}
		if (TrackUpTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackUpTimes);
		}
		num += SingleConsumeItems_.CalculateSize(_repeated_SingleConsumeItems_codec);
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
	public void MergeFrom(ConfigDataWishJewelryPoolInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockConditions_ == CommonFields.DefaultPoolUnlockInfos)
		{
			UnlockConditions_ = CommonFields.TempPoolUnlockInfos;
			UnlockConditions_.Add(_1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempPoolUnlockInfos = new RepeatedField<PoolUnlockInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultPoolUnlockInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(_1.UnlockConditions_);
		}
		if (FillGroups_ == CommonFields.DefaultInts)
		{
			FillGroups_ = CommonFields.TempInts;
			FillGroups_.Add(_1.FillGroups_);
			if (FillGroups_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FillGroups_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FillGroups_.Add(_1.FillGroups_);
		}
		if (_1.CoreGroupID != 0)
		{
			CoreGroupID = _1.CoreGroupID;
		}
		if (_1.GuaranteeTimes != 0)
		{
			GuaranteeTimes = _1.GuaranteeTimes;
		}
		if (_1.TrackUpTimes != 0)
		{
			TrackUpTimes = _1.TrackUpTimes;
		}
		if (SingleConsumeItems_ == CommonFields.DefaultItemInfos)
		{
			SingleConsumeItems_ = CommonFields.TempItemInfos;
			SingleConsumeItems_.Add(_1.SingleConsumeItems_);
			if (SingleConsumeItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				SingleConsumeItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			SingleConsumeItems_.Add(_1.SingleConsumeItems_);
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
			case 26u:
				if (UnlockConditions_ == CommonFields.DefaultPoolUnlockInfos)
				{
					UnlockConditions_ = CommonFields.TempPoolUnlockInfos;
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempPoolUnlockInfos = new RepeatedField<PoolUnlockInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultPoolUnlockInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(_1, _repeated_UnlockConditions_codec);
				}
				break;
			case 32u:
			case 34u:
				if (FillGroups_ == CommonFields.DefaultInts)
				{
					FillGroups_ = CommonFields.TempInts;
					FillGroups_.AddEntriesFrom(_1, _repeated_FillGroups_codec);
					if (FillGroups_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FillGroups_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FillGroups_.AddEntriesFrom(_1, _repeated_FillGroups_codec);
				}
				break;
			case 40u:
				CoreGroupID = _1.ReadInt32();
				break;
			case 48u:
				GuaranteeTimes = _1.ReadInt32();
				break;
			case 56u:
				TrackUpTimes = _1.ReadInt32();
				break;
			case 66u:
				if (SingleConsumeItems_ == CommonFields.DefaultItemInfos)
				{
					SingleConsumeItems_ = CommonFields.TempItemInfos;
					SingleConsumeItems_.AddEntriesFrom(_1, _repeated_SingleConsumeItems_codec);
					if (SingleConsumeItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						SingleConsumeItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					SingleConsumeItems_.AddEntriesFrom(_1, _repeated_SingleConsumeItems_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
