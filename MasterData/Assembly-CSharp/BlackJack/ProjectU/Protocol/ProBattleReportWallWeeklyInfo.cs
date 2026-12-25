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
	public ProBattleReportWallWeeklyInfo(ProBattleReportWallWeeklyInfo p1)
		: this()
	{
		LastRefreshSuccTime_ = p1.LastRefreshSuccTime_;
		Infos_ = p1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportWallWeeklyInfo Clone()
	{
		return new ProBattleReportWallWeeklyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleReportWallWeeklyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportWallWeeklyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LastRefreshSuccTime != p1.LastRefreshSuccTime)
		{
			return false;
		}
		if (!Infos_.Equals(p1.Infos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LastRefreshSuccTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(LastRefreshSuccTime);
		}
		Infos_.WriteTo(p1, _repeated_Infos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBattleReportWallWeeklyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LastRefreshSuccTime != 0L)
			{
				LastRefreshSuccTime = p1.LastRefreshSuccTime;
			}
			Infos_.Add(p1.Infos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				LastRefreshSuccTime = p1.ReadInt64();
				break;
			case 18u:
				Infos_.AddEntriesFrom(p1, _repeated_Infos_codec);
				break;
			}
		}
	}
}
