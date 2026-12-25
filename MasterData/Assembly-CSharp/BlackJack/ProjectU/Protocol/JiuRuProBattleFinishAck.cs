using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuRuProBattleFinishAck : IMessage<JiuRuProBattleFinishAck>, IMessage, IEquatable<JiuRuProBattleFinishAck>, IDeepCloneable<JiuRuProBattleFinishAck>
{
	private static readonly MessageParser<JiuRuProBattleFinishAck> _parser = new MessageParser<JiuRuProBattleFinishAck>(() => new JiuRuProBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int TurnRoundFieldNumber = 4;

	private int TurnRound_;

	public const int DiedCharFieldNumber = 5;

	private int DiedChar_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuRuProBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuRuProReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TurnRound
	{
		get
		{
			return TurnRound_;
		}
		set
		{
			TurnRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiedChar
	{
		get
		{
			return DiedChar_;
		}
		set
		{
			DiedChar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleFinishAck(JiuRuProBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ActivityId_ = p1.ActivityId_;
		Level_ = p1.Level_;
		TurnRound_ = p1.TurnRound_;
		DiedChar_ = p1.DiedChar_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleFinishAck Clone()
	{
		return new JiuRuProBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuRuProBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuRuProBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (TurnRound != p1.TurnRound)
		{
			return false;
		}
		if (DiedChar != p1.DiedChar)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (TurnRound != 0)
		{
			num ^= TurnRound.GetHashCode();
		}
		if (DiedChar != 0)
		{
			num ^= DiedChar.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (TurnRound != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TurnRound);
		}
		if (DiedChar != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DiedChar);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (TurnRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TurnRound);
		}
		if (DiedChar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiedChar);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuRuProBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.TurnRound != 0)
			{
				TurnRound = p1.TurnRound;
			}
			if (p1.DiedChar != 0)
			{
				DiedChar = p1.DiedChar;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 32u:
				TurnRound = p1.ReadInt32();
				break;
			case 40u:
				DiedChar = p1.ReadInt32();
				break;
			}
		}
	}
}
