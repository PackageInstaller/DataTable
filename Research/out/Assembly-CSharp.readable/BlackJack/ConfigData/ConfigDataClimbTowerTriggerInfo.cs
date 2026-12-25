using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTriggerInfo : IMessage<ConfigDataClimbTowerTriggerInfo>, IMessage, IEquatable<ConfigDataClimbTowerTriggerInfo>, IDeepCloneable<ConfigDataClimbTowerTriggerInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerTriggerInfo> _parser = new MessageParser<ConfigDataClimbTowerTriggerInfo>(() => new ConfigDataClimbTowerTriggerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleLevelIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BattleLevelIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BattleLevelIds_ = CommonFields.DefaultInts;

	public const int TriggersFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Triggers_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Triggers_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTriggerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTriggerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BattleLevelIds => BattleLevelIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Triggers => Triggers_;

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTriggerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTriggerInfo(ConfigDataClimbTowerTriggerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleLevelIds_ = p1.BattleLevelIds_.Clone();
		Triggers_ = p1.Triggers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTriggerInfo Clone()
	{
		return new ConfigDataClimbTowerTriggerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerTriggerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTriggerInfo p1)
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
		if (!BattleLevelIds_.Equals(p1.BattleLevelIds_))
		{
			return false;
		}
		if (!Triggers_.Equals(p1.Triggers_))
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
		num ^= BattleLevelIds_.GetHashCode();
		num ^= Triggers_.GetHashCode();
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
		BattleLevelIds_.WriteTo(p1, _repeated_BattleLevelIds_codec);
		Triggers_.WriteTo(p1, _repeated_Triggers_codec);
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
		num += BattleLevelIds_.CalculateSize(_repeated_BattleLevelIds_codec);
		num += Triggers_.CalculateSize(_repeated_Triggers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerTriggerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BattleLevelIds_ == CommonFields.DefaultInts)
		{
			BattleLevelIds_ = CommonFields.TempInts;
			BattleLevelIds_.Add(p1.BattleLevelIds_);
			if (BattleLevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleLevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleLevelIds_.Add(p1.BattleLevelIds_);
		}
		if (Triggers_ == CommonFields.DefaultInts)
		{
			Triggers_ = CommonFields.TempInts;
			Triggers_.Add(p1.Triggers_);
			if (Triggers_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Triggers_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Triggers_.Add(p1.Triggers_);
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
			case 26u:
				if (BattleLevelIds_ == CommonFields.DefaultInts)
				{
					BattleLevelIds_ = CommonFields.TempInts;
					BattleLevelIds_.AddEntriesFrom(p1, _repeated_BattleLevelIds_codec);
					if (BattleLevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleLevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleLevelIds_.AddEntriesFrom(p1, _repeated_BattleLevelIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (Triggers_ == CommonFields.DefaultInts)
				{
					Triggers_ = CommonFields.TempInts;
					Triggers_.AddEntriesFrom(p1, _repeated_Triggers_codec);
					if (Triggers_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Triggers_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Triggers_.AddEntriesFrom(p1, _repeated_Triggers_codec);
				}
				break;
			}
		}
	}
}
