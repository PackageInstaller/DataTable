using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDivineWeaponSimpleInfo : IMessage<ProDivineWeaponSimpleInfo>, IMessage, IEquatable<ProDivineWeaponSimpleInfo>, IDeepCloneable<ProDivineWeaponSimpleInfo>
{
	private static readonly MessageParser<ProDivineWeaponSimpleInfo> _parser = new MessageParser<ProDivineWeaponSimpleInfo>(() => new ProDivineWeaponSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SkillUnitIdFieldNumber = 1;

	private int SkillUnitId_;

	public const int SkillUnitLevelFieldNumber = 2;

	private int SkillUnitLevel_;

	public const int UnitIdsForUnlockStarCrystalSlotFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UnitIdsForUnlockStarCrystalSlot_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> UnitIdsForUnlockStarCrystalSlot_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProDivineWeaponSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SkillUnitId
	{
		get
		{
			return SkillUnitId_;
		}
		set
		{
			SkillUnitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillUnitLevel
	{
		get
		{
			return SkillUnitLevel_;
		}
		set
		{
			SkillUnitLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnitIdsForUnlockStarCrystalSlot => UnitIdsForUnlockStarCrystalSlot_;

	[DebuggerNonUserCode]
	public ProDivineWeaponSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDivineWeaponSimpleInfo(ProDivineWeaponSimpleInfo _1)
		: this()
	{
		SkillUnitId_ = _1.SkillUnitId_;
		SkillUnitLevel_ = _1.SkillUnitLevel_;
		UnitIdsForUnlockStarCrystalSlot_ = _1.UnitIdsForUnlockStarCrystalSlot_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDivineWeaponSimpleInfo Clone()
	{
		return new ProDivineWeaponSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProDivineWeaponSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDivineWeaponSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SkillUnitId != _1.SkillUnitId)
		{
			return false;
		}
		if (SkillUnitLevel != _1.SkillUnitLevel)
		{
			return false;
		}
		if (!UnitIdsForUnlockStarCrystalSlot_.Equals(_1.UnitIdsForUnlockStarCrystalSlot_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SkillUnitId != 0)
		{
			num ^= SkillUnitId.GetHashCode();
		}
		if (SkillUnitLevel != 0)
		{
			num ^= SkillUnitLevel.GetHashCode();
		}
		num ^= UnitIdsForUnlockStarCrystalSlot_.GetHashCode();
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
		if (SkillUnitId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SkillUnitId);
		}
		if (SkillUnitLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SkillUnitLevel);
		}
		UnitIdsForUnlockStarCrystalSlot_.WriteTo(_1, _repeated_UnitIdsForUnlockStarCrystalSlot_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SkillUnitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillUnitId);
		}
		if (SkillUnitLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillUnitLevel);
		}
		num += UnitIdsForUnlockStarCrystalSlot_.CalculateSize(_repeated_UnitIdsForUnlockStarCrystalSlot_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDivineWeaponSimpleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SkillUnitId != 0)
			{
				SkillUnitId = _1.SkillUnitId;
			}
			if (_1.SkillUnitLevel != 0)
			{
				SkillUnitLevel = _1.SkillUnitLevel;
			}
			UnitIdsForUnlockStarCrystalSlot_.Add(_1.UnitIdsForUnlockStarCrystalSlot_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				SkillUnitId = _1.ReadInt32();
				break;
			case 16u:
				SkillUnitLevel = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				UnitIdsForUnlockStarCrystalSlot_.AddEntriesFrom(_1, _repeated_UnitIdsForUnlockStarCrystalSlot_codec);
				break;
			}
		}
	}
}
