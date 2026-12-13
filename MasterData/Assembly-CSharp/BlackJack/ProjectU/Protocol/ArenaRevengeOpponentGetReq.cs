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
	public ArenaRevengeOpponentGetReq(ArenaRevengeOpponentGetReq _1)
		: this()
	{
		ArenaBattleReportInstanceId_ = _1.ArenaBattleReportInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaRevengeOpponentGetReq Clone()
	{
		return new ArenaRevengeOpponentGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaRevengeOpponentGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaRevengeOpponentGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ArenaBattleReportInstanceId != _1.ArenaBattleReportInstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ArenaBattleReportInstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(ArenaBattleReportInstanceId);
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
	public void MergeFrom(ArenaRevengeOpponentGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.ArenaBattleReportInstanceId != 0L)
			{
				ArenaBattleReportInstanceId = _1.ArenaBattleReportInstanceId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ArenaBattleReportInstanceId = _1.ReadUInt64();
			}
		}
	}
}
