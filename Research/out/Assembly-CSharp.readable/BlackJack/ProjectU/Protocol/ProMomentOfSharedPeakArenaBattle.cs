using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMomentOfSharedPeakArenaBattle : IMessage<ProMomentOfSharedPeakArenaBattle>, IMessage, IEquatable<ProMomentOfSharedPeakArenaBattle>, IDeepCloneable<ProMomentOfSharedPeakArenaBattle>
{
	private static readonly MessageParser<ProMomentOfSharedPeakArenaBattle> _parser = new MessageParser<ProMomentOfSharedPeakArenaBattle>(() => new ProMomentOfSharedPeakArenaBattle());

	private UnknownFieldSet _unknownFields;

	public const int ReportInfoFieldNumber = 1;

	private ProPeakArenaBattleReportInfo ReportInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMomentOfSharedPeakArenaBattle> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleReportInfo ReportInfo
	{
		get
		{
			return ReportInfo_;
		}
		set
		{
			ReportInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedPeakArenaBattle()
	{
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedPeakArenaBattle(ProMomentOfSharedPeakArenaBattle p1)
		: this()
	{
		ReportInfo_ = ((p1.ReportInfo_ != null) ? p1.ReportInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedPeakArenaBattle Clone()
	{
		return new ProMomentOfSharedPeakArenaBattle(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMomentOfSharedPeakArenaBattle);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfSharedPeakArenaBattle p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(ReportInfo, p1.ReportInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReportInfo_ != null)
		{
			num ^= ReportInfo.GetHashCode();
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
		if (ReportInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(ReportInfo);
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
		if (ReportInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ReportInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMomentOfSharedPeakArenaBattle p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ReportInfo_ != null)
		{
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProPeakArenaBattleReportInfo();
			}
			ReportInfo.MergeFrom(p1.ReportInfo);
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
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProPeakArenaBattleReportInfo();
			}
			p1.ReadMessage(ReportInfo_);
		}
	}
}
