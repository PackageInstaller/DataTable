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

	public string CharacterStoryName => ConfigDataUtils._0024kGb(CharacterStoryNameStrKey);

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

	public string CompChapterTitle => ConfigDataUtils._0024kGb(CompChapterTitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataULRCollectUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRCollectUIComplement(ConfigDataULRCollectUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		BookImage_ = _1.BookImage_;
		CharacterStoryNameStrKey_ = _1.CharacterStoryNameStrKey_;
		CompChapterTitleStrKey_ = _1.CompChapterTitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRCollectUIComplement Clone()
	{
		return new ConfigDataULRCollectUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataULRCollectUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRCollectUIComplement _1)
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
		if (BookImage != _1.BookImage)
		{
			return false;
		}
		if (CharacterStoryNameStrKey != _1.CharacterStoryNameStrKey)
		{
			return false;
		}
		if (CompChapterTitleStrKey != _1.CompChapterTitleStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BookImage.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(BookImage);
		}
		if (CharacterStoryNameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(CharacterStoryNameStrKey);
		}
		if (CompChapterTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(CompChapterTitleStrKey);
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
	public void MergeFrom(ConfigDataULRCollectUIComplement _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BookImage.Length != 0)
			{
				BookImage = _1.BookImage;
			}
			if (_1.CharacterStoryNameStrKey.Length != 0)
			{
				CharacterStoryNameStrKey = _1.CharacterStoryNameStrKey;
			}
			if (_1.CompChapterTitleStrKey.Length != 0)
			{
				CompChapterTitleStrKey = _1.CompChapterTitleStrKey;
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
			case 26u:
				BookImage = string.Intern(_1.ReadString());
				break;
			case 34u:
				CharacterStoryNameStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				CompChapterTitleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
