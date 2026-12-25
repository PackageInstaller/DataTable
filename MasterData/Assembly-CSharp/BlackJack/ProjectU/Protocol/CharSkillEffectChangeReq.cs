using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharSkillEffectChangeReq : IMessage<CharSkillEffectChangeReq>, IMessage, IEquatable<CharSkillEffectChangeReq>, IDeepCloneable<CharSkillEffectChangeReq>
{
	private static readonly MessageParser<CharSkillEffectChangeReq> _parser = new MessageParser<CharSkillEffectChangeReq>(() => new CharSkillEffectChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkillEffectIdFieldNumber = 2;

	private int SkillEffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<CharSkillEffectChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(38);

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
	public int SkillEffectId
	{
		get
		{
			return SkillEffectId_;
		}
		set
		{
			SkillEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharSkillEffectChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public CharSkillEffectChangeReq(CharSkillEffectChangeReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SkillEffectId_ = p1.SkillEffectId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharSkillEffectChangeReq Clone()
	{
		return new CharSkillEffectChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharSkillEffectChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharSkillEffectChangeReq p1)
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
		if (SkillEffectId != p1.SkillEffectId)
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
		if (SkillEffectId != 0)
		{
			num ^= SkillEffectId.GetHashCode();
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
		if (SkillEffectId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SkillEffectId);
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
		if (SkillEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillEffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharSkillEffectChangeReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SkillEffectId != 0)
			{
				SkillEffectId = p1.SkillEffectId;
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
			case 16u:
				SkillEffectId = p1.ReadInt32();
				break;
			}
		}
	}
}
