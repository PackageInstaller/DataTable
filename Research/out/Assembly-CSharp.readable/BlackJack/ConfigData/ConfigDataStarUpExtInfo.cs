using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStarUpExtInfo : IMessage<ConfigDataStarUpExtInfo>, IMessage, IEquatable<ConfigDataStarUpExtInfo>, IDeepCloneable<ConfigDataStarUpExtInfo>
{
	private static readonly MessageParser<ConfigDataStarUpExtInfo> _parser = new MessageParser<ConfigDataStarUpExtInfo>(() => new ConfigDataStarUpExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int StarFieldNumber = 4;

	private int Star_;

	public const int RarityFieldNumber = 5;

	private Rarity Rarity_;

	public const int CharacterShowIdFieldNumber = 6;

	private int CharacterShowId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStarUpExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStarUpExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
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
	public int CharacterShowId
	{
		get
		{
			return CharacterShowId_;
		}
		set
		{
			CharacterShowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataStarUpExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStarUpExtInfo(ConfigDataStarUpExtInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		Star_ = p1.Star_;
		Rarity_ = p1.Rarity_;
		CharacterShowId_ = p1.CharacterShowId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarUpExtInfo Clone()
	{
		return new ConfigDataStarUpExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStarUpExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarUpExtInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (CharacterShowId != p1.CharacterShowId)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (CharacterShowId != 0)
		{
			num ^= CharacterShowId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Star);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Rarity);
		}
		if (CharacterShowId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CharacterShowId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (CharacterShowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterShowId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStarUpExtInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
			}
			if (p1.Rarity != Rarity.Rarity_None)
			{
				Rarity = p1.Rarity;
			}
			if (p1.CharacterShowId != 0)
			{
				CharacterShowId = p1.CharacterShowId;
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				Star = p1.ReadInt32();
				break;
			case 40u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 48u:
				CharacterShowId = p1.ReadInt32();
				break;
			}
		}
	}
}
