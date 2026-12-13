using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterDataSectionNtf : IMessage<CharacterDataSectionNtf>, IMessage, IEquatable<CharacterDataSectionNtf>, IDeepCloneable<CharacterDataSectionNtf>
{
	private static readonly MessageParser<CharacterDataSectionNtf> _parser = new MessageParser<CharacterDataSectionNtf>(() => new CharacterDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CharacterInfoListFieldNumber = 2;

	private static readonly FieldCodec<ProCharacterInfo> _repeated_CharacterInfoList_codec = FieldCodec.ForMessage(18u, ProCharacterInfo.Parser);

	private readonly RepeatedField<ProCharacterInfo> CharacterInfoList_ = new RepeatedField<ProCharacterInfo>();

	public const int TotalBattlePowerFieldNumber = 4;

	private int TotalBattlePower_;

	public const int TopHeroBattlePowerFieldNumber = 5;

	private int TopHeroBattlePower_;

	public const int HXSkinsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_HXSkins_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> HXSkins_ = new RepeatedField<int>();

	public const int CollectionsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Collections_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> Collections_ = new RepeatedField<int>();

	public const int ExclusiveMaterialExchangeInfoFieldNumber = 9;

	private static readonly FieldCodec<ProCharacterExclusiveMaterialExchangeInfo> _repeated_ExclusiveMaterialExchangeInfo_codec = FieldCodec.ForMessage(74u, ProCharacterExclusiveMaterialExchangeInfo.Parser);

	private readonly RepeatedField<ProCharacterExclusiveMaterialExchangeInfo> ExclusiveMaterialExchangeInfo_ = new RepeatedField<ProCharacterExclusiveMaterialExchangeInfo>();

	public const int KillEffectInfoListFieldNumber = 10;

	private static readonly FieldCodec<ProKillEffectInfo> _repeated_KillEffectInfoList_codec = FieldCodec.ForMessage(82u, ProKillEffectInfo.Parser);

	private readonly RepeatedField<ProKillEffectInfo> KillEffectInfoList_ = new RepeatedField<ProKillEffectInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CharacterDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterInfo> CharacterInfoList => CharacterInfoList_;

	[DebuggerNonUserCode]
	public int TotalBattlePower
	{
		get
		{
			return TotalBattlePower_;
		}
		set
		{
			TotalBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TopHeroBattlePower
	{
		get
		{
			return TopHeroBattlePower_;
		}
		set
		{
			TopHeroBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HXSkins => HXSkins_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Collections => Collections_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharacterExclusiveMaterialExchangeInfo> ExclusiveMaterialExchangeInfo => ExclusiveMaterialExchangeInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<ProKillEffectInfo> KillEffectInfoList => KillEffectInfoList_;

	[DebuggerNonUserCode]
	public CharacterDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CharacterDataSectionNtf(CharacterDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		CharacterInfoList_ = _1.CharacterInfoList_.Clone();
		TotalBattlePower_ = _1.TotalBattlePower_;
		TopHeroBattlePower_ = _1.TopHeroBattlePower_;
		HXSkins_ = _1.HXSkins_.Clone();
		Collections_ = _1.Collections_.Clone();
		ExclusiveMaterialExchangeInfo_ = _1.ExclusiveMaterialExchangeInfo_.Clone();
		KillEffectInfoList_ = _1.KillEffectInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterDataSectionNtf Clone()
	{
		return new CharacterDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!CharacterInfoList_.Equals(_1.CharacterInfoList_))
		{
			return false;
		}
		if (TotalBattlePower != _1.TotalBattlePower)
		{
			return false;
		}
		if (TopHeroBattlePower != _1.TopHeroBattlePower)
		{
			return false;
		}
		if (!HXSkins_.Equals(_1.HXSkins_))
		{
			return false;
		}
		if (!Collections_.Equals(_1.Collections_))
		{
			return false;
		}
		if (!ExclusiveMaterialExchangeInfo_.Equals(_1.ExclusiveMaterialExchangeInfo_))
		{
			return false;
		}
		if (!KillEffectInfoList_.Equals(_1.KillEffectInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= CharacterInfoList_.GetHashCode();
		if (TotalBattlePower != 0)
		{
			num ^= TotalBattlePower.GetHashCode();
		}
		if (TopHeroBattlePower != 0)
		{
			num ^= TopHeroBattlePower.GetHashCode();
		}
		num ^= HXSkins_.GetHashCode();
		num ^= Collections_.GetHashCode();
		num ^= ExclusiveMaterialExchangeInfo_.GetHashCode();
		num ^= KillEffectInfoList_.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		CharacterInfoList_.WriteTo(_1, _repeated_CharacterInfoList_codec);
		if (TotalBattlePower != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalBattlePower);
		}
		if (TopHeroBattlePower != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TopHeroBattlePower);
		}
		HXSkins_.WriteTo(_1, _repeated_HXSkins_codec);
		Collections_.WriteTo(_1, _repeated_Collections_codec);
		ExclusiveMaterialExchangeInfo_.WriteTo(_1, _repeated_ExclusiveMaterialExchangeInfo_codec);
		KillEffectInfoList_.WriteTo(_1, _repeated_KillEffectInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += CharacterInfoList_.CalculateSize(_repeated_CharacterInfoList_codec);
		if (TotalBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBattlePower);
		}
		if (TopHeroBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopHeroBattlePower);
		}
		num += HXSkins_.CalculateSize(_repeated_HXSkins_codec);
		num += Collections_.CalculateSize(_repeated_Collections_codec);
		num += ExclusiveMaterialExchangeInfo_.CalculateSize(_repeated_ExclusiveMaterialExchangeInfo_codec);
		num += KillEffectInfoList_.CalculateSize(_repeated_KillEffectInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			CharacterInfoList_.Add(_1.CharacterInfoList_);
			if (_1.TotalBattlePower != 0)
			{
				TotalBattlePower = _1.TotalBattlePower;
			}
			if (_1.TopHeroBattlePower != 0)
			{
				TopHeroBattlePower = _1.TopHeroBattlePower;
			}
			HXSkins_.Add(_1.HXSkins_);
			Collections_.Add(_1.Collections_);
			ExclusiveMaterialExchangeInfo_.Add(_1.ExclusiveMaterialExchangeInfo_);
			KillEffectInfoList_.Add(_1.KillEffectInfoList_);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				CharacterInfoList_.AddEntriesFrom(_1, _repeated_CharacterInfoList_codec);
				break;
			case 32u:
				TotalBattlePower = _1.ReadInt32();
				break;
			case 40u:
				TopHeroBattlePower = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				HXSkins_.AddEntriesFrom(_1, _repeated_HXSkins_codec);
				break;
			case 56u:
			case 58u:
				Collections_.AddEntriesFrom(_1, _repeated_Collections_codec);
				break;
			case 74u:
				ExclusiveMaterialExchangeInfo_.AddEntriesFrom(_1, _repeated_ExclusiveMaterialExchangeInfo_codec);
				break;
			case 82u:
				KillEffectInfoList_.AddEntriesFrom(_1, _repeated_KillEffectInfoList_codec);
				break;
			}
		}
	}
}
