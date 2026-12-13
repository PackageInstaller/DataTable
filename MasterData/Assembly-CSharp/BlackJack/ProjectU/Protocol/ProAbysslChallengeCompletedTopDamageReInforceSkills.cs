using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbysslChallengeCompletedTopDamageReInforceSkills : IMessage<ProAbysslChallengeCompletedTopDamageReInforceSkills>, IMessage, IEquatable<ProAbysslChallengeCompletedTopDamageReInforceSkills>, IDeepCloneable<ProAbysslChallengeCompletedTopDamageReInforceSkills>
{
	private static readonly MessageParser<ProAbysslChallengeCompletedTopDamageReInforceSkills> _parser = new MessageParser<ProAbysslChallengeCompletedTopDamageReInforceSkills>(() => new ProAbysslChallengeCompletedTopDamageReInforceSkills());

	private UnknownFieldSet _unknownFields;

	public const int RankIndexFieldNumber = 1;

	private int RankIndex_;

	public const int ReInforceSkillsFieldNumber = 2;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceSkills_codec = FieldCodec.ForMessage(18u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceSkills_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<ProAbysslChallengeCompletedTopDamageReInforceSkills> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(308);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ProAbysslChallengeCompletedTopDamageReInforceSkills()
	{
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeCompletedTopDamageReInforceSkills(ProAbysslChallengeCompletedTopDamageReInforceSkills _1)
		: this()
	{
		RankIndex_ = _1.RankIndex_;
		ReInforceSkills_ = _1.ReInforceSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeCompletedTopDamageReInforceSkills Clone()
	{
		return new ProAbysslChallengeCompletedTopDamageReInforceSkills(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbysslChallengeCompletedTopDamageReInforceSkills);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeCompletedTopDamageReInforceSkills _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RankIndex != _1.RankIndex)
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
		if (RankIndex != 0)
		{
			num ^= RankIndex.GetHashCode();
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
		if (RankIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RankIndex);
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
		if (RankIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankIndex);
		}
		num += ReInforceSkills_.CalculateSize(_repeated_ReInforceSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbysslChallengeCompletedTopDamageReInforceSkills _1)
	{
		if (_1 != null)
		{
			if (_1.RankIndex != 0)
			{
				RankIndex = _1.RankIndex;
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
			case 8u:
				RankIndex = _1.ReadInt32();
				break;
			case 18u:
				ReInforceSkills_.AddEntriesFrom(_1, _repeated_ReInforceSkills_codec);
				break;
			}
		}
	}
}
