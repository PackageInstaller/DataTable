using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeExResultInfo : IMessage<ProBossChallengeExResultInfo>, IMessage, IEquatable<ProBossChallengeExResultInfo>, IDeepCloneable<ProBossChallengeExResultInfo>
{
	private static readonly MessageParser<ProBossChallengeExResultInfo> _parser = new MessageParser<ProBossChallengeExResultInfo>(() => new ProBossChallengeExResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int ScoreInfoFieldNumber = 1;

	private ProBossChallengeExResultScoreInfo ScoreInfo_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBossChallengeExResultLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProBossChallengeExResultLevelInfo.Parser);

	private readonly RepeatedField<ProBossChallengeExResultLevelInfo> LevelInfos_ = new RepeatedField<ProBossChallengeExResultLevelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeExResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(210);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBossChallengeExResultScoreInfo ScoreInfo
	{
		get
		{
			return ScoreInfo_;
		}
		set
		{
			ScoreInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBossChallengeExResultLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public ProBossChallengeExResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultInfo(ProBossChallengeExResultInfo _1)
		: this()
	{
		ScoreInfo_ = ((_1.ScoreInfo_ != null) ? _1.ScoreInfo_.Clone() : null);
		LevelInfos_ = _1.LevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultInfo Clone()
	{
		return new ProBossChallengeExResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBossChallengeExResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(ScoreInfo, _1.ScoreInfo))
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
		if (ScoreInfo_ != null)
		{
			num ^= ScoreInfo.GetHashCode();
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
		if (ScoreInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(ScoreInfo);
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
		if (ScoreInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ScoreInfo);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeExResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ScoreInfo_ != null)
		{
			if (ScoreInfo_ == null)
			{
				ScoreInfo_ = new ProBossChallengeExResultScoreInfo();
			}
			ScoreInfo.MergeFrom(_1.ScoreInfo);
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
			case 10u:
				if (ScoreInfo_ == null)
				{
					ScoreInfo_ = new ProBossChallengeExResultScoreInfo();
				}
				_1.ReadMessage(ScoreInfo_);
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			}
		}
	}
}
