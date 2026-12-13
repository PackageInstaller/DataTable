using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LearnInnerForceArcaneSkillAck : IMessage<LearnInnerForceArcaneSkillAck>, IMessage, IEquatable<LearnInnerForceArcaneSkillAck>, IDeepCloneable<LearnInnerForceArcaneSkillAck>
{
	private static readonly MessageParser<LearnInnerForceArcaneSkillAck> _parser = new MessageParser<LearnInnerForceArcaneSkillAck>(() => new LearnInnerForceArcaneSkillAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int SkillIdFieldNumber = 3;

	private int SkillId_;

	[DebuggerNonUserCode]
	public static MessageParser<LearnInnerForceArcaneSkillAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(81);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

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
	public LearnInnerForceArcaneSkillAck()
	{
	}

	[DebuggerNonUserCode]
	public LearnInnerForceArcaneSkillAck(LearnInnerForceArcaneSkillAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		SkillId_ = _1.SkillId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LearnInnerForceArcaneSkillAck Clone()
	{
		return new LearnInnerForceArcaneSkillAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LearnInnerForceArcaneSkillAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LearnInnerForceArcaneSkillAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (SkillId != _1.SkillId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharacterId);
		}
		if (SkillId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SkillId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LearnInnerForceArcaneSkillAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.SkillId != 0)
			{
				SkillId = _1.SkillId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				CharacterId = _1.ReadInt32();
				break;
			case 24u:
				SkillId = _1.ReadInt32();
				break;
			}
		}
	}
}
