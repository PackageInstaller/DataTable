using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaCharStatisticSetupInfo : IMessage<ConfigDataPeakArenaCharStatisticSetupInfo>, IMessage, IEquatable<ConfigDataPeakArenaCharStatisticSetupInfo>, IDeepCloneable<ConfigDataPeakArenaCharStatisticSetupInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaCharStatisticSetupInfo> _parser = new MessageParser<ConfigDataPeakArenaCharStatisticSetupInfo>(() => new ConfigDataPeakArenaCharStatisticSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AttackCharsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AttackChars_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AttackChars_ = CommonFields.DefaultInts;

	public const int AttackEliteTasksFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AttackEliteTasks_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AttackEliteTasks_ = CommonFields.DefaultInts;

	public const int AttackBloodGroupIdFieldNumber = 5;

	private int AttackBloodGroupId_;

	public const int DefendCharsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_DefendChars_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> DefendChars_ = CommonFields.DefaultInts;

	public const int DefendEliteTasksFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_DefendEliteTasks_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> DefendEliteTasks_ = CommonFields.DefaultInts;

	public const int DefendBloodGroupIdFieldNumber = 8;

	private int DefendBloodGroupId_;

	public const int HpCharsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_HpChars_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> HpChars_ = CommonFields.DefaultInts;

	public const int HpEliteTasksFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_HpEliteTasks_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> HpEliteTasks_ = CommonFields.DefaultInts;

	public const int HpBloodGroupIdFieldNumber = 11;

	private int HpBloodGroupId_;

	public const int WarriorCharsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_WarriorChars_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> WarriorChars_ = CommonFields.DefaultInts;

	public const int WarriorEliteTasksFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_WarriorEliteTasks_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> WarriorEliteTasks_ = CommonFields.DefaultInts;

	public const int WarriorBloodGroupIdFieldNumber = 14;

	private int WarriorBloodGroupId_;

	public const int EliteStartDanFieldNumber = 15;

	private int EliteStartDan_;

	public const int TagSlotNumFieldNumber = 16;

	private int TagSlotNum_;

	public const int EliteItemIdFieldNumber = 17;

	private int EliteItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaCharStatisticSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaCharStatisticSetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AttackChars => AttackChars_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackEliteTasks => AttackEliteTasks_;

	[DebuggerNonUserCode]
	public int AttackBloodGroupId
	{
		get
		{
			return AttackBloodGroupId_;
		}
		set
		{
			AttackBloodGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendChars => DefendChars_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendEliteTasks => DefendEliteTasks_;

	[DebuggerNonUserCode]
	public int DefendBloodGroupId
	{
		get
		{
			return DefendBloodGroupId_;
		}
		set
		{
			DefendBloodGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HpChars => HpChars_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HpEliteTasks => HpEliteTasks_;

	[DebuggerNonUserCode]
	public int HpBloodGroupId
	{
		get
		{
			return HpBloodGroupId_;
		}
		set
		{
			HpBloodGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WarriorChars => WarriorChars_;

	[DebuggerNonUserCode]
	public RepeatedField<int> WarriorEliteTasks => WarriorEliteTasks_;

	[DebuggerNonUserCode]
	public int WarriorBloodGroupId
	{
		get
		{
			return WarriorBloodGroupId_;
		}
		set
		{
			WarriorBloodGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EliteStartDan
	{
		get
		{
			return EliteStartDan_;
		}
		set
		{
			EliteStartDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TagSlotNum
	{
		get
		{
			return TagSlotNum_;
		}
		set
		{
			TagSlotNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EliteItemId
	{
		get
		{
			return EliteItemId_;
		}
		set
		{
			EliteItemId_ = value;
		}
	}

	public List<int> GetEliteTaskIds(PeakArenaCharCategoryType p1)
	{
		List<int> list = new List<int>();
		switch (p1)
		{
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
			list.AddRange(AttackEliteTasks);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
			list.AddRange(DefendEliteTasks);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
			list.AddRange(HpEliteTasks);
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
			list.AddRange(WarriorEliteTasks);
			break;
		}
		return list;
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaCharStatisticSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaCharStatisticSetupInfo(ConfigDataPeakArenaCharStatisticSetupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AttackChars_ = p1.AttackChars_.Clone();
		AttackEliteTasks_ = p1.AttackEliteTasks_.Clone();
		AttackBloodGroupId_ = p1.AttackBloodGroupId_;
		DefendChars_ = p1.DefendChars_.Clone();
		DefendEliteTasks_ = p1.DefendEliteTasks_.Clone();
		DefendBloodGroupId_ = p1.DefendBloodGroupId_;
		HpChars_ = p1.HpChars_.Clone();
		HpEliteTasks_ = p1.HpEliteTasks_.Clone();
		HpBloodGroupId_ = p1.HpBloodGroupId_;
		WarriorChars_ = p1.WarriorChars_.Clone();
		WarriorEliteTasks_ = p1.WarriorEliteTasks_.Clone();
		WarriorBloodGroupId_ = p1.WarriorBloodGroupId_;
		EliteStartDan_ = p1.EliteStartDan_;
		TagSlotNum_ = p1.TagSlotNum_;
		EliteItemId_ = p1.EliteItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaCharStatisticSetupInfo Clone()
	{
		return new ConfigDataPeakArenaCharStatisticSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaCharStatisticSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaCharStatisticSetupInfo p1)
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
		if (!AttackChars_.Equals(p1.AttackChars_))
		{
			return false;
		}
		if (!AttackEliteTasks_.Equals(p1.AttackEliteTasks_))
		{
			return false;
		}
		if (AttackBloodGroupId != p1.AttackBloodGroupId)
		{
			return false;
		}
		if (!DefendChars_.Equals(p1.DefendChars_))
		{
			return false;
		}
		if (!DefendEliteTasks_.Equals(p1.DefendEliteTasks_))
		{
			return false;
		}
		if (DefendBloodGroupId != p1.DefendBloodGroupId)
		{
			return false;
		}
		if (!HpChars_.Equals(p1.HpChars_))
		{
			return false;
		}
		if (!HpEliteTasks_.Equals(p1.HpEliteTasks_))
		{
			return false;
		}
		if (HpBloodGroupId != p1.HpBloodGroupId)
		{
			return false;
		}
		if (!WarriorChars_.Equals(p1.WarriorChars_))
		{
			return false;
		}
		if (!WarriorEliteTasks_.Equals(p1.WarriorEliteTasks_))
		{
			return false;
		}
		if (WarriorBloodGroupId != p1.WarriorBloodGroupId)
		{
			return false;
		}
		if (EliteStartDan != p1.EliteStartDan)
		{
			return false;
		}
		if (TagSlotNum != p1.TagSlotNum)
		{
			return false;
		}
		if (EliteItemId != p1.EliteItemId)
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
		num ^= AttackChars_.GetHashCode();
		num ^= AttackEliteTasks_.GetHashCode();
		if (AttackBloodGroupId != 0)
		{
			num ^= AttackBloodGroupId.GetHashCode();
		}
		num ^= DefendChars_.GetHashCode();
		num ^= DefendEliteTasks_.GetHashCode();
		if (DefendBloodGroupId != 0)
		{
			num ^= DefendBloodGroupId.GetHashCode();
		}
		num ^= HpChars_.GetHashCode();
		num ^= HpEliteTasks_.GetHashCode();
		if (HpBloodGroupId != 0)
		{
			num ^= HpBloodGroupId.GetHashCode();
		}
		num ^= WarriorChars_.GetHashCode();
		num ^= WarriorEliteTasks_.GetHashCode();
		if (WarriorBloodGroupId != 0)
		{
			num ^= WarriorBloodGroupId.GetHashCode();
		}
		if (EliteStartDan != 0)
		{
			num ^= EliteStartDan.GetHashCode();
		}
		if (TagSlotNum != 0)
		{
			num ^= TagSlotNum.GetHashCode();
		}
		if (EliteItemId != 0)
		{
			num ^= EliteItemId.GetHashCode();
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
		AttackChars_.WriteTo(p1, _repeated_AttackChars_codec);
		AttackEliteTasks_.WriteTo(p1, _repeated_AttackEliteTasks_codec);
		if (AttackBloodGroupId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AttackBloodGroupId);
		}
		DefendChars_.WriteTo(p1, _repeated_DefendChars_codec);
		DefendEliteTasks_.WriteTo(p1, _repeated_DefendEliteTasks_codec);
		if (DefendBloodGroupId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DefendBloodGroupId);
		}
		HpChars_.WriteTo(p1, _repeated_HpChars_codec);
		HpEliteTasks_.WriteTo(p1, _repeated_HpEliteTasks_codec);
		if (HpBloodGroupId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(HpBloodGroupId);
		}
		WarriorChars_.WriteTo(p1, _repeated_WarriorChars_codec);
		WarriorEliteTasks_.WriteTo(p1, _repeated_WarriorEliteTasks_codec);
		if (WarriorBloodGroupId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(WarriorBloodGroupId);
		}
		if (EliteStartDan != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(EliteStartDan);
		}
		if (TagSlotNum != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(TagSlotNum);
		}
		if (EliteItemId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(EliteItemId);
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
		num += AttackChars_.CalculateSize(_repeated_AttackChars_codec);
		num += AttackEliteTasks_.CalculateSize(_repeated_AttackEliteTasks_codec);
		if (AttackBloodGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackBloodGroupId);
		}
		num += DefendChars_.CalculateSize(_repeated_DefendChars_codec);
		num += DefendEliteTasks_.CalculateSize(_repeated_DefendEliteTasks_codec);
		if (DefendBloodGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendBloodGroupId);
		}
		num += HpChars_.CalculateSize(_repeated_HpChars_codec);
		num += HpEliteTasks_.CalculateSize(_repeated_HpEliteTasks_codec);
		if (HpBloodGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpBloodGroupId);
		}
		num += WarriorChars_.CalculateSize(_repeated_WarriorChars_codec);
		num += WarriorEliteTasks_.CalculateSize(_repeated_WarriorEliteTasks_codec);
		if (WarriorBloodGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WarriorBloodGroupId);
		}
		if (EliteStartDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EliteStartDan);
		}
		if (TagSlotNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TagSlotNum);
		}
		if (EliteItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EliteItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaCharStatisticSetupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (AttackChars_ == CommonFields.DefaultInts)
		{
			AttackChars_ = CommonFields.TempInts;
			AttackChars_.Add(p1.AttackChars_);
			if (AttackChars_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackChars_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackChars_.Add(p1.AttackChars_);
		}
		if (AttackEliteTasks_ == CommonFields.DefaultInts)
		{
			AttackEliteTasks_ = CommonFields.TempInts;
			AttackEliteTasks_.Add(p1.AttackEliteTasks_);
			if (AttackEliteTasks_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AttackEliteTasks_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AttackEliteTasks_.Add(p1.AttackEliteTasks_);
		}
		if (p1.AttackBloodGroupId != 0)
		{
			AttackBloodGroupId = p1.AttackBloodGroupId;
		}
		if (DefendChars_ == CommonFields.DefaultInts)
		{
			DefendChars_ = CommonFields.TempInts;
			DefendChars_.Add(p1.DefendChars_);
			if (DefendChars_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendChars_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendChars_.Add(p1.DefendChars_);
		}
		if (DefendEliteTasks_ == CommonFields.DefaultInts)
		{
			DefendEliteTasks_ = CommonFields.TempInts;
			DefendEliteTasks_.Add(p1.DefendEliteTasks_);
			if (DefendEliteTasks_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefendEliteTasks_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefendEliteTasks_.Add(p1.DefendEliteTasks_);
		}
		if (p1.DefendBloodGroupId != 0)
		{
			DefendBloodGroupId = p1.DefendBloodGroupId;
		}
		if (HpChars_ == CommonFields.DefaultInts)
		{
			HpChars_ = CommonFields.TempInts;
			HpChars_.Add(p1.HpChars_);
			if (HpChars_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HpChars_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HpChars_.Add(p1.HpChars_);
		}
		if (HpEliteTasks_ == CommonFields.DefaultInts)
		{
			HpEliteTasks_ = CommonFields.TempInts;
			HpEliteTasks_.Add(p1.HpEliteTasks_);
			if (HpEliteTasks_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HpEliteTasks_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HpEliteTasks_.Add(p1.HpEliteTasks_);
		}
		if (p1.HpBloodGroupId != 0)
		{
			HpBloodGroupId = p1.HpBloodGroupId;
		}
		if (WarriorChars_ == CommonFields.DefaultInts)
		{
			WarriorChars_ = CommonFields.TempInts;
			WarriorChars_.Add(p1.WarriorChars_);
			if (WarriorChars_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WarriorChars_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WarriorChars_.Add(p1.WarriorChars_);
		}
		if (WarriorEliteTasks_ == CommonFields.DefaultInts)
		{
			WarriorEliteTasks_ = CommonFields.TempInts;
			WarriorEliteTasks_.Add(p1.WarriorEliteTasks_);
			if (WarriorEliteTasks_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WarriorEliteTasks_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WarriorEliteTasks_.Add(p1.WarriorEliteTasks_);
		}
		if (p1.WarriorBloodGroupId != 0)
		{
			WarriorBloodGroupId = p1.WarriorBloodGroupId;
		}
		if (p1.EliteStartDan != 0)
		{
			EliteStartDan = p1.EliteStartDan;
		}
		if (p1.TagSlotNum != 0)
		{
			TagSlotNum = p1.TagSlotNum;
		}
		if (p1.EliteItemId != 0)
		{
			EliteItemId = p1.EliteItemId;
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
				if (AttackChars_ == CommonFields.DefaultInts)
				{
					AttackChars_ = CommonFields.TempInts;
					AttackChars_.AddEntriesFrom(p1, _repeated_AttackChars_codec);
					if (AttackChars_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackChars_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackChars_.AddEntriesFrom(p1, _repeated_AttackChars_codec);
				}
				break;
			case 32u:
			case 34u:
				if (AttackEliteTasks_ == CommonFields.DefaultInts)
				{
					AttackEliteTasks_ = CommonFields.TempInts;
					AttackEliteTasks_.AddEntriesFrom(p1, _repeated_AttackEliteTasks_codec);
					if (AttackEliteTasks_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AttackEliteTasks_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AttackEliteTasks_.AddEntriesFrom(p1, _repeated_AttackEliteTasks_codec);
				}
				break;
			case 40u:
				AttackBloodGroupId = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (DefendChars_ == CommonFields.DefaultInts)
				{
					DefendChars_ = CommonFields.TempInts;
					DefendChars_.AddEntriesFrom(p1, _repeated_DefendChars_codec);
					if (DefendChars_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendChars_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendChars_.AddEntriesFrom(p1, _repeated_DefendChars_codec);
				}
				break;
			case 56u:
			case 58u:
				if (DefendEliteTasks_ == CommonFields.DefaultInts)
				{
					DefendEliteTasks_ = CommonFields.TempInts;
					DefendEliteTasks_.AddEntriesFrom(p1, _repeated_DefendEliteTasks_codec);
					if (DefendEliteTasks_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefendEliteTasks_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefendEliteTasks_.AddEntriesFrom(p1, _repeated_DefendEliteTasks_codec);
				}
				break;
			case 64u:
				DefendBloodGroupId = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (HpChars_ == CommonFields.DefaultInts)
				{
					HpChars_ = CommonFields.TempInts;
					HpChars_.AddEntriesFrom(p1, _repeated_HpChars_codec);
					if (HpChars_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HpChars_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HpChars_.AddEntriesFrom(p1, _repeated_HpChars_codec);
				}
				break;
			case 80u:
			case 82u:
				if (HpEliteTasks_ == CommonFields.DefaultInts)
				{
					HpEliteTasks_ = CommonFields.TempInts;
					HpEliteTasks_.AddEntriesFrom(p1, _repeated_HpEliteTasks_codec);
					if (HpEliteTasks_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HpEliteTasks_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HpEliteTasks_.AddEntriesFrom(p1, _repeated_HpEliteTasks_codec);
				}
				break;
			case 88u:
				HpBloodGroupId = p1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (WarriorChars_ == CommonFields.DefaultInts)
				{
					WarriorChars_ = CommonFields.TempInts;
					WarriorChars_.AddEntriesFrom(p1, _repeated_WarriorChars_codec);
					if (WarriorChars_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WarriorChars_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WarriorChars_.AddEntriesFrom(p1, _repeated_WarriorChars_codec);
				}
				break;
			case 104u:
			case 106u:
				if (WarriorEliteTasks_ == CommonFields.DefaultInts)
				{
					WarriorEliteTasks_ = CommonFields.TempInts;
					WarriorEliteTasks_.AddEntriesFrom(p1, _repeated_WarriorEliteTasks_codec);
					if (WarriorEliteTasks_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WarriorEliteTasks_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WarriorEliteTasks_.AddEntriesFrom(p1, _repeated_WarriorEliteTasks_codec);
				}
				break;
			case 112u:
				WarriorBloodGroupId = p1.ReadInt32();
				break;
			case 120u:
				EliteStartDan = p1.ReadInt32();
				break;
			case 128u:
				TagSlotNum = p1.ReadInt32();
				break;
			case 136u:
				EliteItemId = p1.ReadInt32();
				break;
			}
		}
	}
}
