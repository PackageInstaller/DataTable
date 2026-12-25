using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenActorInfo : IMessage<ProFengShenActorInfo>, IMessage, IEquatable<ProFengShenActorInfo>, IDeepCloneable<ProFengShenActorInfo>
{
	private static readonly MessageParser<ProFengShenActorInfo> _parser = new MessageParser<ProFengShenActorInfo>(() => new ProFengShenActorInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkillsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Skills_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Skills_ = new RepeatedField<int>();

	public const int PassiveSkillsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PassiveSkills_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PassiveSkills_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenActorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(6);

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
	public RepeatedField<int> Skills => Skills_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkills => PassiveSkills_;

	[DebuggerNonUserCode]
	public ProFengShenActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenActorInfo(ProFengShenActorInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Skills_ = p1.Skills_.Clone();
		PassiveSkills_ = p1.PassiveSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenActorInfo Clone()
	{
		return new ProFengShenActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFengShenActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenActorInfo p1)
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
		if (!Skills_.Equals(p1.Skills_))
		{
			return false;
		}
		if (!PassiveSkills_.Equals(p1.PassiveSkills_))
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
		num ^= Skills_.GetHashCode();
		num ^= PassiveSkills_.GetHashCode();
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
		Skills_.WriteTo(p1, _repeated_Skills_codec);
		PassiveSkills_.WriteTo(p1, _repeated_PassiveSkills_codec);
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
		num += Skills_.CalculateSize(_repeated_Skills_codec);
		num += PassiveSkills_.CalculateSize(_repeated_PassiveSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenActorInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			Skills_.Add(p1.Skills_);
			PassiveSkills_.Add(p1.PassiveSkills_);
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
			case 16u:
			case 18u:
				Skills_.AddEntriesFrom(p1, _repeated_Skills_codec);
				break;
			case 24u:
			case 26u:
				PassiveSkills_.AddEntriesFrom(p1, _repeated_PassiveSkills_codec);
				break;
			}
		}
	}
}
