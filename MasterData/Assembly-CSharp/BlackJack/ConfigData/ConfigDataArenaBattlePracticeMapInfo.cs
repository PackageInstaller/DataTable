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

	public string MapName => ConfigDataUtils._0024MGb(MapNameStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaBattlePracticeMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaBattlePracticeMapInfo(ConfigDataArenaBattlePracticeMapInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapImage_ = _1.MapImage_;
		Sort_ = _1.Sort_;
		MapNameStrKey_ = _1.MapNameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaBattlePracticeMapInfo Clone()
	{
		return new ConfigDataArenaBattlePracticeMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataArenaBattlePracticeMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaBattlePracticeMapInfo _1)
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
		if (MapImage != _1.MapImage)
		{
			return false;
		}
		if (Sort != _1.Sort)
		{
			return false;
		}
		if (MapNameStrKey != _1.MapNameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MapImage.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(MapImage);
		}
		if (Sort != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Sort);
		}
		if (MapNameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(MapNameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataArenaBattlePracticeMapInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MapImage.Length != 0)
			{
				MapImage = _1.MapImage;
			}
			if (_1.Sort != 0)
			{
				Sort = _1.Sort;
			}
			if (_1.MapNameStrKey.Length != 0)
			{
				MapNameStrKey = _1.MapNameStrKey;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
				MapImage = string.Intern(_1.ReadString());
				break;
			case 32u:
				Sort = _1.ReadInt32();
				break;
			case 42u:
				MapNameStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
