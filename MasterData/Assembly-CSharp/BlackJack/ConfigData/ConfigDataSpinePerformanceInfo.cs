using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpinePerformanceInfo : IMessage<ConfigDataSpinePerformanceInfo>, IMessage, IEquatable<ConfigDataSpinePerformanceInfo>, IDeepCloneable<ConfigDataSpinePerformanceInfo>
{
	private static readonly MessageParser<ConfigDataSpinePerformanceInfo> _parser = new MessageParser<ConfigDataSpinePerformanceInfo>(() => new ConfigDataSpinePerformanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int WordFieldNumber = 4;

	private string Word_ = "";

	public const int AnimationFieldNumber = 5;

	private string Animation_ = "";

	public const int VoiceFieldNumber = 6;

	private string Voice_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpinePerformanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpinePerformanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Word
	{
		get
		{
			return Word_;
		}
		set
		{
			Word_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Animation
	{
		get
		{
			return Animation_;
		}
		set
		{
			Animation_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataSpinePerformanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpinePerformanceInfo(ConfigDataSpinePerformanceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Word_ = _1.Word_;
		Animation_ = _1.Animation_;
		Voice_ = _1.Voice_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpinePerformanceInfo Clone()
	{
		return new ConfigDataSpinePerformanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSpinePerformanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpinePerformanceInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (Word != _1.Word)
		{
			return false;
		}
		if (Animation != _1.Animation)
		{
			return false;
		}
		if (Voice != _1.Voice)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Word.Length != 0)
		{
			num ^= Word.GetHashCode();
		}
		if (Animation.Length != 0)
		{
			num ^= Animation.GetHashCode();
		}
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (Word.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Word);
		}
		if (Animation.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Animation);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Voice);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Word.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Word);
		}
		if (Animation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Animation);
		}
		if (Voice.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Voice);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSpinePerformanceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Word.Length != 0)
			{
				Word = _1.Word;
			}
			if (_1.Animation.Length != 0)
			{
				Animation = _1.Animation;
			}
			if (_1.Voice.Length != 0)
			{
				Voice = _1.Voice;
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
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				Word = string.Intern(_1.ReadString());
				break;
			case 42u:
				Animation = string.Intern(_1.ReadString());
				break;
			case 50u:
				Voice = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
