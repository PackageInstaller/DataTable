using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewHardSetCharOfPosReq : IMessage<AbysslChallengeNewHardSetCharOfPosReq>, IMessage, IEquatable<AbysslChallengeNewHardSetCharOfPosReq>, IDeepCloneable<AbysslChallengeNewHardSetCharOfPosReq>
{
	private static readonly MessageParser<AbysslChallengeNewHardSetCharOfPosReq> _parser = new MessageParser<AbysslChallengeNewHardSetCharOfPosReq>(() => new AbysslChallengeNewHardSetCharOfPosReq());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int PosFieldNumber = 2;

	private int Pos_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewHardSetCharOfPosReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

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
	public AbysslChallengeNewHardSetCharOfPosReq()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSetCharOfPosReq(AbysslChallengeNewHardSetCharOfPosReq _1)
		: this()
	{
		Round_ = _1.Round_;
		Pos_ = _1.Pos_;
		CharId_ = _1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSetCharOfPosReq Clone()
	{
		return new AbysslChallengeNewHardSetCharOfPosReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeNewHardSetCharOfPosReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardSetCharOfPosReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (Pos != _1.Pos)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (Pos != 0)
		{
			num ^= Pos.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		if (Round != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Round);
		}
		if (Pos != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Pos);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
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
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (Pos != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Pos);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeNewHardSetCharOfPosReq _1)
	{
		if (_1 != null)
		{
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			if (_1.Pos != 0)
			{
				Pos = _1.Pos;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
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
				Round = _1.ReadInt32();
				break;
			case 16u:
				Pos = _1.ReadInt32();
				break;
			case 24u:
				CharId = _1.ReadInt32();
				break;
			}
		}
	}
}
