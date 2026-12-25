using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDiceTableSetting : IMessage<ConfigDataDiceTableSetting>, IMessage, IEquatable<ConfigDataDiceTableSetting>, IDeepCloneable<ConfigDataDiceTableSetting>
{
	private static readonly MessageParser<ConfigDataDiceTableSetting> _parser = new MessageParser<ConfigDataDiceTableSetting>(() => new ConfigDataDiceTableSetting());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIDFieldNumber = 3;

	private int ActivityID_;

	public const int UITypeFieldNumber = 4;

	private DiceTableUIType UIType_;

	public const int OldCatCheckItemIdFieldNumber = 5;

	private int OldCatCheckItemId_;

	public const int DiceConsumeItemInfosFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_DiceConsumeItemInfos_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> DiceConsumeItemInfos_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDiceTableSetting> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDiceTableSettingReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DiceTableUIType UIType
	{
		get
		{
			return UIType_;
		}
		set
		{
			UIType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OldCatCheckItemId
	{
		get
		{
			return OldCatCheckItemId_;
		}
		set
		{
			OldCatCheckItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> DiceConsumeItemInfos => DiceConsumeItemInfos_;

	[DebuggerNonUserCode]
	public ConfigDataDiceTableSetting()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceTableSetting(ConfigDataDiceTableSetting p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityID_ = p1.ActivityID_;
		UIType_ = p1.UIType_;
		OldCatCheckItemId_ = p1.OldCatCheckItemId_;
		DiceConsumeItemInfos_ = p1.DiceConsumeItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceTableSetting Clone()
	{
		return new ConfigDataDiceTableSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDiceTableSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDiceTableSetting p1)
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
		if (ActivityID != p1.ActivityID)
		{
			return false;
		}
		if (UIType != p1.UIType)
		{
			return false;
		}
		if (OldCatCheckItemId != p1.OldCatCheckItemId)
		{
			return false;
		}
		if (!DiceConsumeItemInfos_.Equals(p1.DiceConsumeItemInfos_))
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
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		if (UIType != DiceTableUIType.DiceTableUIType_Unknow)
		{
			num ^= UIType.GetHashCode();
		}
		if (OldCatCheckItemId != 0)
		{
			num ^= OldCatCheckItemId.GetHashCode();
		}
		num ^= DiceConsumeItemInfos_.GetHashCode();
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
		if (ActivityID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityID);
		}
		if (UIType != DiceTableUIType.DiceTableUIType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)UIType);
		}
		if (OldCatCheckItemId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OldCatCheckItemId);
		}
		DiceConsumeItemInfos_.WriteTo(p1, _repeated_DiceConsumeItemInfos_codec);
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
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		if (UIType != DiceTableUIType.DiceTableUIType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UIType);
		}
		if (OldCatCheckItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldCatCheckItemId);
		}
		num += DiceConsumeItemInfos_.CalculateSize(_repeated_DiceConsumeItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDiceTableSetting p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityID != 0)
		{
			ActivityID = p1.ActivityID;
		}
		if (p1.UIType != DiceTableUIType.DiceTableUIType_Unknow)
		{
			UIType = p1.UIType;
		}
		if (p1.OldCatCheckItemId != 0)
		{
			OldCatCheckItemId = p1.OldCatCheckItemId;
		}
		if (DiceConsumeItemInfos_ == CommonFields.DefaultItemInfos)
		{
			DiceConsumeItemInfos_ = CommonFields.TempItemInfos;
			DiceConsumeItemInfos_.Add(p1.DiceConsumeItemInfos_);
			if (DiceConsumeItemInfos_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				DiceConsumeItemInfos_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			DiceConsumeItemInfos_.Add(p1.DiceConsumeItemInfos_);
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
				ActivityID = p1.ReadInt32();
				break;
			case 32u:
				UIType_ = (DiceTableUIType)p1.ReadEnum();
				break;
			case 40u:
				OldCatCheckItemId = p1.ReadInt32();
				break;
			case 50u:
				if (DiceConsumeItemInfos_ == CommonFields.DefaultItemInfos)
				{
					DiceConsumeItemInfos_ = CommonFields.TempItemInfos;
					DiceConsumeItemInfos_.AddEntriesFrom(p1, _repeated_DiceConsumeItemInfos_codec);
					if (DiceConsumeItemInfos_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						DiceConsumeItemInfos_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					DiceConsumeItemInfos_.AddEntriesFrom(p1, _repeated_DiceConsumeItemInfos_codec);
				}
				break;
			}
		}
	}
}
