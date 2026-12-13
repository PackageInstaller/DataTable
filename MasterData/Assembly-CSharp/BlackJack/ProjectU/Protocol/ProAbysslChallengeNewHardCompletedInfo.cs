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
	public ProAbysslChallengeNewHardCompletedInfo(ProAbysslChallengeNewHardCompletedInfo _1)
		: this()
	{
		CharSimpleInfos_ = _1.CharSimpleInfos_.Clone();
		Round_ = _1.Round_;
		ReInforceSkills_ = _1.ReInforceSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeNewHardCompletedInfo Clone()
	{
		return new ProAbysslChallengeNewHardCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbysslChallengeNewHardCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeNewHardCompletedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharSimpleInfos_.Equals(_1.CharSimpleInfos_))
		{
			return false;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (!ReInforceSkills_.Equals(_1.ReInforceSkills_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		CharSimpleInfos_.WriteTo(_1, _repeated_CharSimpleInfos_codec);
		if (Round != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Round);
		}
		ReInforceSkills_.WriteTo(_1, _repeated_ReInforceSkills_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProAbysslChallengeNewHardCompletedInfo _1)
	{
		if (_1 != null)
		{
			CharSimpleInfos_.Add(_1.CharSimpleInfos_);
			if (_1.Round != 0)
			{
				Round = _1.Round;
			}
			ReInforceSkills_.Add(_1.ReInforceSkills_);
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
			case 10u:
				CharSimpleInfos_.AddEntriesFrom(_1, _repeated_CharSimpleInfos_codec);
				break;
			case 16u:
				Round = _1.ReadInt32();
				break;
			case 26u:
				ReInforceSkills_.AddEntriesFrom(_1, _repeated_ReInforceSkills_codec);
				break;
			}
		}
	}
}
