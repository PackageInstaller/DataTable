using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoCarryInfo : IMessage<ConfigDataFaBaoCarryInfo>, IMessage, IEquatable<ConfigDataFaBaoCarryInfo>, IDeepCloneable<ConfigDataFaBaoCarryInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoCarryInfo> _parser = new MessageParser<ConfigDataFaBaoCarryInfo>(() => new ConfigDataFaBaoCarryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CarryIdFieldNumber = 3;

	private int CarryId_;

	public const int SlotIdFieldNumber = 4;

	private int SlotId_;

	public const int SlotConditionsFieldNumber = 5;

	private int SlotConditions_;

	public const int SlotRatioFieldNumber = 6;

	private int SlotRatio_;

	public const int UnlockCondInfoListFieldNumber = 7;

	private static readonly FieldCodec<FaBaoCondInfo> _repeated_UnlockCondInfoList_codec = FieldCodec.ForMessage(58u, FaBaoCondInfo.Parser);

	private RepeatedField<FaBaoCondInfo> UnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;

	public const int UnLockTipStrKeyFieldNumber = 8;

	private string UnLockTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoCarryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoCarryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CarryId
	{
		get
		{
			return CarryId_;
		}
		set
		{
			CarryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotConditions
	{
		get
		{
			return SlotConditions_;
		}
		set
		{
			SlotConditions_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotRatio
	{
		get
		{
			return SlotRatio_;
		}
		set
		{
			SlotRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FaBaoCondInfo> UnlockCondInfoList => UnlockCondInfoList_;

	[DebuggerNonUserCode]
	public string UnLockTipStrKey
	{
		get
		{
			return UnLockTipStrKey_;
		}
		set
		{
			UnLockTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnLockTipStr => ConfigDataUtils._0024kGb(UnLockTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryInfo(ConfigDataFaBaoCarryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CarryId_ = _1.CarryId_;
		SlotId_ = _1.SlotId_;
		SlotConditions_ = _1.SlotConditions_;
		SlotRatio_ = _1.SlotRatio_;
		UnlockCondInfoList_ = _1.UnlockCondInfoList_.Clone();
		UnLockTipStrKey_ = _1.UnLockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryInfo Clone()
	{
		return new ConfigDataFaBaoCarryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoCarryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoCarryInfo _1)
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
		if (CarryId != _1.CarryId)
		{
			return false;
		}
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (SlotConditions != _1.SlotConditions)
		{
			return false;
		}
		if (SlotRatio != _1.SlotRatio)
		{
			return false;
		}
		if (!UnlockCondInfoList_.Equals(_1.UnlockCondInfoList_))
		{
			return false;
		}
		if (UnLockTipStrKey != _1.UnLockTipStrKey)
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
		if (CarryId != 0)
		{
			num ^= CarryId.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (SlotConditions != 0)
		{
			num ^= SlotConditions.GetHashCode();
		}
		if (SlotRatio != 0)
		{
			num ^= SlotRatio.GetHashCode();
		}
		num ^= UnlockCondInfoList_.GetHashCode();
		if (UnLockTipStrKey.Length != 0)
		{
			num ^= UnLockTipStrKey.GetHashCode();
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
		if (CarryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CarryId);
		}
		if (SlotId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SlotId);
		}
		if (SlotConditions != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SlotConditions);
		}
		if (SlotRatio != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SlotRatio);
		}
		UnlockCondInfoList_.WriteTo(_1, _repeated_UnlockCondInfoList_codec);
		if (UnLockTipStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(UnLockTipStrKey);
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
		if (CarryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarryId);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (SlotConditions != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotConditions);
		}
		if (SlotRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotRatio);
		}
		num += UnlockCondInfoList_.CalculateSize(_repeated_UnlockCondInfoList_codec);
		if (UnLockTipStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnLockTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoCarryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CarryId != 0)
		{
			CarryId = _1.CarryId;
		}
		if (_1.SlotId != 0)
		{
			SlotId = _1.SlotId;
		}
		if (_1.SlotConditions != 0)
		{
			SlotConditions = _1.SlotConditions;
		}
		if (_1.SlotRatio != 0)
		{
			SlotRatio = _1.SlotRatio;
		}
		if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
		{
			UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
			UnlockCondInfoList_.Add(_1.UnlockCondInfoList_);
			if (UnlockCondInfoList_.Count != 0)
			{
				CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
			}
			else
			{
				UnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
			}
		}
		else
		{
			UnlockCondInfoList_.Add(_1.UnlockCondInfoList_);
		}
		if (_1.UnLockTipStrKey.Length != 0)
		{
			UnLockTipStrKey = _1.UnLockTipStrKey;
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
				CarryId = _1.ReadInt32();
				break;
			case 32u:
				SlotId = _1.ReadInt32();
				break;
			case 40u:
				SlotConditions = _1.ReadInt32();
				break;
			case 48u:
				SlotRatio = _1.ReadInt32();
				break;
			case 58u:
				if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
				{
					UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
					UnlockCondInfoList_.AddEntriesFrom(_1, _repeated_UnlockCondInfoList_codec);
					if (UnlockCondInfoList_.Count != 0)
					{
						CommonFields.TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();
					}
					else
					{
						UnlockCondInfoList_ = CommonFields.DefaultFaBaoCondInfos;
					}
				}
				else
				{
					UnlockCondInfoList_.AddEntriesFrom(_1, _repeated_UnlockCondInfoList_codec);
				}
				break;
			case 66u:
				UnLockTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
