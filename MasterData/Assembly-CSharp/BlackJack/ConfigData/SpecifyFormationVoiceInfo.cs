using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SpecifyFormationVoiceInfo : IMessage<SpecifyFormationVoiceInfo>, IMessage, IEquatable<SpecifyFormationVoiceInfo>, IDeepCloneable<SpecifyFormationVoiceInfo>
{
	private static readonly MessageParser<SpecifyFormationVoiceInfo> _parser = new MessageParser<SpecifyFormationVoiceInfo>(() => new SpecifyFormationVoiceInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int VoiceFieldNumber = 2;

	private string Voice_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SpecifyFormationVoiceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(199);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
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
	public SpecifyFormationVoiceInfo()
	{
	}

	[DebuggerNonUserCode]
	public SpecifyFormationVoiceInfo(SpecifyFormationVoiceInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Voice_ = p1.Voice_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpecifyFormationVoiceInfo Clone()
	{
		return new SpecifyFormationVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SpecifyFormationVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpecifyFormationVoiceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(18);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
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
	public void MergeFrom(SpecifyFormationVoiceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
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
			case 8u:
				CharId = p1.ReadInt32();
				break;
			case 18u:
				Voice = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
