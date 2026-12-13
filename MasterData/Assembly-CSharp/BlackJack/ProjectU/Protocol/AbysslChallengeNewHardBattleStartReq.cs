using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbysslChallengeNewHardBattleStartReq : IMessage<AbysslChallengeNewHardBattleStartReq>, IMessage, IEquatable<AbysslChallengeNewHardBattleStartReq>, IDeepCloneable<AbysslChallengeNewHardBattleStartReq>
{
	private static readonly MessageParser<AbysslChallengeNewHardBattleStartReq> _parser = new MessageParser<AbysslChallengeNewHardBattleStartReq>(() => new AbysslChallengeNewHardBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int FirstHalfFieldNumber = 2;

	private bool FirstHalf_;

	[DebuggerNonUserCode]
	public static MessageParser<AbysslChallengeNewHardBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbysslChallengeReflection.Descriptor.MessageTypes.get_Item(10);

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
	public bool FirstHalf
	{
		get
		{
			return FirstHalf_;
		}
		set
		{
			FirstHalf_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardBattleStartReq(AbysslChallengeNewHardBattleStartReq _1)
		: this()
	{
		Round_ = _1.Round_;
		FirstHalf_ = _1.FirstHalf_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbysslChallengeNewHardBattleStartReq Clone()
	{
		return new AbysslChallengeNewHardBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbysslChallengeNewHardBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbysslChallengeNewHardBattleStartReq _1)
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
		if (FirstHalf != _1.FirstHalf)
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
		if (FirstHalf)
		{
			num ^= FirstHalf.GetHashCode();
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
		if (FirstHalf)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(FirstHalf);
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
		if (FirstHalf)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbysslChallengeNewHardBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			if (_1.FirstHalf)
			{
				FirstHalf = _1.FirstHalf;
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
				FirstHalf = _1.ReadBool();
				break;
			}
		}
	}
}
