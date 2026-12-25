using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationFaBaoSetupInfo : IMessage<ConfigDataGDTribulationFaBaoSetupInfo>, IMessage, IEquatable<ConfigDataGDTribulationFaBaoSetupInfo>, IDeepCloneable<ConfigDataGDTribulationFaBaoSetupInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationFaBaoSetupInfo> _parser = new MessageParser<ConfigDataGDTribulationFaBaoSetupInfo>(() => new ConfigDataGDTribulationFaBaoSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FaBaoIdFieldNumber = 3;

	private int FaBaoId_;

	public const int FaBaoSlotIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FaBaoSlotIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> FaBaoSlotIds_ = CommonFields.DefaultInts;

	public const int FaBaoStrengthIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_FaBaoStrengthIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> FaBaoStrengthIds_ = CommonFields.DefaultInts;

	public const int FaBaoRuleIdFieldNumber = 6;

	private int FaBaoRuleId_;

	public const int SlotPointItemIdFieldNumber = 7;

	private int SlotPointItemId_;

	public const int StrengthPointItemIdFieldNumber = 8;

	private int StrengthPointItemId_;

	public const int InitFaBaoLevelFieldNumber = 9;

	private int InitFaBaoLevel_;

	public const int GiveFaBaoLevelStepFieldNumber = 10;

	private int GiveFaBaoLevelStep_;

	public const int GiveFaBaoLevelFieldNumber = 11;

	private int GiveFaBaoLevel_;

	public const int GiveFaBaoLevelWeeksFieldNumber = 12;

	private int GiveFaBaoLevelWeeks_;

	public const int FaBaoExtCharFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_FaBaoExtChar_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> FaBaoExtChar_ = CommonFields.DefaultInts;

	public const int FaBaoItemIdFieldNumber = 14;

	private int FaBaoItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationFaBaoSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationFaBaoSetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FaBaoSlotIds => FaBaoSlotIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FaBaoStrengthIds => FaBaoStrengthIds_;

	[DebuggerNonUserCode]
	public int FaBaoRuleId
	{
		get
		{
			return FaBaoRuleId_;
		}
		set
		{
			FaBaoRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotPointItemId
	{
		get
		{
			return SlotPointItemId_;
		}
		set
		{
			SlotPointItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StrengthPointItemId
	{
		get
		{
			return StrengthPointItemId_;
		}
		set
		{
			StrengthPointItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitFaBaoLevel
	{
		get
		{
			return InitFaBaoLevel_;
		}
		set
		{
			InitFaBaoLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiveFaBaoLevelStep
	{
		get
		{
			return GiveFaBaoLevelStep_;
		}
		set
		{
			GiveFaBaoLevelStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiveFaBaoLevel
	{
		get
		{
			return GiveFaBaoLevel_;
		}
		set
		{
			GiveFaBaoLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiveFaBaoLevelWeeks
	{
		get
		{
			return GiveFaBaoLevelWeeks_;
		}
		set
		{
			GiveFaBaoLevelWeeks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FaBaoExtChar => FaBaoExtChar_;

	[DebuggerNonUserCode]
	public int FaBaoItemId
	{
		get
		{
			return FaBaoItemId_;
		}
		set
		{
			FaBaoItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoSetupInfo(ConfigDataGDTribulationFaBaoSetupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FaBaoId_ = p1.FaBaoId_;
		FaBaoSlotIds_ = p1.FaBaoSlotIds_.Clone();
		FaBaoStrengthIds_ = p1.FaBaoStrengthIds_.Clone();
		FaBaoRuleId_ = p1.FaBaoRuleId_;
		SlotPointItemId_ = p1.SlotPointItemId_;
		StrengthPointItemId_ = p1.StrengthPointItemId_;
		InitFaBaoLevel_ = p1.InitFaBaoLevel_;
		GiveFaBaoLevelStep_ = p1.GiveFaBaoLevelStep_;
		GiveFaBaoLevel_ = p1.GiveFaBaoLevel_;
		GiveFaBaoLevelWeeks_ = p1.GiveFaBaoLevelWeeks_;
		FaBaoExtChar_ = p1.FaBaoExtChar_.Clone();
		FaBaoItemId_ = p1.FaBaoItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoSetupInfo Clone()
	{
		return new ConfigDataGDTribulationFaBaoSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationFaBaoSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationFaBaoSetupInfo p1)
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
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		if (!FaBaoSlotIds_.Equals(p1.FaBaoSlotIds_))
		{
			return false;
		}
		if (!FaBaoStrengthIds_.Equals(p1.FaBaoStrengthIds_))
		{
			return false;
		}
		if (FaBaoRuleId != p1.FaBaoRuleId)
		{
			return false;
		}
		if (SlotPointItemId != p1.SlotPointItemId)
		{
			return false;
		}
		if (StrengthPointItemId != p1.StrengthPointItemId)
		{
			return false;
		}
		if (InitFaBaoLevel != p1.InitFaBaoLevel)
		{
			return false;
		}
		if (GiveFaBaoLevelStep != p1.GiveFaBaoLevelStep)
		{
			return false;
		}
		if (GiveFaBaoLevel != p1.GiveFaBaoLevel)
		{
			return false;
		}
		if (GiveFaBaoLevelWeeks != p1.GiveFaBaoLevelWeeks)
		{
			return false;
		}
		if (!FaBaoExtChar_.Equals(p1.FaBaoExtChar_))
		{
			return false;
		}
		if (FaBaoItemId != p1.FaBaoItemId)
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
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		num ^= FaBaoSlotIds_.GetHashCode();
		num ^= FaBaoStrengthIds_.GetHashCode();
		if (FaBaoRuleId != 0)
		{
			num ^= FaBaoRuleId.GetHashCode();
		}
		if (SlotPointItemId != 0)
		{
			num ^= SlotPointItemId.GetHashCode();
		}
		if (StrengthPointItemId != 0)
		{
			num ^= StrengthPointItemId.GetHashCode();
		}
		if (InitFaBaoLevel != 0)
		{
			num ^= InitFaBaoLevel.GetHashCode();
		}
		if (GiveFaBaoLevelStep != 0)
		{
			num ^= GiveFaBaoLevelStep.GetHashCode();
		}
		if (GiveFaBaoLevel != 0)
		{
			num ^= GiveFaBaoLevel.GetHashCode();
		}
		if (GiveFaBaoLevelWeeks != 0)
		{
			num ^= GiveFaBaoLevelWeeks.GetHashCode();
		}
		num ^= FaBaoExtChar_.GetHashCode();
		if (FaBaoItemId != 0)
		{
			num ^= FaBaoItemId.GetHashCode();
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
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FaBaoId);
		}
		FaBaoSlotIds_.WriteTo(p1, _repeated_FaBaoSlotIds_codec);
		FaBaoStrengthIds_.WriteTo(p1, _repeated_FaBaoStrengthIds_codec);
		if (FaBaoRuleId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FaBaoRuleId);
		}
		if (SlotPointItemId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SlotPointItemId);
		}
		if (StrengthPointItemId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(StrengthPointItemId);
		}
		if (InitFaBaoLevel != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(InitFaBaoLevel);
		}
		if (GiveFaBaoLevelStep != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(GiveFaBaoLevelStep);
		}
		if (GiveFaBaoLevel != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(GiveFaBaoLevel);
		}
		if (GiveFaBaoLevelWeeks != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(GiveFaBaoLevelWeeks);
		}
		FaBaoExtChar_.WriteTo(p1, _repeated_FaBaoExtChar_codec);
		if (FaBaoItemId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(FaBaoItemId);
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
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		num += FaBaoSlotIds_.CalculateSize(_repeated_FaBaoSlotIds_codec);
		num += FaBaoStrengthIds_.CalculateSize(_repeated_FaBaoStrengthIds_codec);
		if (FaBaoRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoRuleId);
		}
		if (SlotPointItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotPointItemId);
		}
		if (StrengthPointItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StrengthPointItemId);
		}
		if (InitFaBaoLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitFaBaoLevel);
		}
		if (GiveFaBaoLevelStep != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiveFaBaoLevelStep);
		}
		if (GiveFaBaoLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiveFaBaoLevel);
		}
		if (GiveFaBaoLevelWeeks != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiveFaBaoLevelWeeks);
		}
		num += FaBaoExtChar_.CalculateSize(_repeated_FaBaoExtChar_codec);
		if (FaBaoItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationFaBaoSetupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FaBaoId != 0)
		{
			FaBaoId = p1.FaBaoId;
		}
		if (FaBaoSlotIds_ == CommonFields.DefaultInts)
		{
			FaBaoSlotIds_ = CommonFields.TempInts;
			FaBaoSlotIds_.Add(p1.FaBaoSlotIds_);
			if (FaBaoSlotIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FaBaoSlotIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FaBaoSlotIds_.Add(p1.FaBaoSlotIds_);
		}
		if (FaBaoStrengthIds_ == CommonFields.DefaultInts)
		{
			FaBaoStrengthIds_ = CommonFields.TempInts;
			FaBaoStrengthIds_.Add(p1.FaBaoStrengthIds_);
			if (FaBaoStrengthIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FaBaoStrengthIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FaBaoStrengthIds_.Add(p1.FaBaoStrengthIds_);
		}
		if (p1.FaBaoRuleId != 0)
		{
			FaBaoRuleId = p1.FaBaoRuleId;
		}
		if (p1.SlotPointItemId != 0)
		{
			SlotPointItemId = p1.SlotPointItemId;
		}
		if (p1.StrengthPointItemId != 0)
		{
			StrengthPointItemId = p1.StrengthPointItemId;
		}
		if (p1.InitFaBaoLevel != 0)
		{
			InitFaBaoLevel = p1.InitFaBaoLevel;
		}
		if (p1.GiveFaBaoLevelStep != 0)
		{
			GiveFaBaoLevelStep = p1.GiveFaBaoLevelStep;
		}
		if (p1.GiveFaBaoLevel != 0)
		{
			GiveFaBaoLevel = p1.GiveFaBaoLevel;
		}
		if (p1.GiveFaBaoLevelWeeks != 0)
		{
			GiveFaBaoLevelWeeks = p1.GiveFaBaoLevelWeeks;
		}
		if (FaBaoExtChar_ == CommonFields.DefaultInts)
		{
			FaBaoExtChar_ = CommonFields.TempInts;
			FaBaoExtChar_.Add(p1.FaBaoExtChar_);
			if (FaBaoExtChar_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FaBaoExtChar_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FaBaoExtChar_.Add(p1.FaBaoExtChar_);
		}
		if (p1.FaBaoItemId != 0)
		{
			FaBaoItemId = p1.FaBaoItemId;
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
				FaBaoId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (FaBaoSlotIds_ == CommonFields.DefaultInts)
				{
					FaBaoSlotIds_ = CommonFields.TempInts;
					FaBaoSlotIds_.AddEntriesFrom(p1, _repeated_FaBaoSlotIds_codec);
					if (FaBaoSlotIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FaBaoSlotIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FaBaoSlotIds_.AddEntriesFrom(p1, _repeated_FaBaoSlotIds_codec);
				}
				break;
			case 40u:
			case 42u:
				if (FaBaoStrengthIds_ == CommonFields.DefaultInts)
				{
					FaBaoStrengthIds_ = CommonFields.TempInts;
					FaBaoStrengthIds_.AddEntriesFrom(p1, _repeated_FaBaoStrengthIds_codec);
					if (FaBaoStrengthIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FaBaoStrengthIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FaBaoStrengthIds_.AddEntriesFrom(p1, _repeated_FaBaoStrengthIds_codec);
				}
				break;
			case 48u:
				FaBaoRuleId = p1.ReadInt32();
				break;
			case 56u:
				SlotPointItemId = p1.ReadInt32();
				break;
			case 64u:
				StrengthPointItemId = p1.ReadInt32();
				break;
			case 72u:
				InitFaBaoLevel = p1.ReadInt32();
				break;
			case 80u:
				GiveFaBaoLevelStep = p1.ReadInt32();
				break;
			case 88u:
				GiveFaBaoLevel = p1.ReadInt32();
				break;
			case 96u:
				GiveFaBaoLevelWeeks = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (FaBaoExtChar_ == CommonFields.DefaultInts)
				{
					FaBaoExtChar_ = CommonFields.TempInts;
					FaBaoExtChar_.AddEntriesFrom(p1, _repeated_FaBaoExtChar_codec);
					if (FaBaoExtChar_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FaBaoExtChar_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FaBaoExtChar_.AddEntriesFrom(p1, _repeated_FaBaoExtChar_codec);
				}
				break;
			case 112u:
				FaBaoItemId = p1.ReadInt32();
				break;
			}
		}
	}
}
