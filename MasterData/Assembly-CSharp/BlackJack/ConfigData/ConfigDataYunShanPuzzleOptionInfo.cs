using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanPuzzleOptionInfo : IMessage<ConfigDataYunShanPuzzleOptionInfo>, IMessage, IEquatable<ConfigDataYunShanPuzzleOptionInfo>, IDeepCloneable<ConfigDataYunShanPuzzleOptionInfo>
{
	private static readonly MessageParser<ConfigDataYunShanPuzzleOptionInfo> _parser = new MessageParser<ConfigDataYunShanPuzzleOptionInfo>(() => new ConfigDataYunShanPuzzleOptionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WordsStrKeyFieldNumber = 3;

	private string WordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanPuzzleOptionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanPuzzleOptionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string WordsStrKey
	{
		get
		{
			return WordsStrKey_;
		}
		set
		{
			WordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Words => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataYunShanPuzzleOptionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanPuzzleOptionInfo(ConfigDataYunShanPuzzleOptionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		WordsStrKey_ = p1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanPuzzleOptionInfo Clone()
	{
		return new ConfigDataYunShanPuzzleOptionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataYunShanPuzzleOptionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanPuzzleOptionInfo p1)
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
		if (WordsStrKey != p1.WordsStrKey)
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
		if (WordsStrKey.Length != 0)
		{
			num ^= WordsStrKey.GetHashCode();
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
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(WordsStrKey);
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
		if (WordsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataYunShanPuzzleOptionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.WordsStrKey.Length != 0)
			{
				WordsStrKey = p1.WordsStrKey;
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
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
