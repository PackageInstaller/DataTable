using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PreviewLevelBattleFinishReq : IMessage<PreviewLevelBattleFinishReq>, IMessage, IEquatable<PreviewLevelBattleFinishReq>, IDeepCloneable<PreviewLevelBattleFinishReq>
{
	private static readonly MessageParser<PreviewLevelBattleFinishReq> _parser = new MessageParser<PreviewLevelBattleFinishReq>(() => new PreviewLevelBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int CardPoolIdFieldNumber = 1;

	private int CardPoolId_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int BattleReportFieldNumber = 3;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 4;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PreviewLevelBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PreviewLevelReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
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
	public PreviewLevelBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public PreviewLevelBattleFinishReq(PreviewLevelBattleFinishReq _1)
		: this()
	{
		CardPoolId_ = _1.CardPoolId_;
		LevelId_ = _1.LevelId_;
		BattleReport_ = ((_1.BattleReport_ != null) ? _1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PreviewLevelBattleFinishReq Clone()
	{
		return new PreviewLevelBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PreviewLevelBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PreviewLevelBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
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
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CardPoolId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (BattleReport_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(34);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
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
	public void MergeFrom(PreviewLevelBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CardPoolId != 0)
		{
			CardPoolId = _1.CardPoolId;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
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
				CardPoolId = _1.ReadInt32();
				break;
			case 16u:
				LevelId = _1.ReadInt32();
				break;
			case 26u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleReport_);
				break;
			case 34u:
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
