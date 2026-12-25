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
	public AbysslChallengeNewHardSetCharOfPosReq(AbysslChallengeNewHardSetCharOfPosReq p1)
		: this()
	{
		Round_ = p1.Round_;
		Pos_ = p1.Pos_;
		CharId_ = p1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardSetCharOfPosReq Clone()
	{
		return new AbysslChallengeNewHardSetCharOfPosReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbysslChallengeNewHardSetCharOfPosReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardSetCharOfPosReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (Pos != p1.Pos)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Round != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Round);
		}
		if (Pos != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Pos);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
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
	public void MergeFrom(AbysslChallengeNewHardSetCharOfPosReq p1)
	{
		if (p1 != null)
		{
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			if (p1.Pos != 0)
			{
				Pos = p1.Pos;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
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
				Round = p1.ReadInt32();
				break;
			case 16u:
				Pos = p1.ReadInt32();
				break;
			case 24u:
				CharId = p1.ReadInt32();
				break;
			}
		}
	}
}
