using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleReportWallDailyInfo : IMessage<ProBattleReportWallDailyInfo>, IMessage, IEquatable<ProBattleReportWallDailyInfo>, IDeepCloneable<ProBattleReportWallDailyInfo>
{
	private static readonly MessageParser<ProBattleReportWallDailyInfo> _parser = new MessageParser<ProBattleReportWallDailyInfo>(() => new ProBattleReportWallDailyInfo());

	private UnknownFieldSet _unknownFields;

	public const int DailyDateFieldNumber = 1;

	private long DailyDate_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<ProBattleReportWallShowInfo> _repeated_Infos_codec = FieldCodec.ForMessage(18u, ProBattleReportWallShowInfo.Parser);

	private readonly RepeatedField<ProBattleReportWallShowInfo> Infos_ = new RepeatedField<ProBattleReportWallShowInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleReportWallDailyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(242);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long DailyDate
	{
		get
		{
			return DailyDate_;
		}
		set
		{
			DailyDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleReportWallShowInfo> Infos => Infos_;

	[DebuggerNonUserCode]
	public ProBattleReportWallDailyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallDailyInfo(ProBattleReportWallDailyInfo _1)
		: this()
	{
		DailyDate_ = _1.DailyDate_;
		Infos_ = _1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallDailyInfo Clone()
	{
		return new ProBattleReportWallDailyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleReportWallDailyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportWallDailyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DailyDate != _1.DailyDate)
		{
			return false;
		}
		if (!Infos_.Equals(_1.Infos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DailyDate != 0L)
		{
			num ^= DailyDate.GetHashCode();
		}
		num ^= Infos_.GetHashCode();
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
		if (DailyDate != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(DailyDate);
		}
		Infos_.WriteTo(_1, _repeated_Infos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DailyDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DailyDate);
		}
		num += Infos_.CalculateSize(_repeated_Infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleReportWallDailyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.DailyDate != 0L)
			{
				DailyDate = _1.DailyDate;
			}
			Infos_.Add(_1.Infos_);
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
				DailyDate = _1.ReadInt64();
				break;
			case 18u:
				Infos_.AddEntriesFrom(_1, _repeated_Infos_codec);
				break;
			}
		}
	}
}
