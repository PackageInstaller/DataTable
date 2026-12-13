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
	public ProBossChallengeExEntryInfo(ProBossChallengeExEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		SweepTimes_ = _1.SweepTimes_;
		NormalBestResult_ = ((_1.NormalBestResult_ != null) ? _1.NormalBestResult_.Clone() : null);
		ChallengeBestResult_ = ((_1.ChallengeBestResult_ != null) ? _1.ChallengeBestResult_.Clone() : null);
		LevelInfos_ = _1.LevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExEntryInfo Clone()
	{
		return new ProBossChallengeExEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBossChallengeExEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (SweepTimes != _1.SweepTimes)
		{
			return false;
		}
		if (!object.Equals(NormalBestResult, _1.NormalBestResult))
		{
			return false;
		}
		if (!object.Equals(ChallengeBestResult, _1.ChallengeBestResult))
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (SweepTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SweepTimes);
		}
		if (NormalBestResult_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(NormalBestResult);
		}
		if (ChallengeBestResult_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ChallengeBestResult);
		}
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProBossChallengeExEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		if (_1.SweepTimes != 0)
		{
			SweepTimes = _1.SweepTimes;
		}
		if (_1.NormalBestResult_ != null)
		{
			if (NormalBestResult_ == null)
			{
				NormalBestResult_ = new ProBossChallengeExResultInfo();
			}
			NormalBestResult.MergeFrom(_1.NormalBestResult);
		}
		if (_1.ChallengeBestResult_ != null)
		{
			if (ChallengeBestResult_ == null)
			{
				ChallengeBestResult_ = new ProBossChallengeExResultInfo();
			}
			ChallengeBestResult.MergeFrom(_1.ChallengeBestResult);
		}
		LevelInfos_.Add(_1.LevelInfos_);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				SweepTimes = _1.ReadInt32();
				break;
			case 26u:
				if (NormalBestResult_ == null)
				{
					NormalBestResult_ = new ProBossChallengeExResultInfo();
				}
				_1.ReadMessage(NormalBestResult_);
				break;
			case 34u:
				if (ChallengeBestResult_ == null)
				{
					ChallengeBestResult_ = new ProBossChallengeExResultInfo();
				}
				_1.ReadMessage(ChallengeBestResult_);
				break;
			case 42u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			}
		}
	}
}
