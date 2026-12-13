using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaBattleInviteAck : IMessage<ArenaBattleInviteAck>, IMessage, IEquatable<ArenaBattleInviteAck>, IDeepCloneable<ArenaBattleInviteAck>
{
	private static readonly MessageParser<ArenaBattleInviteAck> _parser = new MessageParser<ArenaBattleInviteAck>(() => new ArenaBattleInviteAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int OverdueTimeFieldNumber = 2;

	private int OverdueTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaBattleInviteAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(47);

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
	public int OverdueTime
	{
		get
		{
			return OverdueTime_;
		}
		set
		{
			OverdueTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaBattleInviteAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaBattleInviteAck(ArenaBattleInviteAck _1)
		: this()
	{
		Result_ = _1.Result_;
		OverdueTime_ = _1.OverdueTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleInviteAck Clone()
	{
		return new ArenaBattleInviteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaBattleInviteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleInviteAck _1)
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
		if (OverdueTime != _1.OverdueTime)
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
		if (OverdueTime != 0)
		{
			num ^= OverdueTime.GetHashCode();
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
		if (OverdueTime != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(OverdueTime);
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
		if (OverdueTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OverdueTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaBattleInviteAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.OverdueTime != 0)
			{
				OverdueTime = _1.OverdueTime;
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
				OverdueTime = _1.ReadInt32();
				break;
			}
		}
	}
}
