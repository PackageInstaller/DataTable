using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetBattleReportWallInfoAck : IMessage<GetBattleReportWallInfoAck>, IMessage, IEquatable<GetBattleReportWallInfoAck>, IDeepCloneable<GetBattleReportWallInfoAck>
{
	private static readonly MessageParser<GetBattleReportWallInfoAck> _parser = new MessageParser<GetBattleReportWallInfoAck>(() => new GetBattleReportWallInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DailyInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBattleReportWallDailyInfo> _repeated_DailyInfos_codec = FieldCodec.ForMessage(18u, ProBattleReportWallDailyInfo.Parser);

	private readonly RepeatedField<ProBattleReportWallDailyInfo> DailyInfos_ = new RepeatedField<ProBattleReportWallDailyInfo>();

	public const int WeeklyInfoFieldNumber = 3;

	private ProBattleReportWallWeeklyInfo WeeklyInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GetBattleReportWallInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReportWallReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleReportWallDailyInfo> DailyInfos => DailyInfos_;

	[DebuggerNonUserCode]
	public ProBattleReportWallWeeklyInfo WeeklyInfo
	{
		get
		{
			return WeeklyInfo_;
		}
		set
		{
			WeeklyInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetBattleReportWallInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GetBattleReportWallInfoAck(GetBattleReportWallInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		DailyInfos_ = _1.DailyInfos_.Clone();
		WeeklyInfo_ = ((_1.WeeklyInfo_ != null) ? _1.WeeklyInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetBattleReportWallInfoAck Clone()
	{
		return new GetBattleReportWallInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetBattleReportWallInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetBattleReportWallInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!DailyInfos_.Equals(_1.DailyInfos_))
		{
			return false;
		}
		if (!object.Equals(WeeklyInfo, _1.WeeklyInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= DailyInfos_.GetHashCode();
		if (WeeklyInfo_ != null)
		{
			num ^= WeeklyInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		DailyInfos_.WriteTo(_1, _repeated_DailyInfos_codec);
		if (WeeklyInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(WeeklyInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += DailyInfos_.CalculateSize(_repeated_DailyInfos_codec);
		if (WeeklyInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WeeklyInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetBattleReportWallInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		DailyInfos_.Add(_1.DailyInfos_);
		if (_1.WeeklyInfo_ != null)
		{
			if (WeeklyInfo_ == null)
			{
				WeeklyInfo_ = new ProBattleReportWallWeeklyInfo();
			}
			WeeklyInfo.MergeFrom(_1.WeeklyInfo);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				DailyInfos_.AddEntriesFrom(_1, _repeated_DailyInfos_codec);
				break;
			case 26u:
				if (WeeklyInfo_ == null)
				{
					WeeklyInfo_ = new ProBattleReportWallWeeklyInfo();
				}
				_1.ReadMessage(WeeklyInfo_);
				break;
			}
		}
	}
}
