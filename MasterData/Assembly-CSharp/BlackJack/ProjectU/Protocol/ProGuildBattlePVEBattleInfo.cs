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
	public ProGuildBattlePVEBattleInfo(ProGuildBattlePVEBattleInfo p1)
		: this()
	{
		StartSeasonId_ = p1.StartSeasonId_;
		StartStage_ = p1.StartStage_;
		LibraryId_ = p1.LibraryId_;
		LevelGroupId_ = p1.LevelGroupId_;
		LevelId_ = p1.LevelId_;
		HeroInfoId_ = p1.HeroInfoId_;
		ActorDetailInfos_ = p1.ActorDetailInfos_.Clone();
		EnvBufIds_ = p1.EnvBufIds_.Clone();
		TalentTriggers_ = p1.TalentTriggers_.Clone();
		TalentExtraDropIds_ = p1.TalentExtraDropIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePVEBattleInfo Clone()
	{
		return new ProGuildBattlePVEBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattlePVEBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattlePVEBattleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StartSeasonId != p1.StartSeasonId)
		{
			return false;
		}
		if (StartStage != p1.StartStage)
		{
			return false;
		}
		if (LibraryId != p1.LibraryId)
		{
			return false;
		}
		if (LevelGroupId != p1.LevelGroupId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (HeroInfoId != p1.HeroInfoId)
		{
			return false;
		}
		if (!ActorDetailInfos_.Equals(p1.ActorDetailInfos_))
		{
			return false;
		}
		if (!EnvBufIds_.Equals(p1.EnvBufIds_))
		{
			return false;
		}
		if (!TalentTriggers_.Equals(p1.TalentTriggers_))
		{
			return false;
		}
		if (!TalentExtraDropIds_.Equals(p1.TalentExtraDropIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (StartSeasonId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StartSeasonId);
		}
		if (StartStage != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StartStage);
		}
		if (LibraryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LibraryId);
		}
		if (LevelGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelGroupId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LevelId);
		}
		if (HeroInfoId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(HeroInfoId);
		}
		ActorDetailInfos_.WriteTo(p1, _repeated_ActorDetailInfos_codec);
		EnvBufIds_.WriteTo(p1, _repeated_EnvBufIds_codec);
		TalentTriggers_.WriteTo(p1, _repeated_TalentTriggers_codec);
		TalentExtraDropIds_.WriteTo(p1, _repeated_TalentExtraDropIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProGuildBattlePVEBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.StartSeasonId != 0)
			{
				StartSeasonId = p1.StartSeasonId;
			}
			if (p1.StartStage != 0)
			{
				StartStage = p1.StartStage;
			}
			if (p1.LibraryId != 0)
			{
				LibraryId = p1.LibraryId;
			}
			if (p1.LevelGroupId != 0)
			{
				LevelGroupId = p1.LevelGroupId;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.HeroInfoId != 0)
			{
				HeroInfoId = p1.HeroInfoId;
			}
			ActorDetailInfos_.Add(p1.ActorDetailInfos_);
			EnvBufIds_.Add(p1.EnvBufIds_);
			TalentTriggers_.Add(p1.TalentTriggers_);
			TalentExtraDropIds_.Add(p1.TalentExtraDropIds_);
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
				StartSeasonId = p1.ReadInt32();
				break;
			case 16u:
				StartStage = p1.ReadInt32();
				break;
			case 24u:
				LibraryId = p1.ReadInt32();
				break;
			case 32u:
				LevelGroupId = p1.ReadInt32();
				break;
			case 40u:
				LevelId = p1.ReadInt32();
				break;
			case 48u:
				HeroInfoId = p1.ReadInt32();
				break;
			case 58u:
				ActorDetailInfos_.AddEntriesFrom(p1, _repeated_ActorDetailInfos_codec);
				break;
			case 64u:
			case 66u:
				EnvBufIds_.AddEntriesFrom(p1, _repeated_EnvBufIds_codec);
				break;
			case 72u:
			case 74u:
				TalentTriggers_.AddEntriesFrom(p1, _repeated_TalentTriggers_codec);
				break;
			case 80u:
			case 82u:
				TalentExtraDropIds_.AddEntriesFrom(p1, _repeated_TalentExtraDropIds_codec);
				break;
			}
		}
	}
}
