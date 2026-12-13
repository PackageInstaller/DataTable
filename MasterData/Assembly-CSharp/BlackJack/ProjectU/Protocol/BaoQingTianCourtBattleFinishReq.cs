using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianCourtBattleFinishReq : IMessage<BaoQingTianCourtBattleFinishReq>, IMessage, IEquatable<BaoQingTianCourtBattleFinishReq>, IDeepCloneable<BaoQingTianCourtBattleFinishReq>
{
	private static readonly MessageParser<BaoQingTianCourtBattleFinishReq> _parser = new MessageParser<BaoQingTianCourtBattleFinishReq>(() => new BaoQingTianCourtBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int CaseIdFieldNumber = 1;

	private int CaseId_;

	public const int BattleReportFieldNumber = 2;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 3;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianCourtBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BaoQingTianReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CaseId
	{
		get
		{
			return CaseId_;
		}
		set
		{
			CaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecord BattleReport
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
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleFinishReq(BaoQingTianCourtBattleFinishReq _1)
		: this()
	{
		CaseId_ = _1.CaseId_;
		BattleReport_ = ((_1.BattleReport_ != null) ? _1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleFinishReq Clone()
	{
		return new BaoQingTianCourtBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BaoQingTianCourtBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianCourtBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CaseId != _1.CaseId)
		{
			return false;
		}
		if (!object.Equals(BattleReport, _1.BattleReport))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, _1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CaseId != 0)
		{
			num ^= CaseId.GetHashCode();
		}
		if (BattleReport_ != null)
		{
			num ^= BattleReport.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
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
		if (CaseId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CaseId);
		}
		if (BattleReport_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(StatisticsInfo);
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
		if (CaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CaseId);
		}
		if (BattleReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BaoQingTianCourtBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CaseId != 0)
		{
			CaseId = _1.CaseId;
		}
		if (_1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProBattleRecord();
			}
			BattleReport.MergeFrom(_1.BattleReport);
		}
		if (_1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(_1.StatisticsInfo);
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
			case 8u:
				CaseId = _1.ReadInt32();
				break;
			case 18u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleReport_);
				break;
			case 26u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				_1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}
