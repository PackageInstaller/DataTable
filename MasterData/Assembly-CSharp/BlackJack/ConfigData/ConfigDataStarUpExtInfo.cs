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
	public ConfigDataStarUpExtInfo(ConfigDataStarUpExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		Star_ = _1.Star_;
		Rarity_ = _1.Rarity_;
		CharacterShowId_ = _1.CharacterShowId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStarUpExtInfo Clone()
	{
		return new ConfigDataStarUpExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStarUpExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStarUpExtInfo _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (CharacterShowId != _1.CharacterShowId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Star);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Rarity);
		}
		if (CharacterShowId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharacterShowId);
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
	public void MergeFrom(ConfigDataStarUpExtInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.Star != 0)
			{
				Star = _1.Star;
			}
			if (_1.Rarity != Rarity.Rarity_None)
			{
				Rarity = _1.Rarity;
			}
			if (_1.CharacterShowId != 0)
			{
				CharacterShowId = _1.CharacterShowId;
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
				CharId = _1.ReadInt32();
				break;
			case 32u:
				Star = _1.ReadInt32();
				break;
			case 40u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 48u:
				CharacterShowId = _1.ReadInt32();
				break;
			}
		}
	}
}
