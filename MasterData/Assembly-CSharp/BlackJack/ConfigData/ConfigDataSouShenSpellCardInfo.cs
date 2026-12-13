using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenSpellCardInfo : IMessage<ConfigDataSouShenSpellCardInfo>, IMessage, IEquatable<ConfigDataSouShenSpellCardInfo>, IDeepCloneable<ConfigDataSouShenSpellCardInfo>
{
	private static readonly MessageParser<ConfigDataSouShenSpellCardInfo> _parser = new MessageParser<ConfigDataSouShenSpellCardInfo>(() => new ConfigDataSouShenSpellCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardEffectsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CardEffects_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CardEffects_ = CommonFields.DefaultInts;

	public const int HandBufsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_HandBufs_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> HandBufs_ = CommonFields.DefaultInts;

	public const int UseCardSelectCondFieldNumber = 5;

	private bool UseCardSelectCond_;

	public const int GridSelectCondsFieldNumber = 6;

	private static readonly FieldCodec<SouShenCardSelectGridType> _repeated_GridSelectConds_codec = FieldCodec.ForEnum(50u, (SouShenCardSelectGridType result) => (int)result, (int result) => (SouShenCardSelectGridType)result);

	private RepeatedField<SouShenCardSelectGridType> GridSelectConds_ = CommonFields.DefaultSouShenCardSelectGridTypes;

	public const int SelectTargetCondsFieldNumber = 7;

	private static readonly FieldCodec<SpellCardSelectTargetCondInfo> _repeated_SelectTargetConds_codec = FieldCodec.ForMessage(58u, SpellCardSelectTargetCondInfo.Parser);

	private RepeatedField<SpellCardSelectTargetCondInfo> SelectTargetConds_ = CommonFields.DefaultSpellCardSelectTargetCondInfos;

	public const int InitTagFieldNumber = 8;

	private SouShenTag InitTag_;

	public const int EffectTypeNameStrKeyFieldNumber = 9;

	private string EffectTypeNameStrKey_ = "";

	public const int EffectNameStrKeyFieldNumber = 10;

	private string EffectNameStrKey_ = "";

	public const int EffectDescStrKeyFieldNumber = 11;

	private string EffectDescStrKey_ = "";

	public const int RangeDescStrKeyFieldNumber = 12;

	private string RangeDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenSpellCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenSpellCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CardEffects => CardEffects_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HandBufs => HandBufs_;

	[DebuggerNonUserCode]
	public bool UseCardSelectCond
	{
		get
		{
			return UseCardSelectCond_;
		}
		set
		{
			UseCardSelectCond_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SouShenCardSelectGridType> GridSelectConds => GridSelectConds_;

	[DebuggerNonUserCode]
	public RepeatedField<SpellCardSelectTargetCondInfo> SelectTargetConds => SelectTargetConds_;

	[DebuggerNonUserCode]
	public SouShenTag InitTag
	{
		get
		{
			return InitTag_;
		}
		set
		{
			InitTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EffectTypeNameStrKey
	{
		get
		{
			return EffectTypeNameStrKey_;
		}
		set
		{
			EffectTypeNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectTypeName => ConfigDataUtils._0024kGb(EffectTypeNameStrKey);

	[DebuggerNonUserCode]
	public string EffectNameStrKey
	{
		get
		{
			return EffectNameStrKey_;
		}
		set
		{
			EffectNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectName => ConfigDataUtils._0024kGb(EffectNameStrKey);

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024kGb(EffectDescStrKey);

	[DebuggerNonUserCode]
	public string RangeDescStrKey
	{
		get
		{
			return RangeDescStrKey_;
		}
		set
		{
			RangeDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RangeDesc => ConfigDataUtils._0024kGb(RangeDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenSpellCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSpellCardInfo(ConfigDataSouShenSpellCardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardEffects_ = _1.CardEffects_.Clone();
		HandBufs_ = _1.HandBufs_.Clone();
		UseCardSelectCond_ = _1.UseCardSelectCond_;
		GridSelectConds_ = _1.GridSelectConds_.Clone();
		SelectTargetConds_ = _1.SelectTargetConds_.Clone();
		InitTag_ = _1.InitTag_;
		EffectTypeNameStrKey_ = _1.EffectTypeNameStrKey_;
		EffectNameStrKey_ = _1.EffectNameStrKey_;
		EffectDescStrKey_ = _1.EffectDescStrKey_;
		RangeDescStrKey_ = _1.RangeDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSpellCardInfo Clone()
	{
		return new ConfigDataSouShenSpellCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenSpellCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenSpellCardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!CardEffects_.Equals(_1.CardEffects_))
		{
			return false;
		}
		if (!HandBufs_.Equals(_1.HandBufs_))
		{
			return false;
		}
		if (UseCardSelectCond != _1.UseCardSelectCond)
		{
			return false;
		}
		if (!GridSelectConds_.Equals(_1.GridSelectConds_))
		{
			return false;
		}
		if (!SelectTargetConds_.Equals(_1.SelectTargetConds_))
		{
			return false;
		}
		if (InitTag != _1.InitTag)
		{
			return false;
		}
		if (EffectTypeNameStrKey != _1.EffectTypeNameStrKey)
		{
			return false;
		}
		if (EffectNameStrKey != _1.EffectNameStrKey)
		{
			return false;
		}
		if (EffectDescStrKey != _1.EffectDescStrKey)
		{
			return false;
		}
		if (RangeDescStrKey != _1.RangeDescStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= CardEffects_.GetHashCode();
		num ^= HandBufs_.GetHashCode();
		if (UseCardSelectCond)
		{
			num ^= UseCardSelectCond.GetHashCode();
		}
		num ^= GridSelectConds_.GetHashCode();
		num ^= SelectTargetConds_.GetHashCode();
		if (InitTag != SouShenTag.SouShenTag_None)
		{
			num ^= InitTag.GetHashCode();
		}
		if (EffectTypeNameStrKey.Length != 0)
		{
			num ^= EffectTypeNameStrKey.GetHashCode();
		}
		if (EffectNameStrKey.Length != 0)
		{
			num ^= EffectNameStrKey.GetHashCode();
		}
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
		}
		if (RangeDescStrKey.Length != 0)
		{
			num ^= RangeDescStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		CardEffects_.WriteTo(_1, _repeated_CardEffects_codec);
		HandBufs_.WriteTo(_1, _repeated_HandBufs_codec);
		if (UseCardSelectCond)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(UseCardSelectCond);
		}
		GridSelectConds_.WriteTo(_1, _repeated_GridSelectConds_codec);
		SelectTargetConds_.WriteTo(_1, _repeated_SelectTargetConds_codec);
		if (InitTag != SouShenTag.SouShenTag_None)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)InitTag);
		}
		if (EffectTypeNameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(EffectTypeNameStrKey);
		}
		if (EffectNameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(EffectNameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(EffectDescStrKey);
		}
		if (RangeDescStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(RangeDescStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += CardEffects_.CalculateSize(_repeated_CardEffects_codec);
		num += HandBufs_.CalculateSize(_repeated_HandBufs_codec);
		if (UseCardSelectCond)
		{
			num += 2;
		}
		num += GridSelectConds_.CalculateSize(_repeated_GridSelectConds_codec);
		num += SelectTargetConds_.CalculateSize(_repeated_SelectTargetConds_codec);
		if (InitTag != SouShenTag.SouShenTag_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InitTag);
		}
		if (EffectTypeNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectTypeNameStrKey);
		}
		if (EffectNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectNameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (RangeDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RangeDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenSpellCardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CardEffects_ == CommonFields.DefaultInts)
		{
			CardEffects_ = CommonFields.TempInts;
			CardEffects_.Add(_1.CardEffects_);
			if (CardEffects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardEffects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardEffects_.Add(_1.CardEffects_);
		}
		if (HandBufs_ == CommonFields.DefaultInts)
		{
			HandBufs_ = CommonFields.TempInts;
			HandBufs_.Add(_1.HandBufs_);
			if (HandBufs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HandBufs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HandBufs_.Add(_1.HandBufs_);
		}
		if (_1.UseCardSelectCond)
		{
			UseCardSelectCond = _1.UseCardSelectCond;
		}
		if (GridSelectConds_ == CommonFields.DefaultSouShenCardSelectGridTypes)
		{
			GridSelectConds_ = CommonFields.TempSouShenCardSelectGridTypes;
			GridSelectConds_.Add(_1.GridSelectConds_);
			if (GridSelectConds_.Count != 0)
			{
				CommonFields.TempSouShenCardSelectGridTypes = new RepeatedField<SouShenCardSelectGridType>();
			}
			else
			{
				GridSelectConds_ = CommonFields.DefaultSouShenCardSelectGridTypes;
			}
		}
		else
		{
			GridSelectConds_.Add(_1.GridSelectConds_);
		}
		if (SelectTargetConds_ == CommonFields.DefaultSpellCardSelectTargetCondInfos)
		{
			SelectTargetConds_ = CommonFields.TempSpellCardSelectTargetCondInfos;
			SelectTargetConds_.Add(_1.SelectTargetConds_);
			if (SelectTargetConds_.Count != 0)
			{
				CommonFields.TempSpellCardSelectTargetCondInfos = new RepeatedField<SpellCardSelectTargetCondInfo>();
			}
			else
			{
				SelectTargetConds_ = CommonFields.DefaultSpellCardSelectTargetCondInfos;
			}
		}
		else
		{
			SelectTargetConds_.Add(_1.SelectTargetConds_);
		}
		if (_1.InitTag != SouShenTag.SouShenTag_None)
		{
			InitTag = _1.InitTag;
		}
		if (_1.EffectTypeNameStrKey.Length != 0)
		{
			EffectTypeNameStrKey = _1.EffectTypeNameStrKey;
		}
		if (_1.EffectNameStrKey.Length != 0)
		{
			EffectNameStrKey = _1.EffectNameStrKey;
		}
		if (_1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = _1.EffectDescStrKey;
		}
		if (_1.RangeDescStrKey.Length != 0)
		{
			RangeDescStrKey = _1.RangeDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (CardEffects_ == CommonFields.DefaultInts)
				{
					CardEffects_ = CommonFields.TempInts;
					CardEffects_.AddEntriesFrom(_1, _repeated_CardEffects_codec);
					if (CardEffects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardEffects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardEffects_.AddEntriesFrom(_1, _repeated_CardEffects_codec);
				}
				break;
			case 32u:
			case 34u:
				if (HandBufs_ == CommonFields.DefaultInts)
				{
					HandBufs_ = CommonFields.TempInts;
					HandBufs_.AddEntriesFrom(_1, _repeated_HandBufs_codec);
					if (HandBufs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HandBufs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HandBufs_.AddEntriesFrom(_1, _repeated_HandBufs_codec);
				}
				break;
			case 40u:
				UseCardSelectCond = _1.ReadBool();
				break;
			case 48u:
			case 50u:
				if (GridSelectConds_ == CommonFields.DefaultSouShenCardSelectGridTypes)
				{
					GridSelectConds_ = CommonFields.TempSouShenCardSelectGridTypes;
					GridSelectConds_.AddEntriesFrom(_1, _repeated_GridSelectConds_codec);
					if (GridSelectConds_.Count != 0)
					{
						CommonFields.TempSouShenCardSelectGridTypes = new RepeatedField<SouShenCardSelectGridType>();
					}
					else
					{
						GridSelectConds_ = CommonFields.DefaultSouShenCardSelectGridTypes;
					}
				}
				else
				{
					GridSelectConds_.AddEntriesFrom(_1, _repeated_GridSelectConds_codec);
				}
				break;
			case 58u:
				if (SelectTargetConds_ == CommonFields.DefaultSpellCardSelectTargetCondInfos)
				{
					SelectTargetConds_ = CommonFields.TempSpellCardSelectTargetCondInfos;
					SelectTargetConds_.AddEntriesFrom(_1, _repeated_SelectTargetConds_codec);
					if (SelectTargetConds_.Count != 0)
					{
						CommonFields.TempSpellCardSelectTargetCondInfos = new RepeatedField<SpellCardSelectTargetCondInfo>();
					}
					else
					{
						SelectTargetConds_ = CommonFields.DefaultSpellCardSelectTargetCondInfos;
					}
				}
				else
				{
					SelectTargetConds_.AddEntriesFrom(_1, _repeated_SelectTargetConds_codec);
				}
				break;
			case 64u:
				InitTag_ = (SouShenTag)_1.ReadEnum();
				break;
			case 74u:
				EffectTypeNameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				EffectNameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				EffectDescStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				RangeDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
