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

	public string WordStr => ConfigDataUtils._0024kGb(WordStrStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCrosswordDictionaryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordDictionaryInfo(ConfigDataCrosswordDictionaryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Sort_ = _1.Sort_;
		WordStrStrKey_ = _1.WordStrStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordDictionaryInfo Clone()
	{
		return new ConfigDataCrosswordDictionaryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCrosswordDictionaryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordDictionaryInfo _1)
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
		if (Sort != _1.Sort)
		{
			return false;
		}
		if (WordStrStrKey != _1.WordStrStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Sort != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Sort);
		}
		if (WordStrStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(WordStrStrKey);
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
	public void MergeFrom(ConfigDataCrosswordDictionaryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Sort != 0)
			{
				Sort = _1.Sort;
			}
			if (_1.WordStrStrKey.Length != 0)
			{
				WordStrStrKey = _1.WordStrStrKey;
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
				Sort = _1.ReadInt32();
				break;
			case 34u:
				WordStrStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
