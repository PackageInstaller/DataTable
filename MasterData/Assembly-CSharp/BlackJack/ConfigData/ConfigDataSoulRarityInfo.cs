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
	public ConfigDataSoulRarityInfo(ConfigDataSoulRarityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Rarity_ = p1.Rarity_;
		Count_ = p1.Count_;
		LevelLimit_ = p1.LevelLimit_;
		SmeltExp_ = p1.SmeltExp_;
		SoulParticleId_ = p1.SoulParticleId_;
		SoulParticleCount_ = p1.SoulParticleCount_;
		Result_ = p1.Result_;
		MeltedItem_ = p1.MeltedItem_;
		MeltedItemQuant_ = p1.MeltedItemQuant_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulRarityInfo Clone()
	{
		return new ConfigDataSoulRarityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulRarityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulRarityInfo p1)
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
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (LevelLimit != p1.LevelLimit)
		{
			return false;
		}
		if (SmeltExp != p1.SmeltExp)
		{
			return false;
		}
		if (SoulParticleId != p1.SoulParticleId)
		{
			return false;
		}
		if (SoulParticleCount != p1.SoulParticleCount)
		{
			return false;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (MeltedItem != p1.MeltedItem)
		{
			return false;
		}
		if (MeltedItemQuant != p1.MeltedItemQuant)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Rarity);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Count);
		}
		if (LevelLimit != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LevelLimit);
		}
		if (SmeltExp != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SmeltExp);
		}
		if (SoulParticleId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SoulParticleId);
		}
		if (SoulParticleCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SoulParticleCount);
		}
		if (Result != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Result);
		}
		if (MeltedItem != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(MeltedItem);
		}
		if (MeltedItemQuant != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(MeltedItemQuant);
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
	public void MergeFrom(ConfigDataSoulRarityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Rarity != Rarity.Rarity_None)
			{
				Rarity = p1.Rarity;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.LevelLimit != 0)
			{
				LevelLimit = p1.LevelLimit;
			}
			if (p1.SmeltExp != 0)
			{
				SmeltExp = p1.SmeltExp;
			}
			if (p1.SoulParticleId != 0)
			{
				SoulParticleId = p1.SoulParticleId;
			}
			if (p1.SoulParticleCount != 0)
			{
				SoulParticleCount = p1.SoulParticleCount;
			}
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.MeltedItem != 0)
			{
				MeltedItem = p1.MeltedItem;
			}
			if (p1.MeltedItemQuant != 0)
			{
				MeltedItemQuant = p1.MeltedItemQuant;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 32u:
				Count = p1.ReadInt32();
				break;
			case 40u:
				LevelLimit = p1.ReadInt32();
				break;
			case 48u:
				SmeltExp = p1.ReadInt32();
				break;
			case 56u:
				SoulParticleId = p1.ReadInt32();
				break;
			case 64u:
				SoulParticleCount = p1.ReadInt32();
				break;
			case 72u:
				Result = p1.ReadInt32();
				break;
			case 80u:
				MeltedItem = p1.ReadInt32();
				break;
			case 88u:
				MeltedItemQuant = p1.ReadInt32();
				break;
			}
		}
	}
}
