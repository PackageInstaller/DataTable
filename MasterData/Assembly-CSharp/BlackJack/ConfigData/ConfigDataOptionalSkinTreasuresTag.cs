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

	public string TagName => ConfigDataUtils._0024MGb(TagNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataOptionalSkinTreasuresTag()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOptionalSkinTreasuresTag(ConfigDataOptionalSkinTreasuresTag _1)
		: this()
	{
		ID_ = _1.ID_;
		TreasureBoxItemId_ = _1.TreasureBoxItemId_;
		CharacterSkinId_ = _1.CharacterSkinId_;
		SortId_ = _1.SortId_;
		TagNameStrKey_ = _1.TagNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOptionalSkinTreasuresTag Clone()
	{
		return new ConfigDataOptionalSkinTreasuresTag(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataOptionalSkinTreasuresTag);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOptionalSkinTreasuresTag _1)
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
		if (TreasureBoxItemId != _1.TreasureBoxItemId)
		{
			return false;
		}
		if (CharacterSkinId != _1.CharacterSkinId)
		{
			return false;
		}
		if (SortId != _1.SortId)
		{
			return false;
		}
		if (TagNameStrKey != _1.TagNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (TreasureBoxItemId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TreasureBoxItemId);
		}
		if (CharacterSkinId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharacterSkinId);
		}
		if (SortId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SortId);
		}
		if (TagNameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(TagNameStrKey);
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
	public void MergeFrom(ConfigDataOptionalSkinTreasuresTag _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.TreasureBoxItemId != 0)
			{
				TreasureBoxItemId = _1.TreasureBoxItemId;
			}
			if (_1.CharacterSkinId != 0)
			{
				CharacterSkinId = _1.CharacterSkinId;
			}
			if (_1.SortId != 0)
			{
				SortId = _1.SortId;
			}
			if (_1.TagNameStrKey.Length != 0)
			{
				TagNameStrKey = _1.TagNameStrKey;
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
				TreasureBoxItemId = _1.ReadInt32();
				break;
			case 32u:
				CharacterSkinId = _1.ReadInt32();
				break;
			case 40u:
				SortId = _1.ReadInt32();
				break;
			case 50u:
				TagNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
