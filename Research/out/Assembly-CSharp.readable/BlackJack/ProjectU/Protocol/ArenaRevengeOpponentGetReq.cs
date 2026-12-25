using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaRevengeOpponentGetReq : IMessage<ArenaRevengeOpponentGetReq>, IMessage, IEquatable<ArenaRevengeOpponentGetReq>, IDeepCloneable<ArenaRevengeOpponentGetReq>
{
	private static readonly MessageParser<ArenaRevengeOpponentGetReq> _parser = new MessageParser<ArenaRevengeOpponentGetReq>(() => new ArenaRevengeOpponentGetReq());

	private UnknownFieldSet _unknownFields;

	public const int ArenaBattleReportInstanceIdFieldNumber = 1;

	private ulong ArenaBattleReportInstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaRevengeOpponentGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong ArenaBattleReportInstanceId
	{
		get
		{
			return ArenaBattleReportInstanceId_;
		}
		set
		{
			ArenaBattleReportInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaRevengeOpponentGetReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaRevengeOpponentGetReq(ArenaRevengeOpponentGetReq p1)
		: this()
	{
		ArenaBattleReportInstanceId_ = p1.ArenaBattleReportInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaRevengeOpponentGetReq Clone()
	{
		return new ArenaRevengeOpponentGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaRevengeOpponentGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaRevengeOpponentGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ArenaBattleReportInstanceId != p1.ArenaBattleReportInstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ArenaBattleReportInstanceId != 0L)
		{
			num ^= ArenaBattleReportInstanceId.GetHashCode();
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
		if (ArenaBattleReportInstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(ArenaBattleReportInstanceId);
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
		if (ArenaBattleReportInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ArenaBattleReportInstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaRevengeOpponentGetReq p1)
	{
		if (p1 != null)
		{
			if (p1.ArenaBattleReportInstanceId != 0L)
			{
				ArenaBattleReportInstanceId = p1.ArenaBattleReportInstanceId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ArenaBattleReportInstanceId = p1.ReadUInt64();
			}
		}
	}
}
