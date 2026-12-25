using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterEquipInfo : IMessage<ConfigDataCharacterEquipInfo>, IMessage, IEquatable<ConfigDataCharacterEquipInfo>, IDeepCloneable<ConfigDataCharacterEquipInfo>
{
	public List<ConfigDataCharacterEquipRarityInfo> RarityInfos = new List<ConfigDataCharacterEquipRarityInfo>();

	private static readonly MessageParser<ConfigDataCharacterEquipInfo> _parser = new MessageParser<ConfigDataCharacterEquipInfo>(() => new ConfigDataCharacterEquipInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RarityIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RarityIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RarityIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterEquipInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterEquipInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RarityIds => RarityIds_;

	public ConfigDataCharacterEquipEnhanceInfo GetEquipEnhanceInfo(int p1)
	{
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in RarityInfos)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> item in rarityInfo.Section2EnhanceInfo)
			{
				if (item.Key == p1)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public int GetEquipSectionMax()
	{
		int num = 0;
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in RarityInfos)
		{
			int val = rarityInfo.Section2EnhanceInfo.Keys.Max();
			num = Math.Max(num, val);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipInfo(ConfigDataCharacterEquipInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RarityIds_ = p1.RarityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipInfo Clone()
	{
		return new ConfigDataCharacterEquipInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterEquipInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEquipInfo p1)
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
		if (!RarityIds_.Equals(p1.RarityIds_))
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
		num ^= RarityIds_.GetHashCode();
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
		RarityIds_.WriteTo(p1, _repeated_RarityIds_codec);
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
		num += RarityIds_.CalculateSize(_repeated_RarityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterEquipInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RarityIds_ == CommonFields.DefaultInts)
		{
			RarityIds_ = CommonFields.TempInts;
			RarityIds_.Add(p1.RarityIds_);
			if (RarityIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RarityIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RarityIds_.Add(p1.RarityIds_);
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
				if (RarityIds_ == CommonFields.DefaultInts)
				{
					RarityIds_ = CommonFields.TempInts;
					RarityIds_.AddEntriesFrom(p1, _repeated_RarityIds_codec);
					if (RarityIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RarityIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RarityIds_.AddEntriesFrom(p1, _repeated_RarityIds_codec);
				}
				break;
			}
		}
	}
}
