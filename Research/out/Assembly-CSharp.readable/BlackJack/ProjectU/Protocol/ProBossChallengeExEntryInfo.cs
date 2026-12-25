using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeExEntryInfo : IMessage<ProBossChallengeExEntryInfo>, IMessage, IEquatable<ProBossChallengeExEntryInfo>, IDeepCloneable<ProBossChallengeExEntryInfo>
{
	private static readonly MessageParser<ProBossChallengeExEntryInfo> _parser = new MessageParser<ProBossChallengeExEntryInfo>(() => new ProBossChallengeExEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int SweepTimesFieldNumber = 2;

	private int SweepTimes_;

	public const int NormalBestResultFieldNumber = 3;

	private ProBossChallengeExResultInfo NormalBestResult_;

	public const int ChallengeBestResultFieldNumber = 4;

	private ProBossChallengeExResultInfo ChallengeBestResult_;

	public const int LevelInfosFieldNumber = 5;

	private static readonly FieldCodec<ProBossChallengeExLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(42u, ProBossChallengeExLevelInfo.Parser);

	private readonly RepeatedField<ProBossChallengeExLevelInfo> LevelInfos_ = new RepeatedField<ProBossChallengeExLevelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeExEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(212);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepTimes
	{
		get
		{
			return SweepTimes_;
		}
		set
		{
			SweepTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultInfo NormalBestResult
	{
		get
		{
			return NormalBestResult_;
		}
		set
		{
			NormalBestResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultInfo ChallengeBestResult
	{
		get
		{
			return ChallengeBestResult_;
		}
		set
		{
			ChallengeBestResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBossChallengeExLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public ProBossChallengeExEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExEntryInfo(ProBossChallengeExEntryInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		SweepTimes_ = p1.SweepTimes_;
		NormalBestResult_ = ((p1.NormalBestResult_ != null) ? p1.NormalBestResult_.Clone() : null);
		ChallengeBestResult_ = ((p1.ChallengeBestResult_ != null) ? p1.ChallengeBestResult_.Clone() : null);
		LevelInfos_ = p1.LevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExEntryInfo Clone()
	{
		return new ProBossChallengeExEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBossChallengeExEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (SweepTimes != p1.SweepTimes)
		{
			return false;
		}
		if (!object.Equals(NormalBestResult, p1.NormalBestResult))
		{
			return false;
		}
		if (!object.Equals(ChallengeBestResult, p1.ChallengeBestResult))
		{
			return false;
		}
		if (!LevelInfos_.Equals(p1.LevelInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (SweepTimes != 0)
		{
			num ^= SweepTimes.GetHashCode();
		}
		if (NormalBestResult_ != null)
		{
			num ^= NormalBestResult.GetHashCode();
		}
		if (ChallengeBestResult_ != null)
		{
			num ^= ChallengeBestResult.GetHashCode();
		}
		num ^= LevelInfos_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (SweepTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SweepTimes);
		}
		if (NormalBestResult_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(NormalBestResult);
		}
		if (ChallengeBestResult_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(ChallengeBestResult);
		}
		LevelInfos_.WriteTo(p1, _repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (SweepTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepTimes);
		}
		if (NormalBestResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NormalBestResult);
		}
		if (ChallengeBestResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChallengeBestResult);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeExEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		if (p1.SweepTimes != 0)
		{
			SweepTimes = p1.SweepTimes;
		}
		if (p1.NormalBestResult_ != null)
		{
			if (NormalBestResult_ == null)
			{
				NormalBestResult_ = new ProBossChallengeExResultInfo();
			}
			NormalBestResult.MergeFrom(p1.NormalBestResult);
		}
		if (p1.ChallengeBestResult_ != null)
		{
			if (ChallengeBestResult_ == null)
			{
				ChallengeBestResult_ = new ProBossChallengeExResultInfo();
			}
			ChallengeBestResult.MergeFrom(p1.ChallengeBestResult);
		}
		LevelInfos_.Add(p1.LevelInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				SweepTimes = p1.ReadInt32();
				break;
			case 26u:
				if (NormalBestResult_ == null)
				{
					NormalBestResult_ = new ProBossChallengeExResultInfo();
				}
				p1.ReadMessage(NormalBestResult_);
				break;
			case 34u:
				if (ChallengeBestResult_ == null)
				{
					ChallengeBestResult_ = new ProBossChallengeExResultInfo();
				}
				p1.ReadMessage(ChallengeBestResult_);
				break;
			case 42u:
				LevelInfos_.AddEntriesFrom(p1, _repeated_LevelInfos_codec);
				break;
			}
		}
	}
}
