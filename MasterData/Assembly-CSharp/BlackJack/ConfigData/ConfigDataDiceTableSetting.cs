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
	public ConfigDataDiceTableSetting(ConfigDataDiceTableSetting _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityID_ = _1.ActivityID_;
		UIType_ = _1.UIType_;
		OldCatCheckItemId_ = _1.OldCatCheckItemId_;
		DiceConsumeItemInfos_ = _1.DiceConsumeItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDiceTableSetting Clone()
	{
		return new ConfigDataDiceTableSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDiceTableSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDiceTableSetting _1)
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
		if (ActivityID != _1.ActivityID)
		{
			return false;
		}
		if (UIType != _1.UIType)
		{
			return false;
		}
		if (OldCatCheckItemId != _1.OldCatCheckItemId)
		{
			return false;
		}
		if (!DiceConsumeItemInfos_.Equals(_1.DiceConsumeItemInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActivityID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityID);
		}
		if (UIType != DiceTableUIType.DiceTableUIType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)UIType);
		}
		if (OldCatCheckItemId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(OldCatCheckItemId);
		}
		DiceConsumeItemInfos_.WriteTo(_1, _repeated_DiceConsumeItemInfos_codec);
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
	public void MergeFrom(ConfigDataDiceTableSetting _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityID != 0)
		{
			ActivityID = _1.ActivityID;
		}
		if (_1.UIType != DiceTableUIType.DiceTableUIType_Unknow)
		{
			UIType = _1.UIType;
		}
		if (_1.OldCatCheckItemId != 0)
		{
			OldCatCheckItemId = _1.OldCatCheckItemId;
		}
		if (DiceConsumeItemInfos_ == CommonFields.DefaultItemInfos)
		{
			DiceConsumeItemInfos_ = CommonFields.TempItemInfos;
			DiceConsumeItemInfos_.Add(_1.DiceConsumeItemInfos_);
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
			DiceConsumeItemInfos_.Add(_1.DiceConsumeItemInfos_);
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
				ActivityID = _1.ReadInt32();
				break;
			case 32u:
				UIType_ = (DiceTableUIType)_1.ReadEnum();
				break;
			case 40u:
				OldCatCheckItemId = _1.ReadInt32();
				break;
			case 50u:
				if (DiceConsumeItemInfos_ == CommonFields.DefaultItemInfos)
				{
					DiceConsumeItemInfos_ = CommonFields.TempItemInfos;
					DiceConsumeItemInfos_.AddEntriesFrom(_1, _repeated_DiceConsumeItemInfos_codec);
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
					DiceConsumeItemInfos_.AddEntriesFrom(_1, _repeated_DiceConsumeItemInfos_codec);
				}
				break;
			}
		}
	}
}
