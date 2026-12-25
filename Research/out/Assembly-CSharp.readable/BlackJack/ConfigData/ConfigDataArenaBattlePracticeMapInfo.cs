using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaBattlePracticeMapInfo : IMessage<ConfigDataArenaBattlePracticeMapInfo>, IMessage, IEquatable<ConfigDataArenaBattlePracticeMapInfo>, IDeepCloneable<ConfigDataArenaBattlePracticeMapInfo>
{
	private static readonly MessageParser<ConfigDataArenaBattlePracticeMapInfo> _parser = new MessageParser<ConfigDataArenaBattlePracticeMapInfo>(() => new ConfigDataArenaBattlePracticeMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapImageFieldNumber = 3;

	private string MapImage_ = "";

	public const int SortFieldNumber = 4;

	private int Sort_;

	public const int MapNameStrKeyFieldNumber = 5;

	private string MapNameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaBattlePracticeMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaBattlePracticeMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MapImage
	{
		get
		{
			return MapImage_;
		}
		set
		{
			MapImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Sort
	{
		get
		{
			return Sort_;
		}
		set
		{
			Sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MapNameStrKey
	{
		get
		{
			return MapNameStrKey_;
		}
		set
		{
			MapNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MapName => ConfigDataUtils._0024Shb(MapNameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaBattlePracticeMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaBattlePracticeMapInfo(ConfigDataArenaBattlePracticeMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapImage_ = p1.MapImage_;
		Sort_ = p1.Sort_;
		MapNameStrKey_ = p1.MapNameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaBattlePracticeMapInfo Clone()
	{
		return new ConfigDataArenaBattlePracticeMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArenaBattlePracticeMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaBattlePracticeMapInfo p1)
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
		if (MapImage != p1.MapImage)
		{
			return false;
		}
		if (Sort != p1.Sort)
		{
			return false;
		}
		if (MapNameStrKey != p1.MapNameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (MapImage.Length != 0)
		{
			num ^= MapImage.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (MapNameStrKey.Length != 0)
		{
			num ^= MapNameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (MapImage.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(MapImage);
		}
		if (Sort != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Sort);
		}
		if (MapNameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(MapNameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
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
		if (MapImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapImage);
		}
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (MapNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapNameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaBattlePracticeMapInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MapImage.Length != 0)
			{
				MapImage = p1.MapImage;
			}
			if (p1.Sort != 0)
			{
				Sort = p1.Sort;
			}
			if (p1.MapNameStrKey.Length != 0)
			{
				MapNameStrKey = p1.MapNameStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				MapImage = string.Intern(p1.ReadString());
				break;
			case 32u:
				Sort = p1.ReadInt32();
				break;
			case 42u:
				MapNameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
