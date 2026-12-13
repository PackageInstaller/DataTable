using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWordsAuspiciousInfo : IMessage<ConfigDataWordsAuspiciousInfo>, IMessage, IEquatable<ConfigDataWordsAuspiciousInfo>, IDeepCloneable<ConfigDataWordsAuspiciousInfo>
{
	public static List<int> FillableWordIdList = new List<int>();

	private static readonly MessageParser<ConfigDataWordsAuspiciousInfo> _parser = new MessageParser<ConfigDataWordsAuspiciousInfo>(() => new ConfigDataWordsAuspiciousInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsFillableFieldNumber = 3;

	private bool IsFillable_;

	public const int WordItemFieldNumber = 4;

	private int WordItem_;

	public const int WordStrKeyFieldNumber = 5;

	private string WordStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWordsAuspiciousInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWordsAuspiciousInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsFillable
	{
		get
		{
			return IsFillable_;
		}
		set
		{
			IsFillable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordItem
	{
		get
		{
			return WordItem_;
		}
		set
		{
			WordItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WordStrKey
	{
		get
		{
			return WordStrKey_;
		}
		set
		{
			WordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Word => ConfigDataUtils._0024kGb(WordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataWordsAuspiciousInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWordsAuspiciousInfo(ConfigDataWordsAuspiciousInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IsFillable_ = _1.IsFillable_;
		WordItem_ = _1.WordItem_;
		WordStrKey_ = _1.WordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWordsAuspiciousInfo Clone()
	{
		return new ConfigDataWordsAuspiciousInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWordsAuspiciousInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWordsAuspiciousInfo _1)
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
		if (IsFillable != _1.IsFillable)
		{
			return false;
		}
		if (WordItem != _1.WordItem)
		{
			return false;
		}
		if (WordStrKey != _1.WordStrKey)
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
		if (IsFillable)
		{
			num ^= IsFillable.GetHashCode();
		}
		if (WordItem != 0)
		{
			num ^= WordItem.GetHashCode();
		}
		if (WordStrKey.Length != 0)
		{
			num ^= WordStrKey.GetHashCode();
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
		if (IsFillable)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsFillable);
		}
		if (WordItem != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(WordItem);
		}
		if (WordStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(WordStrKey);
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
		if (IsFillable)
		{
			num += 2;
		}
		if (WordItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordItem);
		}
		if (WordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWordsAuspiciousInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.IsFillable)
			{
				IsFillable = _1.IsFillable;
			}
			if (_1.WordItem != 0)
			{
				WordItem = _1.WordItem;
			}
			if (_1.WordStrKey.Length != 0)
			{
				WordStrKey = _1.WordStrKey;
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
				IsFillable = _1.ReadBool();
				break;
			case 32u:
				WordItem = _1.ReadInt32();
				break;
			case 42u:
				WordStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
