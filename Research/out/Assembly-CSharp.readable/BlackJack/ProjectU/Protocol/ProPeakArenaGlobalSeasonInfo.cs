using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaGlobalSeasonInfo : IMessage<ProPeakArenaGlobalSeasonInfo>, IMessage, IEquatable<ProPeakArenaGlobalSeasonInfo>, IDeepCloneable<ProPeakArenaGlobalSeasonInfo>
{
	private static readonly MessageParser<ProPeakArenaGlobalSeasonInfo> _parser = new MessageParser<ProPeakArenaGlobalSeasonInfo>(() => new ProPeakArenaGlobalSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonFieldNumber = 1;

	private int Season_;

	public const int MatchupInfosFieldNumber = 2;

	private static readonly FieldCodec<ProPeakArenaPlayOffMatchupInfo> _repeated_MatchupInfos_codec = FieldCodec.ForMessage(18u, ProPeakArenaPlayOffMatchupInfo.Parser);

	private readonly RepeatedField<ProPeakArenaPlayOffMatchupInfo> MatchupInfos_ = new RepeatedField<ProPeakArenaPlayOffMatchupInfo>();

	public const int SeasonEndTimeFieldNumber = 3;

	private long SeasonEndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaGlobalSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(238);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Season
	{
		get
		{
			return Season_;
		}
		set
		{
			Season_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaPlayOffMatchupInfo> MatchupInfos => MatchupInfos_;

	[DebuggerNonUserCode]
	public long SeasonEndTime
	{
		get
		{
			return SeasonEndTime_;
		}
		set
		{
			SeasonEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaGlobalSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaGlobalSeasonInfo(ProPeakArenaGlobalSeasonInfo p1)
		: this()
	{
		Season_ = p1.Season_;
		MatchupInfos_ = p1.MatchupInfos_.Clone();
		SeasonEndTime_ = p1.SeasonEndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaGlobalSeasonInfo Clone()
	{
		return new ProPeakArenaGlobalSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaGlobalSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaGlobalSeasonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Season != p1.Season)
		{
			return false;
		}
		if (!MatchupInfos_.Equals(p1.MatchupInfos_))
		{
			return false;
		}
		if (SeasonEndTime != p1.SeasonEndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Season != 0)
		{
			num ^= Season.GetHashCode();
		}
		num ^= MatchupInfos_.GetHashCode();
		if (SeasonEndTime != 0L)
		{
			num ^= SeasonEndTime.GetHashCode();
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
		if (Season != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Season);
		}
		MatchupInfos_.WriteTo(p1, _repeated_MatchupInfos_codec);
		if (SeasonEndTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(SeasonEndTime);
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
		if (Season != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Season);
		}
		num += MatchupInfos_.CalculateSize(_repeated_MatchupInfos_codec);
		if (SeasonEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaGlobalSeasonInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Season != 0)
			{
				Season = p1.Season;
			}
			MatchupInfos_.Add(p1.MatchupInfos_);
			if (p1.SeasonEndTime != 0L)
			{
				SeasonEndTime = p1.SeasonEndTime;
			}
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
				Season = p1.ReadInt32();
				break;
			case 18u:
				MatchupInfos_.AddEntriesFrom(p1, _repeated_MatchupInfos_codec);
				break;
			case 24u:
				SeasonEndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
