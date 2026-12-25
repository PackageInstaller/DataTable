using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCrosswordDictionaryInfo : IMessage<ConfigDataCrosswordDictionaryInfo>, IMessage, IEquatable<ConfigDataCrosswordDictionaryInfo>, IDeepCloneable<ConfigDataCrosswordDictionaryInfo>
{
	private static readonly MessageParser<ConfigDataCrosswordDictionaryInfo> _parser = new MessageParser<ConfigDataCrosswordDictionaryInfo>(() => new ConfigDataCrosswordDictionaryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SortFieldNumber = 3;

	private int Sort_;

	public const int WordStrStrKeyFieldNumber = 4;

	private string WordStrStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCrosswordDictionaryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCrosswordDictionaryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string WordStrStrKey
	{
		get
		{
			return WordStrStrKey_;
		}
		set
		{
			WordStrStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string WordStr => ConfigDataUtils._0024Shb(WordStrStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCrosswordDictionaryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordDictionaryInfo(ConfigDataCrosswordDictionaryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Sort_ = p1.Sort_;
		WordStrStrKey_ = p1.WordStrStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordDictionaryInfo Clone()
	{
		return new ConfigDataCrosswordDictionaryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCrosswordDictionaryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordDictionaryInfo p1)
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
		if (Sort != p1.Sort)
		{
			return false;
		}
		if (WordStrStrKey != p1.WordStrStrKey)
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
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (WordStrStrKey.Length != 0)
		{
			num ^= WordStrStrKey.GetHashCode();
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
		if (Sort != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Sort);
		}
		if (WordStrStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(WordStrStrKey);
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
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (WordStrStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordStrStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCrosswordDictionaryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Sort != 0)
			{
				Sort = p1.Sort;
			}
			if (p1.WordStrStrKey.Length != 0)
			{
				WordStrStrKey = p1.WordStrStrKey;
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
				Sort = p1.ReadInt32();
				break;
			case 34u:
				WordStrStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
