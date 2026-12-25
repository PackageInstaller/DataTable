using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldEventInfo : IMessage<ConfigDataMajorBattleFieldEventInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldEventInfo>, IDeepCloneable<ConfigDataMajorBattleFieldEventInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldEventInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldEventInfo>(() => new ConfigDataMajorBattleFieldEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int ConditionsFieldNumber = 4;

	private static readonly FieldCodec<MajorBattleFieldEventConditionItem> _repeated_Conditions_codec = FieldCodec.ForMessage(34u, MajorBattleFieldEventConditionItem.Parser);

	private RepeatedField<MajorBattleFieldEventConditionItem> Conditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;

	public const int EffectIdFieldNumber = 5;

	private int EffectId_;

	public const int ReminderGridIdFieldNumber = 6;

	private int ReminderGridId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MajorBattleFieldEventConditionItem> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public int EffectId
	{
		get
		{
			return EffectId_;
		}
		set
		{
			EffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReminderGridId
	{
		get
		{
			return ReminderGridId_;
		}
		set
		{
			ReminderGridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEventInfo(ConfigDataMajorBattleFieldEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		Conditions_ = p1.Conditions_.Clone();
		EffectId_ = p1.EffectId_;
		ReminderGridId_ = p1.ReminderGridId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldEventInfo Clone()
	{
		return new ConfigDataMajorBattleFieldEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldEventInfo p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!Conditions_.Equals(p1.Conditions_))
		{
			return false;
		}
		if (EffectId != p1.EffectId)
		{
			return false;
		}
		if (ReminderGridId != p1.ReminderGridId)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		num ^= Conditions_.GetHashCode();
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		if (ReminderGridId != 0)
		{
			num ^= ReminderGridId.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		Conditions_.WriteTo(p1, _repeated_Conditions_codec);
		if (EffectId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EffectId);
		}
		if (ReminderGridId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ReminderGridId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		if (ReminderGridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReminderGridId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (Conditions_ == CommonFields.DefaultMajorBattleFieldEventConditionItems)
		{
			Conditions_ = CommonFields.TempMajorBattleFieldEventConditionItems;
			Conditions_.Add(p1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;
			}
		}
		else
		{
			Conditions_.Add(p1.Conditions_);
		}
		if (p1.EffectId != 0)
		{
			EffectId = p1.EffectId;
		}
		if (p1.ReminderGridId != 0)
		{
			ReminderGridId = p1.ReminderGridId;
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
				EntryId = p1.ReadInt32();
				break;
			case 34u:
				if (Conditions_ == CommonFields.DefaultMajorBattleFieldEventConditionItems)
				{
					Conditions_ = CommonFields.TempMajorBattleFieldEventConditionItems;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultMajorBattleFieldEventConditionItems;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 40u:
				EffectId = p1.ReadInt32();
				break;
			case 48u:
				ReminderGridId = p1.ReadInt32();
				break;
			}
		}
	}
}
