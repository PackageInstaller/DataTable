using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleReportNtf : IMessage<PeakArenaBattleReportNtf>, IMessage, IEquatable<PeakArenaBattleReportNtf>, IDeepCloneable<PeakArenaBattleReportNtf>
{
	private static readonly MessageParser<PeakArenaBattleReportNtf> _parser = new MessageParser<PeakArenaBattleReportNtf>(() => new PeakArenaBattleReportNtf());

	private UnknownFieldSet _unknownFields;

	public const int BattleReportFieldNumber = 1;

	private ProPeakArenaBattleReportInfo BattleReport_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleReportNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleReportInfo BattleReport
	{
		get
		{
			return BattleReport_;
		}
		set
		{
			BattleReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleReportNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleReportNtf(PeakArenaBattleReportNtf p1)
		: this()
	{
		BattleReport_ = ((p1.BattleReport_ != null) ? p1.BattleReport_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleReportNtf Clone()
	{
		return new PeakArenaBattleReportNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleReportNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleReportNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BattleReport, p1.BattleReport))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleReport_ != null)
		{
			num ^= BattleReport.GetHashCode();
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
		if (BattleReport_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BattleReport);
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
		if (BattleReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleReport);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleReportNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProPeakArenaBattleReportInfo();
			}
			BattleReport.MergeFrom(p1.BattleReport);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProPeakArenaBattleReportInfo();
			}
			p1.ReadMessage(BattleReport_);
		}
	}
}
