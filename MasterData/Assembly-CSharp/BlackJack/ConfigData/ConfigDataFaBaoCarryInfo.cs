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

	public string UnLockTipStr => ConfigDataUtils._0024Shb(UnLockTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryInfo(ConfigDataFaBaoCarryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CarryId_ = p1.CarryId_;
		SlotId_ = p1.SlotId_;
		SlotConditions_ = p1.SlotConditions_;
		SlotRatio_ = p1.SlotRatio_;
		UnlockCondInfoList_ = p1.UnlockCondInfoList_.Clone();
		UnLockTipStrKey_ = p1.UnLockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryInfo Clone()
	{
		return new ConfigDataFaBaoCarryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoCarryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoCarryInfo p1)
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
		if (CarryId != p1.CarryId)
		{
			return false;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (SlotConditions != p1.SlotConditions)
		{
			return false;
		}
		if (SlotRatio != p1.SlotRatio)
		{
			return false;
		}
		if (!UnlockCondInfoList_.Equals(p1.UnlockCondInfoList_))
		{
			return false;
		}
		if (UnLockTipStrKey != p1.UnLockTipStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CarryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CarryId);
		}
		if (SlotId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SlotId);
		}
		if (SlotConditions != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SlotConditions);
		}
		if (SlotRatio != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SlotRatio);
		}
		UnlockCondInfoList_.WriteTo(p1, _repeated_UnlockCondInfoList_codec);
		if (UnLockTipStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(UnLockTipStrKey);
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
	public void MergeFrom(ConfigDataFaBaoCarryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CarryId != 0)
		{
			CarryId = p1.CarryId;
		}
		if (p1.SlotId != 0)
		{
			SlotId = p1.SlotId;
		}
		if (p1.SlotConditions != 0)
		{
			SlotConditions = p1.SlotConditions;
		}
		if (p1.SlotRatio != 0)
		{
			SlotRatio = p1.SlotRatio;
		}
		if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
		{
			UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
			UnlockCondInfoList_.Add(p1.UnlockCondInfoList_);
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
			UnlockCondInfoList_.Add(p1.UnlockCondInfoList_);
		}
		if (p1.UnLockTipStrKey.Length != 0)
		{
			UnLockTipStrKey = p1.UnLockTipStrKey;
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
				CarryId = p1.ReadInt32();
				break;
			case 32u:
				SlotId = p1.ReadInt32();
				break;
			case 40u:
				SlotConditions = p1.ReadInt32();
				break;
			case 48u:
				SlotRatio = p1.ReadInt32();
				break;
			case 58u:
				if (UnlockCondInfoList_ == CommonFields.DefaultFaBaoCondInfos)
				{
					UnlockCondInfoList_ = CommonFields.TempFaBaoCondInfos;
					UnlockCondInfoList_.AddEntriesFrom(p1, _repeated_UnlockCondInfoList_codec);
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
					UnlockCondInfoList_.AddEntriesFrom(p1, _repeated_UnlockCondInfoList_codec);
				}
				break;
			case 66u:
				UnLockTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
