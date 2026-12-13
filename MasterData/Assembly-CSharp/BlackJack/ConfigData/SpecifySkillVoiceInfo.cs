using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SpecifySkillVoiceInfo : IMessage<SpecifySkillVoiceInfo>, IMessage, IEquatable<SpecifySkillVoiceInfo>, IDeepCloneable<SpecifySkillVoiceInfo>
{
	private static readonly MessageParser<SpecifySkillVoiceInfo> _parser = new MessageParser<SpecifySkillVoiceInfo>(() => new SpecifySkillVoiceInfo());

	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 1;

	private int SkillId_;

	public const int VoiceFieldNumber = 2;

	private string Voice_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SpecifySkillVoiceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(197);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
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
	public SpecifySkillVoiceInfo()
	{
	}

	[DebuggerNonUserCode]
	public SpecifySkillVoiceInfo(SpecifySkillVoiceInfo _1)
		: this()
	{
		SkillId_ = _1.SkillId_;
		Voice_ = _1.Voice_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpecifySkillVoiceInfo Clone()
	{
		return new SpecifySkillVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SpecifySkillVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpecifySkillVoiceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SkillId != _1.SkillId)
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
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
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
		if (SkillId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SkillId);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(18);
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
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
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
	public void MergeFrom(SpecifySkillVoiceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SkillId != 0)
			{
				SkillId = _1.SkillId;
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
			case 8u:
				SkillId = _1.ReadInt32();
				break;
			case 18u:
				Voice = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
