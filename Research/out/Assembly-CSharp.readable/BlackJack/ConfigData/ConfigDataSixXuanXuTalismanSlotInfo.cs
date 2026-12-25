using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSixXuanXuTalismanSlotInfo : IMessage<ConfigDataSixXuanXuTalismanSlotInfo>, IMessage, IEquatable<ConfigDataSixXuanXuTalismanSlotInfo>, IDeepCloneable<ConfigDataSixXuanXuTalismanSlotInfo>
{
	private static readonly MessageParser<ConfigDataSixXuanXuTalismanSlotInfo> _parser = new MessageParser<ConfigDataSixXuanXuTalismanSlotInfo>(() => new ConfigDataSixXuanXuTalismanSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int SlotNumFieldNumber = 4;

	private int SlotNum_;

	public const int UnlockConditionsFieldNumber = 5;

	private static readonly FieldCodec<SixXuanXuCondition> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(42u, SixXuanXuCondition.Parser);

	private RepeatedField<SixXuanXuCondition> UnlockConditions_ = CommonFields.DefaultSixXuanXuConditions;

	public const int UnlockDescStrKeyFieldNumber = 6;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSixXuanXuTalismanSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSixXuanXuTalismanSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotNum
	{
		get
		{
			return SlotNum_;
		}
		set
		{
			SlotNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SixXuanXuCondition> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanSlotInfo(ConfigDataSixXuanXuTalismanSlotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		SlotNum_ = p1.SlotNum_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSixXuanXuTalismanSlotInfo Clone()
	{
		return new ConfigDataSixXuanXuTalismanSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSixXuanXuTalismanSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSixXuanXuTalismanSlotInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (SlotNum != p1.SlotNum)
		{
			return false;
		}
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (SlotNum != 0)
		{
			num ^= SlotNum.GetHashCode();
		}
		num ^= UnlockConditions_.GetHashCode();
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		if (SlotNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SlotNum);
		}
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(UnlockDescStrKey);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (SlotNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotNum);
		}
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSixXuanXuTalismanSlotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.SlotNum != 0)
		{
			SlotNum = p1.SlotNum;
		}
		if (UnlockConditions_ == CommonFields.DefaultSixXuanXuConditions)
		{
			UnlockConditions_ = CommonFields.TempSixXuanXuConditions;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempSixXuanXuConditions = new RepeatedField<SixXuanXuCondition>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultSixXuanXuConditions;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (p1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = p1.UnlockDescStrKey;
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
				GroupId = p1.ReadInt32();
				break;
			case 32u:
				SlotNum = p1.ReadInt32();
				break;
			case 42u:
				if (UnlockConditions_ == CommonFields.DefaultSixXuanXuConditions)
				{
					UnlockConditions_ = CommonFields.TempSixXuanXuConditions;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempSixXuanXuConditions = new RepeatedField<SixXuanXuCondition>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultSixXuanXuConditions;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 50u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
