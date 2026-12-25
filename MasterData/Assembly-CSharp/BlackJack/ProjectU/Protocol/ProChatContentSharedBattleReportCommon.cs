using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatContentSharedBattleReportCommon : IMessage<ProChatContentSharedBattleReportCommon>, IMessage, IEquatable<ProChatContentSharedBattleReportCommon>, IDeepCloneable<ProChatContentSharedBattleReportCommon>
{
	private static readonly MessageParser<ProChatContentSharedBattleReportCommon> _parser = new MessageParser<ProChatContentSharedBattleReportCommon>(() => new ProChatContentSharedBattleReportCommon());

	private UnknownFieldSet _unknownFields;

	public const int ReportFieldNumber = 1;

	private ProBattleReportSharedCommonInfo Report_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatContentSharedBattleReportCommon> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBattleReportSharedCommonInfo Report
	{
		get
		{
			return Report_;
		}
		set
		{
			Report_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentSharedBattleReportCommon()
	{
	}

	[DebuggerNonUserCode]
	public ProChatContentSharedBattleReportCommon(ProChatContentSharedBattleReportCommon p1)
		: this()
	{
		Report_ = ((p1.Report_ != null) ? p1.Report_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatContentSharedBattleReportCommon Clone()
	{
		return new ProChatContentSharedBattleReportCommon(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChatContentSharedBattleReportCommon);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatContentSharedBattleReportCommon p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Report, p1.Report))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Report_ != null)
		{
			num ^= Report.GetHashCode();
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
		if (Report_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Report);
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
		if (Report_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Report);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatContentSharedBattleReportCommon p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Report_ != null)
		{
			if (Report_ == null)
			{
				Report_ = new ProBattleReportSharedCommonInfo();
			}
			Report.MergeFrom(p1.Report);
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
			if (Report_ == null)
			{
				Report_ = new ProBattleReportSharedCommonInfo();
			}
			p1.ReadMessage(Report_);
		}
	}
}
