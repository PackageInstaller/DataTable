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
	public CharSkillEffectChangeReq(CharSkillEffectChangeReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		SkillEffectId_ = _1.SkillEffectId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharSkillEffectChangeReq Clone()
	{
		return new CharSkillEffectChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharSkillEffectChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharSkillEffectChangeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SkillEffectId != _1.SkillEffectId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (SkillEffectId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SkillEffectId);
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
	public void MergeFrom(CharSkillEffectChangeReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.SkillEffectId != 0)
			{
				SkillEffectId = _1.SkillEffectId;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				SkillEffectId = _1.ReadInt32();
				break;
			}
		}
	}
}
