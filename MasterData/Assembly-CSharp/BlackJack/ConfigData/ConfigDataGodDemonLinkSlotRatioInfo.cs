using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGodDemonLinkSlotRatioInfo : IMessage<ConfigDataGodDemonLinkSlotRatioInfo>, IMessage, IEquatable<ConfigDataGodDemonLinkSlotRatioInfo>, IDeepCloneable<ConfigDataGodDemonLinkSlotRatioInfo>
{
	private static readonly MessageParser<ConfigDataGodDemonLinkSlotRatioInfo> _parser = new MessageParser<ConfigDataGodDemonLinkSlotRatioInfo>(() => new ConfigDataGodDemonLinkSlotRatioInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RarityFieldNumber = 3;

	private Rarity Rarity_;

	public const int StarFieldNumber = 4;

	private int Star_;

	public const int RatioFieldNumber = 5;

	private int Ratio_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGodDemonLinkSlotRatioInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGodDemonLinkSlotRatioInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Ratio
	{
		get
		{
			return Ratio_;
		}
		set
		{
			Ratio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGodDemonLinkSlotRatioInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGodDemonLinkSlotRatioInfo(ConfigDataGodDemonLinkSlotRatioInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Rarity_ = p1.Rarity_;
		Star_ = p1.Star_;
		Ratio_ = p1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGodDemonLinkSlotRatioInfo Clone()
	{
		return new ConfigDataGodDemonLinkSlotRatioInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGodDemonLinkSlotRatioInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGodDemonLinkSlotRatioInfo p1)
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
		if (Star != p1.Star)
		{
			return false;
		}
		if (Ratio != p1.Ratio)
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
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Ratio != 0)
		{
			num ^= Ratio.GetHashCode();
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
		if (Star != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Star);
		}
		if (Ratio != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Ratio);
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
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Ratio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ratio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGodDemonLinkSlotRatioInfo p1)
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
			if (p1.Star != 0)
			{
				Star = p1.Star;
			}
			if (p1.Ratio != 0)
			{
				Ratio = p1.Ratio;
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
				Star = p1.ReadInt32();
				break;
			case 40u:
				Ratio = p1.ReadInt32();
				break;
			}
		}
	}
}
