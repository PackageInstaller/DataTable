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

	public ConfigDataCharacterEquipEnhanceInfo GetEquipEnhanceInfo(int _1)
	{
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in RarityInfos)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> item in rarityInfo.Section2EnhanceInfo)
			{
				if (item.Key == _1)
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
	public ConfigDataCharacterEquipInfo(ConfigDataCharacterEquipInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RarityIds_ = _1.RarityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEquipInfo Clone()
	{
		return new ConfigDataCharacterEquipInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterEquipInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEquipInfo _1)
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
		if (!RarityIds_.Equals(_1.RarityIds_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		RarityIds_.WriteTo(_1, _repeated_RarityIds_codec);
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
		num += RarityIds_.CalculateSize(_repeated_RarityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterEquipInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RarityIds_ == CommonFields.DefaultInts)
		{
			RarityIds_ = CommonFields.TempInts;
			RarityIds_.Add(_1.RarityIds_);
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
			RarityIds_.Add(_1.RarityIds_);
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
			case 26u:
				if (RarityIds_ == CommonFields.DefaultInts)
				{
					RarityIds_ = CommonFields.TempInts;
					RarityIds_.AddEntriesFrom(_1, _repeated_RarityIds_codec);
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
					RarityIds_.AddEntriesFrom(_1, _repeated_RarityIds_codec);
				}
				break;
			}
		}
	}
}
