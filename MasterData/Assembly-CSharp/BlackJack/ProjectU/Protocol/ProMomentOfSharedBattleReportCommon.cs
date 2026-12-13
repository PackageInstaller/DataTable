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
	public ProMomentOfSharedBattleReportCommon(ProMomentOfSharedBattleReportCommon _1)
		: this()
	{
		ReportInfo_ = ((_1.ReportInfo_ != null) ? _1.ReportInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedBattleReportCommon Clone()
	{
		return new ProMomentOfSharedBattleReportCommon(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMomentOfSharedBattleReportCommon);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfSharedBattleReportCommon _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(ReportInfo, _1.ReportInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ReportInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(ReportInfo);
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
	public void MergeFrom(ProMomentOfSharedBattleReportCommon _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ReportInfo_ != null)
		{
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProBattleReportSharedCommonInfo();
			}
			ReportInfo.MergeFrom(_1.ReportInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProBattleReportSharedCommonInfo();
			}
			_1.ReadMessage(ReportInfo_);
		}
	}
}
