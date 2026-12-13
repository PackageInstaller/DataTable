using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenPVPInfo : IMessage<ProSouShenPVPInfo>, IMessage, IEquatable<ProSouShenPVPInfo>, IDeepCloneable<ProSouShenPVPInfo>
{
	private static readonly MessageParser<ProSouShenPVPInfo> _parser = new MessageParser<ProSouShenPVPInfo>(() => new ProSouShenPVPInfo());

	private UnknownFieldSet _unknownFields;

	public const int WeekFirstWinStateFieldNumber = 1;

	private int WeekFirstWinState_;

	public const int WeekFirstWinDateFieldNumber = 2;

	private long WeekFirstWinDate_;

	public const int BattleReportsFieldNumber = 3;

	private static readonly FieldCodec<ProSouShenPVPBattleReportInfo> _repeated_BattleReports_codec = FieldCodec.ForMessage(26u, ProSouShenPVPBattleReportInfo.Parser);

	private readonly RepeatedField<ProSouShenPVPBattleReportInfo> BattleReports_ = new RepeatedField<ProSouShenPVPBattleReportInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenPVPInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int WeekFirstWinState
	{
		get
		{
			return WeekFirstWinState_;
		}
		set
		{
			WeekFirstWinState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long WeekFirstWinDate
	{
		get
		{
			return WeekFirstWinDate_;
		}
		set
		{
			WeekFirstWinDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenPVPBattleReportInfo> BattleReports => BattleReports_;

	[DebuggerNonUserCode]
	public ProSouShenPVPInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPInfo(ProSouShenPVPInfo _1)
		: this()
	{
		WeekFirstWinState_ = _1.WeekFirstWinState_;
		WeekFirstWinDate_ = _1.WeekFirstWinDate_;
		BattleReports_ = _1.BattleReports_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPInfo Clone()
	{
		return new ProSouShenPVPInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenPVPInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenPVPInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WeekFirstWinState != _1.WeekFirstWinState)
		{
			return false;
		}
		if (WeekFirstWinDate != _1.WeekFirstWinDate)
		{
			return false;
		}
		if (!BattleReports_.Equals(_1.BattleReports_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WeekFirstWinState != 0)
		{
			num ^= WeekFirstWinState.GetHashCode();
		}
		if (WeekFirstWinDate != 0L)
		{
			num ^= WeekFirstWinDate.GetHashCode();
		}
		num ^= BattleReports_.GetHashCode();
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
		if (WeekFirstWinState != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WeekFirstWinState);
		}
		if (WeekFirstWinDate != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(WeekFirstWinDate);
		}
		BattleReports_.WriteTo(_1, _repeated_BattleReports_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (WeekFirstWinState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekFirstWinState);
		}
		if (WeekFirstWinDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeekFirstWinDate);
		}
		num += BattleReports_.CalculateSize(_repeated_BattleReports_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenPVPInfo _1)
	{
		if (_1 != null)
		{
			if (_1.WeekFirstWinState != 0)
			{
				WeekFirstWinState = _1.WeekFirstWinState;
			}
			if (_1.WeekFirstWinDate != 0L)
			{
				WeekFirstWinDate = _1.WeekFirstWinDate;
			}
			BattleReports_.Add(_1.BattleReports_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				WeekFirstWinState = _1.ReadInt32();
				break;
			case 16u:
				WeekFirstWinDate = _1.ReadInt64();
				break;
			case 26u:
				BattleReports_.AddEntriesFrom(_1, _repeated_BattleReports_codec);
				break;
			}
		}
	}
}
