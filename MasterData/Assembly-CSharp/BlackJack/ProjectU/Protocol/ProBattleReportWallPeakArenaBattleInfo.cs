using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleReportWallPeakArenaBattleInfo : IMessage<ProBattleReportWallPeakArenaBattleInfo>, IMessage, IEquatable<ProBattleReportWallPeakArenaBattleInfo>, IDeepCloneable<ProBattleReportWallPeakArenaBattleInfo>
{
	private static readonly MessageParser<ProBattleReportWallPeakArenaBattleInfo> _parser = new MessageParser<ProBattleReportWallPeakArenaBattleInfo>(() => new ProBattleReportWallPeakArenaBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int ReportInfoFieldNumber = 1;

	private ProPeakArenaBattleReportInfo ReportInfo_;

	public const int BattleRecordFieldNumber = 2;

	private ProBattleRecord BattleRecord_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleReportWallPeakArenaBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(229);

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
	public ProBattleRecord BattleRecord
	{
		get
		{
			return BattleRecord_;
		}
		set
		{
			BattleRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallPeakArenaBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallPeakArenaBattleInfo(ProBattleReportWallPeakArenaBattleInfo _1)
		: this()
	{
		ReportInfo_ = ((_1.ReportInfo_ != null) ? _1.ReportInfo_.Clone() : null);
		BattleRecord_ = ((_1.BattleRecord_ != null) ? _1.BattleRecord_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallPeakArenaBattleInfo Clone()
	{
		return new ProBattleReportWallPeakArenaBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleReportWallPeakArenaBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportWallPeakArenaBattleInfo _1)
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
		if (!object.Equals(BattleRecord, _1.BattleRecord))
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
		if (BattleRecord_ != null)
		{
			num ^= BattleRecord.GetHashCode();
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
		if (BattleRecord_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BattleRecord);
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
		if (BattleRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleRecord);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleReportWallPeakArenaBattleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ReportInfo_ != null)
		{
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProPeakArenaBattleReportInfo();
			}
			ReportInfo.MergeFrom(_1.ReportInfo);
		}
		if (_1.BattleRecord_ != null)
		{
			if (BattleRecord_ == null)
			{
				BattleRecord_ = new ProBattleRecord();
			}
			BattleRecord.MergeFrom(_1.BattleRecord);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				if (ReportInfo_ == null)
				{
					ReportInfo_ = new ProPeakArenaBattleReportInfo();
				}
				_1.ReadMessage(ReportInfo_);
				break;
			case 18u:
				if (BattleRecord_ == null)
				{
					BattleRecord_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleRecord_);
				break;
			}
		}
	}
}
