using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleReportWallWeeklyInfo : IMessage<ProBattleReportWallWeeklyInfo>, IMessage, IEquatable<ProBattleReportWallWeeklyInfo>, IDeepCloneable<ProBattleReportWallWeeklyInfo>
{
	private static readonly MessageParser<ProBattleReportWallWeeklyInfo> _parser = new MessageParser<ProBattleReportWallWeeklyInfo>(() => new ProBattleReportWallWeeklyInfo());

	private UnknownFieldSet _unknownFields;

	public const int LastRefreshSuccTimeFieldNumber = 1;

	private long LastRefreshSuccTime_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<ProBattleReportWallShowInfo> _repeated_Infos_codec = FieldCodec.ForMessage(18u, ProBattleReportWallShowInfo.Parser);

	private readonly RepeatedField<ProBattleReportWallShowInfo> Infos_ = new RepeatedField<ProBattleReportWallShowInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleReportWallWeeklyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(243);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long LastRefreshSuccTime
	{
		get
		{
			return LastRefreshSuccTime_;
		}
		set
		{
			LastRefreshSuccTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleReportWallShowInfo> Infos => Infos_;

	[DebuggerNonUserCode]
	public ProBattleReportWallWeeklyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallWeeklyInfo(ProBattleReportWallWeeklyInfo _1)
		: this()
	{
		LastRefreshSuccTime_ = _1.LastRefreshSuccTime_;
		Infos_ = _1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallWeeklyInfo Clone()
	{
		return new ProBattleReportWallWeeklyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleReportWallWeeklyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportWallWeeklyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LastRefreshSuccTime != _1.LastRefreshSuccTime)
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
		if (LastRefreshSuccTime != 0L)
		{
			num ^= LastRefreshSuccTime.GetHashCode();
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
		if (LastRefreshSuccTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(LastRefreshSuccTime);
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
		if (LastRefreshSuccTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastRefreshSuccTime);
		}
		num += Infos_.CalculateSize(_repeated_Infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleReportWallWeeklyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LastRefreshSuccTime != 0L)
			{
				LastRefreshSuccTime = _1.LastRefreshSuccTime;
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
				LastRefreshSuccTime = _1.ReadInt64();
				break;
			case 18u:
				Infos_.AddEntriesFrom(_1, _repeated_Infos_codec);
				break;
			}
		}
	}
}
