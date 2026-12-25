using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOptionalSkinTreasuresTag : IMessage<ConfigDataOptionalSkinTreasuresTag>, IMessage, IEquatable<ConfigDataOptionalSkinTreasuresTag>, IDeepCloneable<ConfigDataOptionalSkinTreasuresTag>
{
	private static readonly MessageParser<ConfigDataOptionalSkinTreasuresTag> _parser = new MessageParser<ConfigDataOptionalSkinTreasuresTag>(() => new ConfigDataOptionalSkinTreasuresTag());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TreasureBoxItemIdFieldNumber = 3;

	private int TreasureBoxItemId_;

	public const int CharacterSkinIdFieldNumber = 4;

	private int CharacterSkinId_;

	public const int SortIdFieldNumber = 5;

	private int SortId_;

	public const int TagNameStrKeyFieldNumber = 6;

	private string TagNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOptionalSkinTreasuresTag> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOptionalSkinTreasuresTagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TreasureBoxItemId
	{
		get
		{
			return TreasureBoxItemId_;
		}
		set
		{
			TreasureBoxItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterSkinId
	{
		get
		{
			return CharacterSkinId_;
		}
		set
		{
			CharacterSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TagNameStrKey
	{
		get
		{
			return TagNameStrKey_;
		}
		set
		{
			TagNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TagName => ConfigDataUtils._0024Shb(TagNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataOptionalSkinTreasuresTag()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOptionalSkinTreasuresTag(ConfigDataOptionalSkinTreasuresTag p1)
		: this()
	{
		ID_ = p1.ID_;
		TreasureBoxItemId_ = p1.TreasureBoxItemId_;
		CharacterSkinId_ = p1.CharacterSkinId_;
		SortId_ = p1.SortId_;
		TagNameStrKey_ = p1.TagNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOptionalSkinTreasuresTag Clone()
	{
		return new ConfigDataOptionalSkinTreasuresTag(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOptionalSkinTreasuresTag);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOptionalSkinTreasuresTag p1)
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
		if (TreasureBoxItemId != p1.TreasureBoxItemId)
		{
			return false;
		}
		if (CharacterSkinId != p1.CharacterSkinId)
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (TagNameStrKey != p1.TagNameStrKey)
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
		if (TreasureBoxItemId != 0)
		{
			num ^= TreasureBoxItemId.GetHashCode();
		}
		if (CharacterSkinId != 0)
		{
			num ^= CharacterSkinId.GetHashCode();
		}
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (TagNameStrKey.Length != 0)
		{
			num ^= TagNameStrKey.GetHashCode();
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
		if (TreasureBoxItemId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TreasureBoxItemId);
		}
		if (CharacterSkinId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharacterSkinId);
		}
		if (SortId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SortId);
		}
		if (TagNameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(TagNameStrKey);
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
		if (TreasureBoxItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureBoxItemId);
		}
		if (CharacterSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterSkinId);
		}
		if (SortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (TagNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TagNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOptionalSkinTreasuresTag p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TreasureBoxItemId != 0)
			{
				TreasureBoxItemId = p1.TreasureBoxItemId;
			}
			if (p1.CharacterSkinId != 0)
			{
				CharacterSkinId = p1.CharacterSkinId;
			}
			if (p1.SortId != 0)
			{
				SortId = p1.SortId;
			}
			if (p1.TagNameStrKey.Length != 0)
			{
				TagNameStrKey = p1.TagNameStrKey;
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
				TreasureBoxItemId = p1.ReadInt32();
				break;
			case 32u:
				CharacterSkinId = p1.ReadInt32();
				break;
			case 40u:
				SortId = p1.ReadInt32();
				break;
			case 50u:
				TagNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
