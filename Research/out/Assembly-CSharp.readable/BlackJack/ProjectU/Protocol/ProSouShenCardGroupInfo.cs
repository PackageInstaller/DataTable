using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenCardGroupInfo : IMessage<ProSouShenCardGroupInfo>, IMessage, IEquatable<ProSouShenCardGroupInfo>, IDeepCloneable<ProSouShenCardGroupInfo>
{
	private static readonly MessageParser<ProSouShenCardGroupInfo> _parser = new MessageParser<ProSouShenCardGroupInfo>(() => new ProSouShenCardGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	public const int GroupNameFieldNumber = 2;

	private string GroupName_ = "";

	public const int MonsterRefinerIdFieldNumber = 3;

	private int MonsterRefinerId_;

	public const int CharacterCardsFieldNumber = 4;

	private static readonly FieldCodec<ProSouShenCardGroupCharacterInfo> _repeated_CharacterCards_codec = FieldCodec.ForMessage(34u, ProSouShenCardGroupCharacterInfo.Parser);

	private readonly RepeatedField<ProSouShenCardGroupCharacterInfo> CharacterCards_ = new RepeatedField<ProSouShenCardGroupCharacterInfo>();

	public const int MonsterCardIdsFieldNumber = 5;

	private static readonly FieldCodec<ProDictionary> _repeated_MonsterCardIds_codec = FieldCodec.ForMessage(42u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> MonsterCardIds_ = new RepeatedField<ProDictionary>();

	public const int SpellCardIdsFieldNumber = 6;

	private static readonly FieldCodec<ProDictionary> _repeated_SpellCardIds_codec = FieldCodec.ForMessage(50u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> SpellCardIds_ = new RepeatedField<ProDictionary>();

	public const int SortIdFieldNumber = 7;

	private int SortId_;

	public const int IsFixedCardSequenceFieldNumber = 8;

	private bool IsFixedCardSequence_;

	public const int MonsterRefinerSkinIdFieldNumber = 9;

	private int MonsterRefinerSkinId_;

	public const int MonsterRefinerSkillIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_MonsterRefinerSkillIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> MonsterRefinerSkillIds_ = new RepeatedField<int>();

	public const int ReplaceMonsterRefinerIdFieldNumber = 11;

	private int ReplaceMonsterRefinerId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenCardGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(352);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GroupName
	{
		get
		{
			return GroupName_;
		}
		set
		{
			GroupName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerId
	{
		get
		{
			return MonsterRefinerId_;
		}
		set
		{
			MonsterRefinerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenCardGroupCharacterInfo> CharacterCards => CharacterCards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> MonsterCardIds => MonsterCardIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> SpellCardIds => SpellCardIds_;

	[DebuggerNonUserCode]
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFixedCardSequence
	{
		get
		{
			return IsFixedCardSequence_;
		}
		set
		{
			IsFixedCardSequence_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerSkinId
	{
		get
		{
			return MonsterRefinerSkinId_;
		}
		set
		{
			MonsterRefinerSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MonsterRefinerSkillIds => MonsterRefinerSkillIds_;

	[DebuggerNonUserCode]
	public int ReplaceMonsterRefinerId
	{
		get
		{
			return ReplaceMonsterRefinerId_;
		}
		set
		{
			ReplaceMonsterRefinerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupInfo(ProSouShenCardGroupInfo p1)
		: this()
	{
		GroupId_ = p1.GroupId_;
		GroupName_ = p1.GroupName_;
		MonsterRefinerId_ = p1.MonsterRefinerId_;
		CharacterCards_ = p1.CharacterCards_.Clone();
		MonsterCardIds_ = p1.MonsterCardIds_.Clone();
		SpellCardIds_ = p1.SpellCardIds_.Clone();
		SortId_ = p1.SortId_;
		IsFixedCardSequence_ = p1.IsFixedCardSequence_;
		MonsterRefinerSkinId_ = p1.MonsterRefinerSkinId_;
		MonsterRefinerSkillIds_ = p1.MonsterRefinerSkillIds_.Clone();
		ReplaceMonsterRefinerId_ = p1.ReplaceMonsterRefinerId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupInfo Clone()
	{
		return new ProSouShenCardGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenCardGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardGroupInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (GroupName != p1.GroupName)
		{
			return false;
		}
		if (MonsterRefinerId != p1.MonsterRefinerId)
		{
			return false;
		}
		if (!CharacterCards_.Equals(p1.CharacterCards_))
		{
			return false;
		}
		if (!MonsterCardIds_.Equals(p1.MonsterCardIds_))
		{
			return false;
		}
		if (!SpellCardIds_.Equals(p1.SpellCardIds_))
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (IsFixedCardSequence != p1.IsFixedCardSequence)
		{
			return false;
		}
		if (MonsterRefinerSkinId != p1.MonsterRefinerSkinId)
		{
			return false;
		}
		if (!MonsterRefinerSkillIds_.Equals(p1.MonsterRefinerSkillIds_))
		{
			return false;
		}
		if (ReplaceMonsterRefinerId != p1.ReplaceMonsterRefinerId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (GroupName.Length != 0)
		{
			num ^= GroupName.GetHashCode();
		}
		if (MonsterRefinerId != 0)
		{
			num ^= MonsterRefinerId.GetHashCode();
		}
		num ^= CharacterCards_.GetHashCode();
		num ^= MonsterCardIds_.GetHashCode();
		num ^= SpellCardIds_.GetHashCode();
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (IsFixedCardSequence)
		{
			num ^= IsFixedCardSequence.GetHashCode();
		}
		if (MonsterRefinerSkinId != 0)
		{
			num ^= MonsterRefinerSkinId.GetHashCode();
		}
		num ^= MonsterRefinerSkillIds_.GetHashCode();
		if (ReplaceMonsterRefinerId != 0)
		{
			num ^= ReplaceMonsterRefinerId.GetHashCode();
		}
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GroupId);
		}
		if (GroupName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(GroupName);
		}
		if (MonsterRefinerId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MonsterRefinerId);
		}
		CharacterCards_.WriteTo(p1, _repeated_CharacterCards_codec);
		MonsterCardIds_.WriteTo(p1, _repeated_MonsterCardIds_codec);
		SpellCardIds_.WriteTo(p1, _repeated_SpellCardIds_codec);
		if (SortId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SortId);
		}
		if (IsFixedCardSequence)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsFixedCardSequence);
		}
		if (MonsterRefinerSkinId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MonsterRefinerSkinId);
		}
		MonsterRefinerSkillIds_.WriteTo(p1, _repeated_MonsterRefinerSkillIds_codec);
		if (ReplaceMonsterRefinerId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ReplaceMonsterRefinerId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (GroupName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GroupName);
		}
		if (MonsterRefinerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerId);
		}
		num += CharacterCards_.CalculateSize(_repeated_CharacterCards_codec);
		num += MonsterCardIds_.CalculateSize(_repeated_MonsterCardIds_codec);
		num += SpellCardIds_.CalculateSize(_repeated_SpellCardIds_codec);
		if (SortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (IsFixedCardSequence)
		{
			num += 2;
		}
		if (MonsterRefinerSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerSkinId);
		}
		num += MonsterRefinerSkillIds_.CalculateSize(_repeated_MonsterRefinerSkillIds_codec);
		if (ReplaceMonsterRefinerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceMonsterRefinerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenCardGroupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.GroupName.Length != 0)
			{
				GroupName = p1.GroupName;
			}
			if (p1.MonsterRefinerId != 0)
			{
				MonsterRefinerId = p1.MonsterRefinerId;
			}
			CharacterCards_.Add(p1.CharacterCards_);
			MonsterCardIds_.Add(p1.MonsterCardIds_);
			SpellCardIds_.Add(p1.SpellCardIds_);
			if (p1.SortId != 0)
			{
				SortId = p1.SortId;
			}
			if (p1.IsFixedCardSequence)
			{
				IsFixedCardSequence = p1.IsFixedCardSequence;
			}
			if (p1.MonsterRefinerSkinId != 0)
			{
				MonsterRefinerSkinId = p1.MonsterRefinerSkinId;
			}
			MonsterRefinerSkillIds_.Add(p1.MonsterRefinerSkillIds_);
			if (p1.ReplaceMonsterRefinerId != 0)
			{
				ReplaceMonsterRefinerId = p1.ReplaceMonsterRefinerId;
			}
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
				GroupId = p1.ReadInt32();
				break;
			case 18u:
				GroupName = p1.ReadString();
				break;
			case 24u:
				MonsterRefinerId = p1.ReadInt32();
				break;
			case 34u:
				CharacterCards_.AddEntriesFrom(p1, _repeated_CharacterCards_codec);
				break;
			case 42u:
				MonsterCardIds_.AddEntriesFrom(p1, _repeated_MonsterCardIds_codec);
				break;
			case 50u:
				SpellCardIds_.AddEntriesFrom(p1, _repeated_SpellCardIds_codec);
				break;
			case 56u:
				SortId = p1.ReadInt32();
				break;
			case 64u:
				IsFixedCardSequence = p1.ReadBool();
				break;
			case 72u:
				MonsterRefinerSkinId = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				MonsterRefinerSkillIds_.AddEntriesFrom(p1, _repeated_MonsterRefinerSkillIds_codec);
				break;
			case 88u:
				ReplaceMonsterRefinerId = p1.ReadInt32();
				break;
			}
		}
	}
}
