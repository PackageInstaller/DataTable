using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMomentOfSharedBattleReportCommon : IMessage<ProMomentOfSharedBattleReportCommon>, IMessage, IEquatable<ProMomentOfSharedBattleReportCommon>, IDeepCloneable<ProMomentOfSharedBattleReportCommon>
{
	private static readonly MessageParser<ProMomentOfSharedBattleReportCommon> _parser = new MessageParser<ProMomentOfSharedBattleReportCommon>(() => new ProMomentOfSharedBattleReportCommon());

	private UnknownFieldSet _unknownFields;

	public const int ReportInfoFieldNumber = 1;

	private ProBattleReportSharedCommonInfo ReportInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMomentOfSharedBattleReportCommon> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBattleReportSharedCommonInfo ReportInfo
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
	public ProMomentOfSharedBattleReportCommon()
	{
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedBattleReportCommon(ProMomentOfSharedBattleReportCommon p1)
		: this()
	{
		ReportInfo_ = ((p1.ReportInfo_ != null) ? p1.ReportInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedBattleReportCommon Clone()
	{
		return new ProMomentOfSharedBattleReportCommon(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMomentOfSharedBattleReportCommon);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfSharedBattleReportCommon p1)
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
	public void MergeFrom(ProMomentOfSharedBattleReportCommon p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ReportInfo_ != null)
		{
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProBattleReportSharedCommonInfo();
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
				ReportInfo_ = new ProBattleReportSharedCommonInfo();
			}
			p1.ReadMessage(ReportInfo_);
		}
	}
}
