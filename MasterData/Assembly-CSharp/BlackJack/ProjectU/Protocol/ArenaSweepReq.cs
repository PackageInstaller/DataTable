using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaSweepReq : IMessage<ArenaSweepReq>, IMessage, IEquatable<ArenaSweepReq>, IDeepCloneable<ArenaSweepReq>
{
	private static readonly MessageParser<ArenaSweepReq> _parser = new MessageParser<ArenaSweepReq>(() => new ArenaSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleReportInstanceIdFieldNumber = 1;

	private ulong BattleReportInstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong BattleReportInstanceId
	{
		get
		{
			return BattleReportInstanceId_;
		}
		set
		{
			BattleReportInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaSweepReq(ArenaSweepReq _1)
		: this()
	{
		BattleReportInstanceId_ = _1.BattleReportInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaSweepReq Clone()
	{
		return new ArenaSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaSweepReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleReportInstanceId != _1.BattleReportInstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleReportInstanceId != 0L)
		{
			num ^= BattleReportInstanceId.GetHashCode();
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
		if (BattleReportInstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(BattleReportInstanceId);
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
		if (BattleReportInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleReportInstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.BattleReportInstanceId != 0L)
			{
				BattleReportInstanceId = _1.BattleReportInstanceId;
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
				BattleReportInstanceId = _1.ReadUInt64();
			}
		}
	}
}
