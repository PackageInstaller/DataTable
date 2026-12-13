using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenCardGroupExportInfo : IMessage<ProSouShenCardGroupExportInfo>, IMessage, IEquatable<ProSouShenCardGroupExportInfo>, IDeepCloneable<ProSouShenCardGroupExportInfo>
{
	private static readonly MessageParser<ProSouShenCardGroupExportInfo> _parser = new MessageParser<ProSouShenCardGroupExportInfo>(() => new ProSouShenCardGroupExportInfo());

	private UnknownFieldSet _unknownFields;

	public const int MonsterRefinerIdFieldNumber = 1;

	private int MonsterRefinerId_;

	public const int CharacterCardsFieldNumber = 2;

	private static readonly FieldCodec<ProSouShenCardGroupCharacterInfo> _repeated_CharacterCards_codec = FieldCodec.ForMessage(18u, ProSouShenCardGroupCharacterInfo.Parser);

	private readonly RepeatedField<ProSouShenCardGroupCharacterInfo> CharacterCards_ = new RepeatedField<ProSouShenCardGroupCharacterInfo>();

	public const int MonsterCardIdsFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_MonsterCardIds_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> MonsterCardIds_ = new RepeatedField<ProDictionary>();

	public const int SpellCardIdsFieldNumber = 4;

	private static readonly FieldCodec<ProDictionary> _repeated_SpellCardIds_codec = FieldCodec.ForMessage(34u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> SpellCardIds_ = new RepeatedField<ProDictionary>();

	public const int MonsterRefinerSkillIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MonsterRefinerSkillIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> MonsterRefinerSkillIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenCardGroupExportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<int> MonsterRefinerSkillIds => MonsterRefinerSkillIds_;

	[DebuggerNonUserCode]
	public ProSouShenCardGroupExportInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupExportInfo(ProSouShenCardGroupExportInfo _1)
		: this()
	{
		MonsterRefinerId_ = _1.MonsterRefinerId_;
		CharacterCards_ = _1.CharacterCards_.Clone();
		MonsterCardIds_ = _1.MonsterCardIds_.Clone();
		SpellCardIds_ = _1.SpellCardIds_.Clone();
		MonsterRefinerSkillIds_ = _1.MonsterRefinerSkillIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupExportInfo Clone()
	{
		return new ProSouShenCardGroupExportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenCardGroupExportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardGroupExportInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (!MonsterRefinerSkillIds_.Equals(_1.MonsterRefinerSkillIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MonsterRefinerId != 0)
		{
			num ^= MonsterRefinerId.GetHashCode();
		}
		num ^= CharacterCards_.GetHashCode();
		num ^= MonsterCardIds_.GetHashCode();
		num ^= SpellCardIds_.GetHashCode();
		num ^= MonsterRefinerSkillIds_.GetHashCode();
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
		if (MonsterRefinerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MonsterRefinerId);
		}
		CharacterCards_.WriteTo(_1, _repeated_CharacterCards_codec);
		MonsterCardIds_.WriteTo(_1, _repeated_MonsterCardIds_codec);
		SpellCardIds_.WriteTo(_1, _repeated_SpellCardIds_codec);
		MonsterRefinerSkillIds_.WriteTo(_1, _repeated_MonsterRefinerSkillIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MonsterRefinerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerId);
		}
		num += CharacterCards_.CalculateSize(_repeated_CharacterCards_codec);
		num += MonsterCardIds_.CalculateSize(_repeated_MonsterCardIds_codec);
		num += SpellCardIds_.CalculateSize(_repeated_SpellCardIds_codec);
		num += MonsterRefinerSkillIds_.CalculateSize(_repeated_MonsterRefinerSkillIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenCardGroupExportInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MonsterRefinerId != 0)
			{
				MonsterRefinerId = _1.MonsterRefinerId;
			}
			CharacterCards_.Add(_1.CharacterCards_);
			MonsterCardIds_.Add(_1.MonsterCardIds_);
			SpellCardIds_.Add(_1.SpellCardIds_);
			MonsterRefinerSkillIds_.Add(_1.MonsterRefinerSkillIds_);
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
				MonsterRefinerId = _1.ReadInt32();
				break;
			case 18u:
				CharacterCards_.AddEntriesFrom(_1, _repeated_CharacterCards_codec);
				break;
			case 26u:
				MonsterCardIds_.AddEntriesFrom(_1, _repeated_MonsterCardIds_codec);
				break;
			case 34u:
				SpellCardIds_.AddEntriesFrom(_1, _repeated_SpellCardIds_codec);
				break;
			case 40u:
			case 42u:
				MonsterRefinerSkillIds_.AddEntriesFrom(_1, _repeated_MonsterRefinerSkillIds_codec);
				break;
			}
		}
	}
}
