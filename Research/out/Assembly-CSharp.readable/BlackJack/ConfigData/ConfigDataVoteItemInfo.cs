using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataVoteItemInfo : IMessage<ConfigDataVoteItemInfo>, IMessage, IEquatable<ConfigDataVoteItemInfo>, IDeepCloneable<ConfigDataVoteItemInfo>
{
	private static readonly MessageParser<ConfigDataVoteItemInfo> _parser = new MessageParser<ConfigDataVoteItemInfo>(() => new ConfigDataVoteItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIDFieldNumber = 3;

	private int CharacterID_;

	public const int ColorFieldNumber = 4;

	private string Color_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataVoteItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataVoteItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Color
	{
		get
		{
			return Color_;
		}
		set
		{
			Color_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteItemInfo(ConfigDataVoteItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterID_ = p1.CharacterID_;
		Color_ = p1.Color_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataVoteItemInfo Clone()
	{
		return new ConfigDataVoteItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataVoteItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataVoteItemInfo p1)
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
		if (CharacterID != p1.CharacterID)
		{
			return false;
		}
		if (Color != p1.Color)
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
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		if (Color.Length != 0)
		{
			num ^= Color.GetHashCode();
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
		if (CharacterID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterID);
		}
		if (Color.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Color);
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
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		if (Color.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Color);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataVoteItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharacterID != 0)
			{
				CharacterID = p1.CharacterID;
			}
			if (p1.Color.Length != 0)
			{
				Color = p1.Color;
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
				CharacterID = p1.ReadInt32();
				break;
			case 34u:
				Color = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
