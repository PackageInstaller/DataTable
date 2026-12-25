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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(200);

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
	public SpecifySkillVoiceInfo(SpecifySkillVoiceInfo p1)
		: this()
	{
		SkillId_ = p1.SkillId_;
		Voice_ = p1.Voice_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SpecifySkillVoiceInfo Clone()
	{
		return new SpecifySkillVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SpecifySkillVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SpecifySkillVoiceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SkillId != p1.SkillId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SkillId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SkillId);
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
	public void MergeFrom(SpecifySkillVoiceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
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
				SkillId = p1.ReadInt32();
				break;
			case 18u:
				Voice = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
