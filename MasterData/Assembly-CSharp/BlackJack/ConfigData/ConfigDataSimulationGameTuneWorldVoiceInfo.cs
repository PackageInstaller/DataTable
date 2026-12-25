using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSimulationGameTuneWorldVoiceInfo : IMessage<ConfigDataSimulationGameTuneWorldVoiceInfo>, IMessage, IEquatable<ConfigDataSimulationGameTuneWorldVoiceInfo>, IDeepCloneable<ConfigDataSimulationGameTuneWorldVoiceInfo>
{
	private static readonly MessageParser<ConfigDataSimulationGameTuneWorldVoiceInfo> _parser = new MessageParser<ConfigDataSimulationGameTuneWorldVoiceInfo>(() => new ConfigDataSimulationGameTuneWorldVoiceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VoiceFieldNumber = 3;

	private string Voice_ = "";

	public const int WordStrKeyFieldNumber = 4;

	private string WordStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSimulationGameTuneWorldVoiceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSimulationGameTuneWorldVoiceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Voice
	{
		get
		{
			return Voice_;
		}
		set
		{
			Voice_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Word => ConfigDataUtils._0024Shb(WordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameTuneWorldVoiceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameTuneWorldVoiceInfo(ConfigDataSimulationGameTuneWorldVoiceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Voice_ = p1.Voice_;
		WordStrKey_ = p1.WordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameTuneWorldVoiceInfo Clone()
	{
		return new ConfigDataSimulationGameTuneWorldVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSimulationGameTuneWorldVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameTuneWorldVoiceInfo p1)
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
		if (Voice != p1.Voice)
		{
			return false;
		}
		if (WordStrKey != p1.WordStrKey)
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
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Voice);
		}
		if (WordStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(WordStrKey);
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
		if (Voice.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Voice);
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
	public void MergeFrom(ConfigDataSimulationGameTuneWorldVoiceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Voice.Length != 0)
			{
				Voice = p1.Voice;
			}
			if (p1.WordStrKey.Length != 0)
			{
				WordStrKey = p1.WordStrKey;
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
				Voice = string.Intern(p1.ReadString());
				break;
			case 34u:
				WordStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
