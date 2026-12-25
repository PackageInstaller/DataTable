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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string ChapterName => ConfigDataUtils._0024Shb(ChapterNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDunHuangUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangUIComplement(ConfigDataDunHuangUIComplement p1)
		: this()
	{
		ID_ = p1.ID_;
		IsFullImage_ = p1.IsFullImage_;
		FullImageID_ = p1.FullImageID_;
		ImageID_ = p1.ImageID_;
		ChpaterIndex_ = p1.ChpaterIndex_;
		NameStrKey_ = p1.NameStrKey_;
		ChapterNameStrKey_ = p1.ChapterNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangUIComplement Clone()
	{
		return new ConfigDataDunHuangUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDunHuangUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangUIComplement p1)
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
		if (IsFullImage != p1.IsFullImage)
		{
			return false;
		}
		if (FullImageID != p1.FullImageID)
		{
			return false;
		}
		if (ImageID != p1.ImageID)
		{
			return false;
		}
		if (ChpaterIndex != p1.ChpaterIndex)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ChapterNameStrKey != p1.ChapterNameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (IsFullImage)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsFullImage);
		}
		if (FullImageID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FullImageID);
		}
		if (ImageID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ImageID);
		}
		if (ChpaterIndex != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ChpaterIndex);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (ChapterNameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ChapterNameStrKey);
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
	public void MergeFrom(ConfigDataDunHuangUIComplement p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.IsFullImage)
			{
				IsFullImage = p1.IsFullImage;
			}
			if (p1.FullImageID != 0)
			{
				FullImageID = p1.FullImageID;
			}
			if (p1.ImageID != 0)
			{
				ImageID = p1.ImageID;
			}
			if (p1.ChpaterIndex != 0)
			{
				ChpaterIndex = p1.ChpaterIndex;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.ChapterNameStrKey.Length != 0)
			{
				ChapterNameStrKey = p1.ChapterNameStrKey;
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
				IsFullImage = p1.ReadBool();
				break;
			case 32u:
				FullImageID = p1.ReadInt32();
				break;
			case 40u:
				ImageID = p1.ReadInt32();
				break;
			case 48u:
				ChpaterIndex = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				ChapterNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
