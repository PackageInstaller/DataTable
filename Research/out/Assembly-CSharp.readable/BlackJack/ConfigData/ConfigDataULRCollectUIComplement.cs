using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataULRCollectUIComplement : IMessage<ConfigDataULRCollectUIComplement>, IMessage, IEquatable<ConfigDataULRCollectUIComplement>, IDeepCloneable<ConfigDataULRCollectUIComplement>
{
	private static readonly MessageParser<ConfigDataULRCollectUIComplement> _parser = new MessageParser<ConfigDataULRCollectUIComplement>(() => new ConfigDataULRCollectUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BookImageFieldNumber = 3;

	private string BookImage_ = "";

	public const int CharacterStoryNameStrKeyFieldNumber = 4;

	private string CharacterStoryNameStrKey_ = "";

	public const int CompChapterTitleStrKeyFieldNumber = 5;

	private string CompChapterTitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataULRCollectUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataULRCollectUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BookImage
	{
		get
		{
			return BookImage_;
		}
		set
		{
			BookImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CharacterStoryNameStrKey
	{
		get
		{
			return CharacterStoryNameStrKey_;
		}
		set
		{
			CharacterStoryNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CharacterStoryName => ConfigDataUtils._0024Shb(CharacterStoryNameStrKey);

	[DebuggerNonUserCode]
	public string CompChapterTitleStrKey
	{
		get
		{
			return CompChapterTitleStrKey_;
		}
		set
		{
			CompChapterTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CompChapterTitle => ConfigDataUtils._0024Shb(CompChapterTitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataULRCollectUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRCollectUIComplement(ConfigDataULRCollectUIComplement p1)
		: this()
	{
		ID_ = p1.ID_;
		BookImage_ = p1.BookImage_;
		CharacterStoryNameStrKey_ = p1.CharacterStoryNameStrKey_;
		CompChapterTitleStrKey_ = p1.CompChapterTitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRCollectUIComplement Clone()
	{
		return new ConfigDataULRCollectUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataULRCollectUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRCollectUIComplement p1)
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
		if (BookImage != p1.BookImage)
		{
			return false;
		}
		if (CharacterStoryNameStrKey != p1.CharacterStoryNameStrKey)
		{
			return false;
		}
		if (CompChapterTitleStrKey != p1.CompChapterTitleStrKey)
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
		if (BookImage.Length != 0)
		{
			num ^= BookImage.GetHashCode();
		}
		if (CharacterStoryNameStrKey.Length != 0)
		{
			num ^= CharacterStoryNameStrKey.GetHashCode();
		}
		if (CompChapterTitleStrKey.Length != 0)
		{
			num ^= CompChapterTitleStrKey.GetHashCode();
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
		if (BookImage.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(BookImage);
		}
		if (CharacterStoryNameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(CharacterStoryNameStrKey);
		}
		if (CompChapterTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(CompChapterTitleStrKey);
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
		if (BookImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BookImage);
		}
		if (CharacterStoryNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CharacterStoryNameStrKey);
		}
		if (CompChapterTitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CompChapterTitleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataULRCollectUIComplement p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BookImage.Length != 0)
			{
				BookImage = p1.BookImage;
			}
			if (p1.CharacterStoryNameStrKey.Length != 0)
			{
				CharacterStoryNameStrKey = p1.CharacterStoryNameStrKey;
			}
			if (p1.CompChapterTitleStrKey.Length != 0)
			{
				CompChapterTitleStrKey = p1.CompChapterTitleStrKey;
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
			case 26u:
				BookImage = string.Intern(p1.ReadString());
				break;
			case 34u:
				CharacterStoryNameStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				CompChapterTitleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
