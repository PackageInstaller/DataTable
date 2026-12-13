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
	public ConfigDataGodDemonLinkSlotRatioInfo(ConfigDataGodDemonLinkSlotRatioInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Rarity_ = _1.Rarity_;
		Star_ = _1.Star_;
		Ratio_ = _1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGodDemonLinkSlotRatioInfo Clone()
	{
		return new ConfigDataGodDemonLinkSlotRatioInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGodDemonLinkSlotRatioInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGodDemonLinkSlotRatioInfo _1)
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
		if (Star != _1.Star)
		{
			return false;
		}
		if (Ratio != _1.Ratio)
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
		if (Star != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Star);
		}
		if (Ratio != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Ratio);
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
	public void MergeFrom(ConfigDataGodDemonLinkSlotRatioInfo _1)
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
			if (_1.Star != 0)
			{
				Star = _1.Star;
			}
			if (_1.Ratio != 0)
			{
				Ratio = _1.Ratio;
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
				Star = _1.ReadInt32();
				break;
			case 40u:
				Ratio = _1.ReadInt32();
				break;
			}
		}
	}
}
