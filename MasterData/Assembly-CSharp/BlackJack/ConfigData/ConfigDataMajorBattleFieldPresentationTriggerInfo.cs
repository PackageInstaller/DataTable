using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldPresentationTriggerInfo : IMessage<ConfigDataMajorBattleFieldPresentationTriggerInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldPresentationTriggerInfo>, IDeepCloneable<ConfigDataMajorBattleFieldPresentationTriggerInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldPresentationTriggerInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldPresentationTriggerInfo>(() => new ConfigDataMajorBattleFieldPresentationTriggerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int ConditionsFieldNumber = 4;

	private static readonly FieldCodec<MajorBattleFieldPresentationConditionItem> _repeated_Conditions_codec = FieldCodec.ForMessage(34u, MajorBattleFieldPresentationConditionItem.Parser);

	private RepeatedField<MajorBattleFieldPresentationConditionItem> Conditions_ = CommonFields.DefaultMajorBattleFieldPresentationConditionItems;

	public const int PresentationIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_PresentationIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> PresentationIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldPresentationTriggerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldPresentationTriggerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<MajorBattleFieldPresentationConditionItem> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PresentationIds => PresentationIds_;

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPresentationTriggerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPresentationTriggerInfo(ConfigDataMajorBattleFieldPresentationTriggerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		Conditions_ = p1.Conditions_.Clone();
		PresentationIds_ = p1.PresentationIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPresentationTriggerInfo Clone()
	{
		return new ConfigDataMajorBattleFieldPresentationTriggerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldPresentationTriggerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldPresentationTriggerInfo p1)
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
		if (!PresentationIds_.Equals(p1.PresentationIds_))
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
		num ^= PresentationIds_.GetHashCode();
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
		PresentationIds_.WriteTo(p1, _repeated_PresentationIds_codec);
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
		num += PresentationIds_.CalculateSize(_repeated_PresentationIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldPresentationTriggerInfo p1)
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
		if (Conditions_ == CommonFields.DefaultMajorBattleFieldPresentationConditionItems)
		{
			Conditions_ = CommonFields.TempMajorBattleFieldPresentationConditionItems;
			Conditions_.Add(p1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempMajorBattleFieldPresentationConditionItems = new RepeatedField<MajorBattleFieldPresentationConditionItem>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultMajorBattleFieldPresentationConditionItems;
			}
		}
		else
		{
			Conditions_.Add(p1.Conditions_);
		}
		if (PresentationIds_ == CommonFields.DefaultInts)
		{
			PresentationIds_ = CommonFields.TempInts;
			PresentationIds_.Add(p1.PresentationIds_);
			if (PresentationIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PresentationIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PresentationIds_.Add(p1.PresentationIds_);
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
				if (Conditions_ == CommonFields.DefaultMajorBattleFieldPresentationConditionItems)
				{
					Conditions_ = CommonFields.TempMajorBattleFieldPresentationConditionItems;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempMajorBattleFieldPresentationConditionItems = new RepeatedField<MajorBattleFieldPresentationConditionItem>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultMajorBattleFieldPresentationConditionItems;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 40u:
			case 42u:
				if (PresentationIds_ == CommonFields.DefaultInts)
				{
					PresentationIds_ = CommonFields.TempInts;
					PresentationIds_.AddEntriesFrom(p1, _repeated_PresentationIds_codec);
					if (PresentationIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PresentationIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PresentationIds_.AddEntriesFrom(p1, _repeated_PresentationIds_codec);
				}
				break;
			}
		}
	}
}
