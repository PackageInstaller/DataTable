using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbysslChallengeNewHardCompletedInfo : IMessage<ProAbysslChallengeNewHardCompletedInfo>, IMessage, IEquatable<ProAbysslChallengeNewHardCompletedInfo>, IDeepCloneable<ProAbysslChallengeNewHardCompletedInfo>
{
	private static readonly MessageParser<ProAbysslChallengeNewHardCompletedInfo> _parser = new MessageParser<ProAbysslChallengeNewHardCompletedInfo>(() => new ProAbysslChallengeNewHardCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharSimpleInfosFieldNumber = 1;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CharSimpleInfos_codec = FieldCodec.ForMessage(10u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CharSimpleInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int RoundFieldNumber = 2;

	private int Round_;

	public const int ReInforceSkillsFieldNumber = 3;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceSkills_codec = FieldCodec.ForMessage(26u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceSkills_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<ProAbysslChallengeNewHardCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(314);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CharSimpleInfos => CharSimpleInfos_;

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceSkills => ReInforceSkills_;

	[DebuggerNonUserCode]
	public ProAbysslChallengeNewHardCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeNewHardCompletedInfo(ProAbysslChallengeNewHardCompletedInfo p1)
		: this()
	{
		CharSimpleInfos_ = p1.CharSimpleInfos_.Clone();
		Round_ = p1.Round_;
		ReInforceSkills_ = p1.ReInforceSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeNewHardCompletedInfo Clone()
	{
		return new ProAbysslChallengeNewHardCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAbysslChallengeNewHardCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeNewHardCompletedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharSimpleInfos_.Equals(p1.CharSimpleInfos_))
		{
			return false;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (!ReInforceSkills_.Equals(p1.ReInforceSkills_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharSimpleInfos_.GetHashCode();
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		num ^= ReInforceSkills_.GetHashCode();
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
		CharSimpleInfos_.WriteTo(p1, _repeated_CharSimpleInfos_codec);
		if (Round != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Round);
		}
		ReInforceSkills_.WriteTo(p1, _repeated_ReInforceSkills_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CharSimpleInfos_.CalculateSize(_repeated_CharSimpleInfos_codec);
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		num += ReInforceSkills_.CalculateSize(_repeated_ReInforceSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbysslChallengeNewHardCompletedInfo p1)
	{
		if (p1 != null)
		{
			CharSimpleInfos_.Add(p1.CharSimpleInfos_);
			if (p1.Round != 0)
			{
				Round = p1.Round;
			}
			ReInforceSkills_.Add(p1.ReInforceSkills_);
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
			case 10u:
				CharSimpleInfos_.AddEntriesFrom(p1, _repeated_CharSimpleInfos_codec);
				break;
			case 16u:
				Round = p1.ReadInt32();
				break;
			case 26u:
				ReInforceSkills_.AddEntriesFrom(p1, _repeated_ReInforceSkills_codec);
				break;
			}
		}
	}
}
