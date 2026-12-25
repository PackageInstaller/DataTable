using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterWeaponInfo : IMessage<ConfigDataCharacterWeaponInfo>, IMessage, IEquatable<ConfigDataCharacterWeaponInfo>, IDeepCloneable<ConfigDataCharacterWeaponInfo>
{
	public List<ConfigDataWeaponGradeInfo> GradeInfos = new List<ConfigDataWeaponGradeInfo>();

	public ConfigDataDivineWeaponInfo DivineWeaponInfo;

	public int CharId;

	private static readonly MessageParser<ConfigDataCharacterWeaponInfo> _parser = new MessageParser<ConfigDataCharacterWeaponInfo>(() => new ConfigDataCharacterWeaponInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartGradeIdFieldNumber = 3;

	private int StartGradeId_;

	public const int OpenSlotEnhanceLevelsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_OpenSlotEnhanceLevels_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> OpenSlotEnhanceLevels_ = CommonFields.DefaultInts;

	public int GradeMax => GradeInfos.Count - 1;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterWeaponInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterWeaponInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StartGradeId
	{
		get
		{
			return StartGradeId_;
		}
		set
		{
			StartGradeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OpenSlotEnhanceLevels => OpenSlotEnhanceLevels_;

	[DebuggerNonUserCode]
	public ConfigDataCharacterWeaponInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterWeaponInfo(ConfigDataCharacterWeaponInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StartGradeId_ = p1.StartGradeId_;
		OpenSlotEnhanceLevels_ = p1.OpenSlotEnhanceLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterWeaponInfo Clone()
	{
		return new ConfigDataCharacterWeaponInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterWeaponInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterWeaponInfo p1)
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
		if (StartGradeId != p1.StartGradeId)
		{
			return false;
		}
		if (!OpenSlotEnhanceLevels_.Equals(p1.OpenSlotEnhanceLevels_))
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
		if (StartGradeId != 0)
		{
			num ^= StartGradeId.GetHashCode();
		}
		num ^= OpenSlotEnhanceLevels_.GetHashCode();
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
		if (StartGradeId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StartGradeId);
		}
		OpenSlotEnhanceLevels_.WriteTo(p1, _repeated_OpenSlotEnhanceLevels_codec);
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
		if (StartGradeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartGradeId);
		}
		num += OpenSlotEnhanceLevels_.CalculateSize(_repeated_OpenSlotEnhanceLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterWeaponInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StartGradeId != 0)
		{
			StartGradeId = p1.StartGradeId;
		}
		if (OpenSlotEnhanceLevels_ == CommonFields.DefaultInts)
		{
			OpenSlotEnhanceLevels_ = CommonFields.TempInts;
			OpenSlotEnhanceLevels_.Add(p1.OpenSlotEnhanceLevels_);
			if (OpenSlotEnhanceLevels_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OpenSlotEnhanceLevels_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OpenSlotEnhanceLevels_.Add(p1.OpenSlotEnhanceLevels_);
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
				StartGradeId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (OpenSlotEnhanceLevels_ == CommonFields.DefaultInts)
				{
					OpenSlotEnhanceLevels_ = CommonFields.TempInts;
					OpenSlotEnhanceLevels_.AddEntriesFrom(p1, _repeated_OpenSlotEnhanceLevels_codec);
					if (OpenSlotEnhanceLevels_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OpenSlotEnhanceLevels_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OpenSlotEnhanceLevels_.AddEntriesFrom(p1, _repeated_OpenSlotEnhanceLevels_codec);
				}
				break;
			}
		}
	}
}
