using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDunHuangUIComplement : IMessage<ConfigDataDunHuangUIComplement>, IMessage, IEquatable<ConfigDataDunHuangUIComplement>, IDeepCloneable<ConfigDataDunHuangUIComplement>
{
	private static readonly MessageParser<ConfigDataDunHuangUIComplement> _parser = new MessageParser<ConfigDataDunHuangUIComplement>(() => new ConfigDataDunHuangUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsFullImageFieldNumber = 3;

	private bool IsFullImage_;

	public const int FullImageIDFieldNumber = 4;

	private int FullImageID_;

	public const int ImageIDFieldNumber = 5;

	private int ImageID_;

	public const int ChpaterIndexFieldNumber = 6;

	private int ChpaterIndex_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int ChapterNameStrKeyFieldNumber = 8;

	private string ChapterNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDunHuangUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDunHuangUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsFullImage
	{
		get
		{
			return IsFullImage_;
		}
		set
		{
			IsFullImage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FullImageID
	{
		get
		{
			return FullImageID_;
		}
		set
		{
			FullImageID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ImageID
	{
		get
		{
			return ImageID_;
		}
		set
		{
			ImageID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChpaterIndex
	{
		get
		{
			return ChpaterIndex_;
		}
		set
		{
			ChpaterIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string ChapterNameStrKey
	{
		get
		{
			return ChapterNameStrKey_;
		}
		set
		{
			ChapterNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ChapterName => ConfigDataUtils._0024MGb(ChapterNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDunHuangUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangUIComplement(ConfigDataDunHuangUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		IsFullImage_ = _1.IsFullImage_;
		FullImageID_ = _1.FullImageID_;
		ImageID_ = _1.ImageID_;
		ChpaterIndex_ = _1.ChpaterIndex_;
		NameStrKey_ = _1.NameStrKey_;
		ChapterNameStrKey_ = _1.ChapterNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangUIComplement Clone()
	{
		return new ConfigDataDunHuangUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDunHuangUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangUIComplement _1)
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
		if (IsFullImage != _1.IsFullImage)
		{
			return false;
		}
		if (FullImageID != _1.FullImageID)
		{
			return false;
		}
		if (ImageID != _1.ImageID)
		{
			return false;
		}
		if (ChpaterIndex != _1.ChpaterIndex)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (ChapterNameStrKey != _1.ChapterNameStrKey)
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
		if (IsFullImage)
		{
			num ^= IsFullImage.GetHashCode();
		}
		if (FullImageID != 0)
		{
			num ^= FullImageID.GetHashCode();
		}
		if (ImageID != 0)
		{
			num ^= ImageID.GetHashCode();
		}
		if (ChpaterIndex != 0)
		{
			num ^= ChpaterIndex.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ChapterNameStrKey.Length != 0)
		{
			num ^= ChapterNameStrKey.GetHashCode();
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
		if (IsFullImage)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsFullImage);
		}
		if (FullImageID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FullImageID);
		}
		if (ImageID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ImageID);
		}
		if (ChpaterIndex != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ChpaterIndex);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (ChapterNameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ChapterNameStrKey);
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
		if (IsFullImage)
		{
			num += 2;
		}
		if (FullImageID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FullImageID);
		}
		if (ImageID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ImageID);
		}
		if (ChpaterIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChpaterIndex);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ChapterNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChapterNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDunHuangUIComplement _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.IsFullImage)
			{
				IsFullImage = _1.IsFullImage;
			}
			if (_1.FullImageID != 0)
			{
				FullImageID = _1.FullImageID;
			}
			if (_1.ImageID != 0)
			{
				ImageID = _1.ImageID;
			}
			if (_1.ChpaterIndex != 0)
			{
				ChpaterIndex = _1.ChpaterIndex;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.ChapterNameStrKey.Length != 0)
			{
				ChapterNameStrKey = _1.ChapterNameStrKey;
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
				IsFullImage = _1.ReadBool();
				break;
			case 32u:
				FullImageID = _1.ReadInt32();
				break;
			case 40u:
				ImageID = _1.ReadInt32();
				break;
			case 48u:
				ChpaterIndex = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				ChapterNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
