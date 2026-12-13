using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattlePVEBattleInfo : IMessage<ProGuildBattlePVEBattleInfo>, IMessage, IEquatable<ProGuildBattlePVEBattleInfo>, IDeepCloneable<ProGuildBattlePVEBattleInfo>
{
	private static readonly MessageParser<ProGuildBattlePVEBattleInfo> _parser = new MessageParser<ProGuildBattlePVEBattleInfo>(() => new ProGuildBattlePVEBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int StartSeasonIdFieldNumber = 1;

	private int StartSeasonId_;

	public const int StartStageFieldNumber = 2;

	private int StartStage_;

	public const int LibraryIdFieldNumber = 3;

	private int LibraryId_;

	public const int LevelGroupIdFieldNumber = 4;

	private int LevelGroupId_;

	public const int LevelIdFieldNumber = 5;

	private int LevelId_;

	public const int HeroInfoIdFieldNumber = 6;

	private int HeroInfoId_;

	public const int ActorDetailInfosFieldNumber = 7;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationMember> _repeated_ActorDetailInfos_codec = FieldCodec.ForMessage(58u, ProPlayerTeamBattleFormationMember.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationMember> ActorDetailInfos_ = new RepeatedField<ProPlayerTeamBattleFormationMember>();

	public const int EnvBufIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_EnvBufIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> EnvBufIds_ = new RepeatedField<int>();

	public const int TalentTriggersFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_TalentTriggers_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> TalentTriggers_ = new RepeatedField<int>();

	public const int TalentExtraDropIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_TalentExtraDropIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> TalentExtraDropIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattlePVEBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(265);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StartSeasonId
	{
		get
		{
			return StartSeasonId_;
		}
		set
		{
			StartSeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartStage
	{
		get
		{
			return StartStage_;
		}
		set
		{
			StartStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LibraryId
	{
		get
		{
			return LibraryId_;
		}
		set
		{
			LibraryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelGroupId
	{
		get
		{
			return LevelGroupId_;
		}
		set
		{
			LevelGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeroInfoId
	{
		get
		{
			return HeroInfoId_;
		}
		set
		{
			HeroInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationMember> ActorDetailInfos => ActorDetailInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EnvBufIds => EnvBufIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TalentTriggers => TalentTriggers_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TalentExtraDropIds => TalentExtraDropIds_;

	[DebuggerNonUserCode]
	public ProGuildBattlePVEBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePVEBattleInfo(ProGuildBattlePVEBattleInfo _1)
		: this()
	{
		StartSeasonId_ = _1.StartSeasonId_;
		StartStage_ = _1.StartStage_;
		LibraryId_ = _1.LibraryId_;
		LevelGroupId_ = _1.LevelGroupId_;
		LevelId_ = _1.LevelId_;
		HeroInfoId_ = _1.HeroInfoId_;
		ActorDetailInfos_ = _1.ActorDetailInfos_.Clone();
		EnvBufIds_ = _1.EnvBufIds_.Clone();
		TalentTriggers_ = _1.TalentTriggers_.Clone();
		TalentExtraDropIds_ = _1.TalentExtraDropIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePVEBattleInfo Clone()
	{
		return new ProGuildBattlePVEBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattlePVEBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattlePVEBattleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StartSeasonId != _1.StartSeasonId)
		{
			return false;
		}
		if (StartStage != _1.StartStage)
		{
			return false;
		}
		if (LibraryId != _1.LibraryId)
		{
			return false;
		}
		if (LevelGroupId != _1.LevelGroupId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (HeroInfoId != _1.HeroInfoId)
		{
			return false;
		}
		if (!ActorDetailInfos_.Equals(_1.ActorDetailInfos_))
		{
			return false;
		}
		if (!EnvBufIds_.Equals(_1.EnvBufIds_))
		{
			return false;
		}
		if (!TalentTriggers_.Equals(_1.TalentTriggers_))
		{
			return false;
		}
		if (!TalentExtraDropIds_.Equals(_1.TalentExtraDropIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StartSeasonId != 0)
		{
			num ^= StartSeasonId.GetHashCode();
		}
		if (StartStage != 0)
		{
			num ^= StartStage.GetHashCode();
		}
		if (LibraryId != 0)
		{
			num ^= LibraryId.GetHashCode();
		}
		if (LevelGroupId != 0)
		{
			num ^= LevelGroupId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (HeroInfoId != 0)
		{
			num ^= HeroInfoId.GetHashCode();
		}
		num ^= ActorDetailInfos_.GetHashCode();
		num ^= EnvBufIds_.GetHashCode();
		num ^= TalentTriggers_.GetHashCode();
		num ^= TalentExtraDropIds_.GetHashCode();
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
		if (StartSeasonId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StartSeasonId);
		}
		if (StartStage != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StartStage);
		}
		if (LibraryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelGroupId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LevelId);
		}
		if (HeroInfoId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(HeroInfoId);
		}
		ActorDetailInfos_.WriteTo(_1, _repeated_ActorDetailInfos_codec);
		EnvBufIds_.WriteTo(_1, _repeated_EnvBufIds_codec);
		TalentTriggers_.WriteTo(_1, _repeated_TalentTriggers_codec);
		TalentExtraDropIds_.WriteTo(_1, _repeated_TalentExtraDropIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (StartSeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartSeasonId);
		}
		if (StartStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartStage);
		}
		if (LibraryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroupId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (HeroInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroInfoId);
		}
		num += ActorDetailInfos_.CalculateSize(_repeated_ActorDetailInfos_codec);
		num += EnvBufIds_.CalculateSize(_repeated_EnvBufIds_codec);
		num += TalentTriggers_.CalculateSize(_repeated_TalentTriggers_codec);
		num += TalentExtraDropIds_.CalculateSize(_repeated_TalentExtraDropIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattlePVEBattleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StartSeasonId != 0)
			{
				StartSeasonId = _1.StartSeasonId;
			}
			if (_1.StartStage != 0)
			{
				StartStage = _1.StartStage;
			}
			if (_1.LibraryId != 0)
			{
				LibraryId = _1.LibraryId;
			}
			if (_1.LevelGroupId != 0)
			{
				LevelGroupId = _1.LevelGroupId;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.HeroInfoId != 0)
			{
				HeroInfoId = _1.HeroInfoId;
			}
			ActorDetailInfos_.Add(_1.ActorDetailInfos_);
			EnvBufIds_.Add(_1.EnvBufIds_);
			TalentTriggers_.Add(_1.TalentTriggers_);
			TalentExtraDropIds_.Add(_1.TalentExtraDropIds_);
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
				StartSeasonId = _1.ReadInt32();
				break;
			case 16u:
				StartStage = _1.ReadInt32();
				break;
			case 24u:
				LibraryId = _1.ReadInt32();
				break;
			case 32u:
				LevelGroupId = _1.ReadInt32();
				break;
			case 40u:
				LevelId = _1.ReadInt32();
				break;
			case 48u:
				HeroInfoId = _1.ReadInt32();
				break;
			case 58u:
				ActorDetailInfos_.AddEntriesFrom(_1, _repeated_ActorDetailInfos_codec);
				break;
			case 64u:
			case 66u:
				EnvBufIds_.AddEntriesFrom(_1, _repeated_EnvBufIds_codec);
				break;
			case 72u:
			case 74u:
				TalentTriggers_.AddEntriesFrom(_1, _repeated_TalentTriggers_codec);
				break;
			case 80u:
			case 82u:
				TalentExtraDropIds_.AddEntriesFrom(_1, _repeated_TalentExtraDropIds_codec);
				break;
			}
		}
	}
}
