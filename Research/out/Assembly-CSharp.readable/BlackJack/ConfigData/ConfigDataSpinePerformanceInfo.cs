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
	public ConfigDataSpinePerformanceInfo(ConfigDataSpinePerformanceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Word_ = p1.Word_;
		Animation_ = p1.Animation_;
		Voice_ = p1.Voice_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpinePerformanceInfo Clone()
	{
		return new ConfigDataSpinePerformanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSpinePerformanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpinePerformanceInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (Word != p1.Word)
		{
			return false;
		}
		if (Animation != p1.Animation)
		{
			return false;
		}
		if (Voice != p1.Voice)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (Word.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Word);
		}
		if (Animation.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Animation);
		}
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Voice);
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
	public void MergeFrom(ConfigDataSpinePerformanceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Word.Length != 0)
			{
				Word = p1.Word;
			}
			if (p1.Animation.Length != 0)
			{
				Animation = p1.Animation;
			}
			if (p1.Voice.Length != 0)
			{
				Voice = p1.Voice;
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
				Name = string.Intern(p1.ReadString());
				break;
			case 34u:
				Word = string.Intern(p1.ReadString());
				break;
			case 42u:
				Animation = string.Intern(p1.ReadString());
				break;
			case 50u:
				Voice = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
