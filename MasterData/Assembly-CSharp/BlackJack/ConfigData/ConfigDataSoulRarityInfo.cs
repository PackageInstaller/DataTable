using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulRarityInfo : IMessage<ConfigDataSoulRarityInfo>, IMessage, IEquatable<ConfigDataSoulRarityInfo>, IDeepCloneable<ConfigDataSoulRarityInfo>
{
	public static Dictionary<Rarity, ConfigDataSoulRarityInfo> Rarity2Info = new Dictionary<Rarity, ConfigDataSoulRarityInfo>();

	private static readonly MessageParser<ConfigDataSoulRarityInfo> _parser = new MessageParser<ConfigDataSoulRarityInfo>(() => new ConfigDataSoulRarityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RarityFieldNumber = 3;

	private Rarity Rarity_;

	public const int CountFieldNumber = 4;

	private int Count_;

	public const int LevelLimitFieldNumber = 5;

	private int LevelLimit_;

	public const int SmeltExpFieldNumber = 6;

	private int SmeltExp_;

	public const int SoulParticleIdFieldNumber = 7;

	private int SoulParticleId_;

	public const int SoulParticleCountFieldNumber = 8;

	private int SoulParticleCount_;

	public const int ResultFieldNumber = 9;

	private int Result_;

	public const int MeltedItemFieldNumber = 10;

	private int MeltedItem_;

	public const int MeltedItemQuantFieldNumber = 11;

	private int MeltedItemQuant_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulRarityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulRarityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelLimit
	{
		get
		{
			return LevelLimit_;
		}
		set
		{
			LevelLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SmeltExp
	{
		get
		{
			return SmeltExp_;
		}
		set
		{
			SmeltExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SoulParticleId
	{
		get
		{
			return SoulParticleId_;
		}
		set
		{
			SoulParticleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SoulParticleCount
	{
		get
		{
			return SoulParticleCount_;
		}
		set
		{
			SoulParticleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MeltedItem
	{
		get
		{
			return MeltedItem_;
		}
		set
		{
			MeltedItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MeltedItemQuant
	{
		get
		{
			return MeltedItemQuant_;
		}
		set
		{
			MeltedItemQuant_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRarityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRarityInfo(ConfigDataSoulRarityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Rarity_ = _1.Rarity_;
		Count_ = _1.Count_;
		LevelLimit_ = _1.LevelLimit_;
		SmeltExp_ = _1.SmeltExp_;
		SoulParticleId_ = _1.SoulParticleId_;
		SoulParticleCount_ = _1.SoulParticleCount_;
		Result_ = _1.Result_;
		MeltedItem_ = _1.MeltedItem_;
		MeltedItemQuant_ = _1.MeltedItemQuant_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRarityInfo Clone()
	{
		return new ConfigDataSoulRarityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulRarityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulRarityInfo _1)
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
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (LevelLimit != _1.LevelLimit)
		{
			return false;
		}
		if (SmeltExp != _1.SmeltExp)
		{
			return false;
		}
		if (SoulParticleId != _1.SoulParticleId)
		{
			return false;
		}
		if (SoulParticleCount != _1.SoulParticleCount)
		{
			return false;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (MeltedItem != _1.MeltedItem)
		{
			return false;
		}
		if (MeltedItemQuant != _1.MeltedItemQuant)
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
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (LevelLimit != 0)
		{
			num ^= LevelLimit.GetHashCode();
		}
		if (SmeltExp != 0)
		{
			num ^= SmeltExp.GetHashCode();
		}
		if (SoulParticleId != 0)
		{
			num ^= SoulParticleId.GetHashCode();
		}
		if (SoulParticleCount != 0)
		{
			num ^= SoulParticleCount.GetHashCode();
		}
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (MeltedItem != 0)
		{
			num ^= MeltedItem.GetHashCode();
		}
		if (MeltedItemQuant != 0)
		{
			num ^= MeltedItemQuant.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Rarity);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Count);
		}
		if (LevelLimit != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LevelLimit);
		}
		if (SmeltExp != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SmeltExp);
		}
		if (SoulParticleId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SoulParticleId);
		}
		if (SoulParticleCount != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SoulParticleCount);
		}
		if (Result != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Result);
		}
		if (MeltedItem != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(MeltedItem);
		}
		if (MeltedItemQuant != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(MeltedItemQuant);
		}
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
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (LevelLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelLimit);
		}
		if (SmeltExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SmeltExp);
		}
		if (SoulParticleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoulParticleId);
		}
		if (SoulParticleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoulParticleCount);
		}
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (MeltedItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MeltedItem);
		}
		if (MeltedItemQuant != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MeltedItemQuant);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulRarityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Rarity != Rarity.Rarity_None)
			{
				Rarity = _1.Rarity;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			if (_1.LevelLimit != 0)
			{
				LevelLimit = _1.LevelLimit;
			}
			if (_1.SmeltExp != 0)
			{
				SmeltExp = _1.SmeltExp;
			}
			if (_1.SoulParticleId != 0)
			{
				SoulParticleId = _1.SoulParticleId;
			}
			if (_1.SoulParticleCount != 0)
			{
				SoulParticleCount = _1.SoulParticleCount;
			}
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MeltedItem != 0)
			{
				MeltedItem = _1.MeltedItem;
			}
			if (_1.MeltedItemQuant != 0)
			{
				MeltedItemQuant = _1.MeltedItemQuant;
			}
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 32u:
				Count = _1.ReadInt32();
				break;
			case 40u:
				LevelLimit = _1.ReadInt32();
				break;
			case 48u:
				SmeltExp = _1.ReadInt32();
				break;
			case 56u:
				SoulParticleId = _1.ReadInt32();
				break;
			case 64u:
				SoulParticleCount = _1.ReadInt32();
				break;
			case 72u:
				Result = _1.ReadInt32();
				break;
			case 80u:
				MeltedItem = _1.ReadInt32();
				break;
			case 88u:
				MeltedItemQuant = _1.ReadInt32();
				break;
			}
		}
	}
}
