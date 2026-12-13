using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMomentOfSharedArenaBattle : IMessage<ProMomentOfSharedArenaBattle>, IMessage, IEquatable<ProMomentOfSharedArenaBattle>, IDeepCloneable<ProMomentOfSharedArenaBattle>
{
	private static readonly MessageParser<ProMomentOfSharedArenaBattle> _parser = new MessageParser<ProMomentOfSharedArenaBattle>(() => new ProMomentOfSharedArenaBattle());

	private UnknownFieldSet _unknownFields;

	public const int ReportInfoFieldNumber = 1;

	private ProArenaBattleReportInfo ReportInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMomentOfSharedArenaBattle> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProArenaBattleReportInfo ReportInfo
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
	public ProMomentOfSharedArenaBattle()
	{
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedArenaBattle(ProMomentOfSharedArenaBattle _1)
		: this()
	{
		ReportInfo_ = ((_1.ReportInfo_ != null) ? _1.ReportInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfSharedArenaBattle Clone()
	{
		return new ProMomentOfSharedArenaBattle(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMomentOfSharedArenaBattle);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfSharedArenaBattle _1)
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
	public void MergeFrom(ProMomentOfSharedArenaBattle _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ReportInfo_ != null)
		{
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProArenaBattleReportInfo();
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
				ReportInfo_ = new ProArenaBattleReportInfo();
			}
			_1.ReadMessage(ReportInfo_);
		}
	}
}
