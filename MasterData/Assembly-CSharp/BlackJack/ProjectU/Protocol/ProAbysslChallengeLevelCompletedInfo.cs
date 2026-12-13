using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbysslChallengeLevelCompletedInfo : IMessage<ProAbysslChallengeLevelCompletedInfo>, IMessage, IEquatable<ProAbysslChallengeLevelCompletedInfo>, IDeepCloneable<ProAbysslChallengeLevelCompletedInfo>
{
	private static readonly MessageParser<ProAbysslChallengeLevelCompletedInfo> _parser = new MessageParser<ProAbysslChallengeLevelCompletedInfo>(() => new ProAbysslChallengeLevelCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int CompletedTopDamageCharInfosFieldNumber = 5;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CompletedTopDamageCharInfos_codec = FieldCodec.ForMessage(42u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CompletedTopDamageCharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int OldCompletedTopDamageCharInfosFieldNumber = 6;

	private static readonly FieldCodec<ProAbysslChallengeCompletedTopDamageCharInfos> _repeated_OldCompletedTopDamageCharInfos_codec = FieldCodec.ForMessage(50u, ProAbysslChallengeCompletedTopDamageCharInfos.Parser);

	private readonly RepeatedField<ProAbysslChallengeCompletedTopDamageCharInfos> OldCompletedTopDamageCharInfos_ = new RepeatedField<ProAbysslChallengeCompletedTopDamageCharInfos>();

	public const int RankIndexFieldNumber = 7;

	private int RankIndex_;

	public const int ReInforceSkillsFieldNumber = 8;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceSkills_codec = FieldCodec.ForMessage(66u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceSkills_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	public const int OldReInforceSkillsFieldNumber = 9;

	private static readonly FieldCodec<ProAbysslChallengeCompletedTopDamageReInforceSkills> _repeated_OldReInforceSkills_codec = FieldCodec.ForMessage(74u, ProAbysslChallengeCompletedTopDamageReInforceSkills.Parser);

	private readonly RepeatedField<ProAbysslChallengeCompletedTopDamageReInforceSkills> OldReInforceSkills_ = new RepeatedField<ProAbysslChallengeCompletedTopDamageReInforceSkills>();

	[DebuggerNonUserCode]
	public static MessageParser<ProAbysslChallengeLevelCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(309);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CompletedTopDamageCharInfos => CompletedTopDamageCharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProAbysslChallengeCompletedTopDamageCharInfos> OldCompletedTopDamageCharInfos => OldCompletedTopDamageCharInfos_;

	[DebuggerNonUserCode]
	public int RankIndex
	{
		get
		{
			return RankIndex_;
		}
		set
		{
			RankIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceSkills => ReInforceSkills_;

	[DebuggerNonUserCode]
	public RepeatedField<ProAbysslChallengeCompletedTopDamageReInforceSkills> OldReInforceSkills => OldReInforceSkills_;

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelCompletedInfo(ProAbysslChallengeLevelCompletedInfo _1)
		: this()
	{
		CompletedTopDamageCharInfos_ = _1.CompletedTopDamageCharInfos_.Clone();
		OldCompletedTopDamageCharInfos_ = _1.OldCompletedTopDamageCharInfos_.Clone();
		RankIndex_ = _1.RankIndex_;
		ReInforceSkills_ = _1.ReInforceSkills_.Clone();
		OldReInforceSkills_ = _1.OldReInforceSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelCompletedInfo Clone()
	{
		return new ProAbysslChallengeLevelCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbysslChallengeLevelCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeLevelCompletedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CompletedTopDamageCharInfos_.Equals(_1.CompletedTopDamageCharInfos_))
		{
			return false;
		}
		if (!OldCompletedTopDamageCharInfos_.Equals(_1.OldCompletedTopDamageCharInfos_))
		{
			return false;
		}
		if (RankIndex != _1.RankIndex)
		{
			return false;
		}
		if (!ReInforceSkills_.Equals(_1.ReInforceSkills_))
		{
			return false;
		}
		if (!OldReInforceSkills_.Equals(_1.OldReInforceSkills_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CompletedTopDamageCharInfos_.GetHashCode();
		num ^= OldCompletedTopDamageCharInfos_.GetHashCode();
		if (RankIndex != 0)
		{
			num ^= RankIndex.GetHashCode();
		}
		num ^= ReInforceSkills_.GetHashCode();
		num ^= OldReInforceSkills_.GetHashCode();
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
		CompletedTopDamageCharInfos_.WriteTo(_1, _repeated_CompletedTopDamageCharInfos_codec);
		OldCompletedTopDamageCharInfos_.WriteTo(_1, _repeated_OldCompletedTopDamageCharInfos_codec);
		if (RankIndex != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RankIndex);
		}
		ReInforceSkills_.WriteTo(_1, _repeated_ReInforceSkills_codec);
		OldReInforceSkills_.WriteTo(_1, _repeated_OldReInforceSkills_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CompletedTopDamageCharInfos_.CalculateSize(_repeated_CompletedTopDamageCharInfos_codec);
		num += OldCompletedTopDamageCharInfos_.CalculateSize(_repeated_OldCompletedTopDamageCharInfos_codec);
		if (RankIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankIndex);
		}
		num += ReInforceSkills_.CalculateSize(_repeated_ReInforceSkills_codec);
		num += OldReInforceSkills_.CalculateSize(_repeated_OldReInforceSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbysslChallengeLevelCompletedInfo _1)
	{
		if (_1 != null)
		{
			CompletedTopDamageCharInfos_.Add(_1.CompletedTopDamageCharInfos_);
			OldCompletedTopDamageCharInfos_.Add(_1.OldCompletedTopDamageCharInfos_);
			if (_1.RankIndex != 0)
			{
				RankIndex = _1.RankIndex;
			}
			ReInforceSkills_.Add(_1.ReInforceSkills_);
			OldReInforceSkills_.Add(_1.OldReInforceSkills_);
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
			case 42u:
				CompletedTopDamageCharInfos_.AddEntriesFrom(_1, _repeated_CompletedTopDamageCharInfos_codec);
				break;
			case 50u:
				OldCompletedTopDamageCharInfos_.AddEntriesFrom(_1, _repeated_OldCompletedTopDamageCharInfos_codec);
				break;
			case 56u:
				RankIndex = _1.ReadInt32();
				break;
			case 66u:
				ReInforceSkills_.AddEntriesFrom(_1, _repeated_ReInforceSkills_codec);
				break;
			case 74u:
				OldReInforceSkills_.AddEntriesFrom(_1, _repeated_OldReInforceSkills_codec);
				break;
			}
		}
	}
}
