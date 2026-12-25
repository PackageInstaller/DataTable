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
	public ArenaBattleInviteAck(ArenaBattleInviteAck p1)
		: this()
	{
		Result_ = p1.Result_;
		OverdueTime_ = p1.OverdueTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleInviteAck Clone()
	{
		return new ArenaBattleInviteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaBattleInviteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleInviteAck p1)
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
		if (OverdueTime != p1.OverdueTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (OverdueTime != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(OverdueTime);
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
	public void MergeFrom(ArenaBattleInviteAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.OverdueTime != 0)
			{
				OverdueTime = p1.OverdueTime;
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
				OverdueTime = p1.ReadInt32();
				break;
			}
		}
	}
}
