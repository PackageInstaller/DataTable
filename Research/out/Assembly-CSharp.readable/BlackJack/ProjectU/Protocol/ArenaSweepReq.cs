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
	public ArenaSweepReq(ArenaSweepReq p1)
		: this()
	{
		BattleReportInstanceId_ = p1.BattleReportInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaSweepReq Clone()
	{
		return new ArenaSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaSweepReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleReportInstanceId != p1.BattleReportInstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BattleReportInstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(BattleReportInstanceId);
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
	public void MergeFrom(ArenaSweepReq p1)
	{
		if (p1 != null)
		{
			if (p1.BattleReportInstanceId != 0L)
			{
				BattleReportInstanceId = p1.BattleReportInstanceId;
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
				BattleReportInstanceId = p1.ReadUInt64();
			}
		}
	}
}
