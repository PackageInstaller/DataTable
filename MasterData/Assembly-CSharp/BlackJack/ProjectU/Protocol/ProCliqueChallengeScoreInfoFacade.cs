using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCliqueChallengeScoreInfoFacade : IMessage<ProCliqueChallengeScoreInfoFacade>, IMessage, IEquatable<ProCliqueChallengeScoreInfoFacade>, IDeepCloneable<ProCliqueChallengeScoreInfoFacade>
{
	private static readonly MessageParser<ProCliqueChallengeScoreInfoFacade> _parser = new MessageParser<ProCliqueChallengeScoreInfoFacade>(() => new ProCliqueChallengeScoreInfoFacade());

	private UnknownFieldSet _unknownFields;

	public const int SummaryScoreInfoFieldNumber = 1;

	private ProCliqueChallengeScoreInfoSummary SummaryScoreInfo_;

	public const int LevelInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCliqueChallengeLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(18u, ProCliqueChallengeLevelInfo.Parser);

	private readonly RepeatedField<ProCliqueChallengeLevelInfo> LevelInfos_ = new RepeatedField<ProCliqueChallengeLevelInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCliqueChallengeScoreInfoFacade> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(304);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoSummary SummaryScoreInfo
	{
		get
		{
			return SummaryScoreInfo_;
		}
		set
		{
			SummaryScoreInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCliqueChallengeLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoFacade()
	{
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoFacade(ProCliqueChallengeScoreInfoFacade _1)
		: this()
	{
		SummaryScoreInfo_ = ((_1.SummaryScoreInfo_ != null) ? _1.SummaryScoreInfo_.Clone() : null);
		LevelInfos_ = _1.LevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoFacade Clone()
	{
		return new ProCliqueChallengeScoreInfoFacade(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCliqueChallengeScoreInfoFacade);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeScoreInfoFacade _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SummaryScoreInfo, _1.SummaryScoreInfo))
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
		if (SummaryScoreInfo_ != null)
		{
			num ^= SummaryScoreInfo.GetHashCode();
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
		if (SummaryScoreInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SummaryScoreInfo);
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
		if (SummaryScoreInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SummaryScoreInfo);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCliqueChallengeScoreInfoFacade _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SummaryScoreInfo_ != null)
		{
			if (SummaryScoreInfo_ == null)
			{
				SummaryScoreInfo_ = new ProCliqueChallengeScoreInfoSummary();
			}
			SummaryScoreInfo.MergeFrom(_1.SummaryScoreInfo);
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
				if (SummaryScoreInfo_ == null)
				{
					SummaryScoreInfo_ = new ProCliqueChallengeScoreInfoSummary();
				}
				_1.ReadMessage(SummaryScoreInfo_);
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			}
		}
	}
}
