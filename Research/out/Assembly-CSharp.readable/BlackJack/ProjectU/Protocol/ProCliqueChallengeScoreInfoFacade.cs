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
	public ProCliqueChallengeScoreInfoFacade(ProCliqueChallengeScoreInfoFacade p1)
		: this()
	{
		SummaryScoreInfo_ = ((p1.SummaryScoreInfo_ != null) ? p1.SummaryScoreInfo_.Clone() : null);
		LevelInfos_ = p1.LevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoFacade Clone()
	{
		return new ProCliqueChallengeScoreInfoFacade(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCliqueChallengeScoreInfoFacade);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeScoreInfoFacade p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SummaryScoreInfo, p1.SummaryScoreInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SummaryScoreInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SummaryScoreInfo);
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
	public void MergeFrom(ProCliqueChallengeScoreInfoFacade p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SummaryScoreInfo_ != null)
		{
			if (SummaryScoreInfo_ == null)
			{
				SummaryScoreInfo_ = new ProCliqueChallengeScoreInfoSummary();
			}
			SummaryScoreInfo.MergeFrom(p1.SummaryScoreInfo);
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
			case 10u:
				if (SummaryScoreInfo_ == null)
				{
					SummaryScoreInfo_ = new ProCliqueChallengeScoreInfoSummary();
				}
				p1.ReadMessage(SummaryScoreInfo_);
				break;
			case 18u:
				LevelInfos_.AddEntriesFrom(p1, _repeated_LevelInfos_codec);
				break;
			}
		}
	}
}
