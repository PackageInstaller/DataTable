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
	public ProSouShenCardGroupInfo(ProSouShenCardGroupInfo _1)
		: this()
	{
		GroupId_ = _1.GroupId_;
		GroupName_ = _1.GroupName_;
		MonsterRefinerId_ = _1.MonsterRefinerId_;
		CharacterCards_ = _1.CharacterCards_.Clone();
		MonsterCardIds_ = _1.MonsterCardIds_.Clone();
		SpellCardIds_ = _1.SpellCardIds_.Clone();
		SortId_ = _1.SortId_;
		IsFixedCardSequence_ = _1.IsFixedCardSequence_;
		MonsterRefinerSkinId_ = _1.MonsterRefinerSkinId_;
		MonsterRefinerSkillIds_ = _1.MonsterRefinerSkillIds_.Clone();
		ReplaceMonsterRefinerId_ = _1.ReplaceMonsterRefinerId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupInfo Clone()
	{
		return new ProSouShenCardGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenCardGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (GroupName != _1.GroupName)
		{
			return false;
		}
		if (MonsterRefinerId != _1.MonsterRefinerId)
		{
			return false;
		}
		if (!CharacterCards_.Equals(_1.CharacterCards_))
		{
			return false;
		}
		if (!MonsterCardIds_.Equals(_1.MonsterCardIds_))
		{
			return false;
		}
		if (!SpellCardIds_.Equals(_1.SpellCardIds_))
		{
			return false;
		}
		if (SortId != _1.SortId)
		{
			return false;
		}
		if (IsFixedCardSequence != _1.IsFixedCardSequence)
		{
			return false;
		}
		if (MonsterRefinerSkinId != _1.MonsterRefinerSkinId)
		{
			return false;
		}
		if (!MonsterRefinerSkillIds_.Equals(_1.MonsterRefinerSkillIds_))
		{
			return false;
		}
		if (ReplaceMonsterRefinerId != _1.ReplaceMonsterRefinerId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GroupId);
		}
		if (GroupName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(GroupName);
		}
		if (MonsterRefinerId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MonsterRefinerId);
		}
		CharacterCards_.WriteTo(_1, _repeated_CharacterCards_codec);
		MonsterCardIds_.WriteTo(_1, _repeated_MonsterCardIds_codec);
		SpellCardIds_.WriteTo(_1, _repeated_SpellCardIds_codec);
		if (SortId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SortId);
		}
		if (IsFixedCardSequence)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsFixedCardSequence);
		}
		if (MonsterRefinerSkinId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MonsterRefinerSkinId);
		}
		MonsterRefinerSkillIds_.WriteTo(_1, _repeated_MonsterRefinerSkillIds_codec);
		if (ReplaceMonsterRefinerId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(ReplaceMonsterRefinerId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProSouShenCardGroupInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.GroupName.Length != 0)
			{
				GroupName = _1.GroupName;
			}
			if (_1.MonsterRefinerId != 0)
			{
				MonsterRefinerId = _1.MonsterRefinerId;
			}
			CharacterCards_.Add(_1.CharacterCards_);
			MonsterCardIds_.Add(_1.MonsterCardIds_);
			SpellCardIds_.Add(_1.SpellCardIds_);
			if (_1.SortId != 0)
			{
				SortId = _1.SortId;
			}
			if (_1.IsFixedCardSequence)
			{
				IsFixedCardSequence = _1.IsFixedCardSequence;
			}
			if (_1.MonsterRefinerSkinId != 0)
			{
				MonsterRefinerSkinId = _1.MonsterRefinerSkinId;
			}
			MonsterRefinerSkillIds_.Add(_1.MonsterRefinerSkillIds_);
			if (_1.ReplaceMonsterRefinerId != 0)
			{
				ReplaceMonsterRefinerId = _1.ReplaceMonsterRefinerId;
			}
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
				GroupId = _1.ReadInt32();
				break;
			case 18u:
				GroupName = _1.ReadString();
				break;
			case 24u:
				MonsterRefinerId = _1.ReadInt32();
				break;
			case 34u:
				CharacterCards_.AddEntriesFrom(_1, _repeated_CharacterCards_codec);
				break;
			case 42u:
				MonsterCardIds_.AddEntriesFrom(_1, _repeated_MonsterCardIds_codec);
				break;
			case 50u:
				SpellCardIds_.AddEntriesFrom(_1, _repeated_SpellCardIds_codec);
				break;
			case 56u:
				SortId = _1.ReadInt32();
				break;
			case 64u:
				IsFixedCardSequence = _1.ReadBool();
				break;
			case 72u:
				MonsterRefinerSkinId = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				MonsterRefinerSkillIds_.AddEntriesFrom(_1, _repeated_MonsterRefinerSkillIds_codec);
				break;
			case 88u:
				ReplaceMonsterRefinerId = _1.ReadInt32();
				break;
			}
		}
	}
}
