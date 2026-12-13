using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillRangeInfo : IMessage<ConfigDataSkillRangeInfo>, IMessage, IEquatable<ConfigDataSkillRangeInfo>, IDeepCloneable<ConfigDataSkillRangeInfo>
{
	private static readonly MessageParser<ConfigDataSkillRangeInfo> _parser = new MessageParser<ConfigDataSkillRangeInfo>(() => new ConfigDataSkillRangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SrcSkillFromTypeFieldNumber = 3;

	private SkillFormType SrcSkillFromType_;

	public const int MaxSelectRangeFieldNumber = 4;

	private int MaxSelectRange_;

	public const int SkillFormTypeTransformByAdditionalSkillSelectRangeFieldNumber = 5;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec = FieldCodec.ForEnum(42u, (SkillFormType result) => (int)result, (int result) => (SkillFormType)result);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByAdditionalSkillEffectRangeFieldNumber = 6;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec = FieldCodec.ForEnum(50u, (SkillFormType result) => (int)result, (int result) => (SkillFormType)result);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByAdditionalCommonSkillSelectRangeFieldNumber = 7;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec = FieldCodec.ForEnum(58u, (SkillFormType result) => (int)result, (int result) => (SkillFormType)result);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByLessSkillSelectRangeFieldNumber = 8;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec = FieldCodec.ForEnum(66u, (SkillFormType result) => (int)result, (int result) => (SkillFormType)result);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByLessSkillEffectRangeFieldNumber = 9;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec = FieldCodec.ForEnum(74u, (SkillFormType result) => (int)result, (int result) => (SkillFormType)result);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByLessCommonSkillSelectRangeFieldNumber = 10;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec = FieldCodec.ForEnum(82u, (SkillFormType result) => (int)result, (int result) => (SkillFormType)result);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByFixedSelectRangeFieldNumber = 11;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByFixedSelectRange_codec = FieldCodec.ForEnum(90u, (SkillFormType result) => (int)result, (int result) => (SkillFormType)result);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByFixedSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int CommonSkillSelectRangeStrKeyFieldNumber = 12;

	private string CommonSkillSelectRangeStrKey_ = "";

	public const int AttackTypeNameStrKeyFieldNumber = 13;

	private string AttackTypeNameStrKey_ = "";

	public const int SkillSelectRangeStrKeyFieldNumber = 14;

	private string SkillSelectRangeStrKey_ = "";

	public const int SkillEffectRangeStrKeyFieldNumber = 15;

	private string SkillEffectRangeStrKey_ = "";

	public const int BossSkillSelectRangeStrKeyFieldNumber = 16;

	private string BossSkillSelectRangeStrKey_ = "";

	public const int BossSkillEffectRangeStrKeyFieldNumber = 17;

	private string BossSkillEffectRangeStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillRangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillRangeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SkillFormType SrcSkillFromType
	{
		get
		{
			return SrcSkillFromType_;
		}
		set
		{
			SrcSkillFromType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxSelectRange
	{
		get
		{
			return MaxSelectRange_;
		}
		set
		{
			MaxSelectRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalSkillSelectRange => SkillFormTypeTransformByAdditionalSkillSelectRange_;

	[DebuggerNonUserCode]
	public RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalSkillEffectRange => SkillFormTypeTransformByAdditionalSkillEffectRange_;

	[DebuggerNonUserCode]
	public RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalCommonSkillSelectRange => SkillFormTypeTransformByAdditionalCommonSkillSelectRange_;

	[DebuggerNonUserCode]
	public RepeatedField<SkillFormType> SkillFormTypeTransformByLessSkillSelectRange => SkillFormTypeTransformByLessSkillSelectRange_;

	[DebuggerNonUserCode]
	public RepeatedField<SkillFormType> SkillFormTypeTransformByLessSkillEffectRange => SkillFormTypeTransformByLessSkillEffectRange_;

	[DebuggerNonUserCode]
	public RepeatedField<SkillFormType> SkillFormTypeTransformByLessCommonSkillSelectRange => SkillFormTypeTransformByLessCommonSkillSelectRange_;

	[DebuggerNonUserCode]
	public RepeatedField<SkillFormType> SkillFormTypeTransformByFixedSelectRange => SkillFormTypeTransformByFixedSelectRange_;

	[DebuggerNonUserCode]
	public string CommonSkillSelectRangeStrKey
	{
		get
		{
			return CommonSkillSelectRangeStrKey_;
		}
		set
		{
			CommonSkillSelectRangeStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CommonSkillSelectRange => ConfigDataUtils._0024kGb(CommonSkillSelectRangeStrKey);

	[DebuggerNonUserCode]
	public string AttackTypeNameStrKey
	{
		get
		{
			return AttackTypeNameStrKey_;
		}
		set
		{
			AttackTypeNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string AttackTypeName => ConfigDataUtils._0024kGb(AttackTypeNameStrKey);

	[DebuggerNonUserCode]
	public string SkillSelectRangeStrKey
	{
		get
		{
			return SkillSelectRangeStrKey_;
		}
		set
		{
			SkillSelectRangeStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillSelectRange => ConfigDataUtils._0024kGb(SkillSelectRangeStrKey);

	[DebuggerNonUserCode]
	public string SkillEffectRangeStrKey
	{
		get
		{
			return SkillEffectRangeStrKey_;
		}
		set
		{
			SkillEffectRangeStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SkillEffectRange => ConfigDataUtils._0024kGb(SkillEffectRangeStrKey);

	[DebuggerNonUserCode]
	public string BossSkillSelectRangeStrKey
	{
		get
		{
			return BossSkillSelectRangeStrKey_;
		}
		set
		{
			BossSkillSelectRangeStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BossSkillSelectRange => ConfigDataUtils._0024kGb(BossSkillSelectRangeStrKey);

	[DebuggerNonUserCode]
	public string BossSkillEffectRangeStrKey
	{
		get
		{
			return BossSkillEffectRangeStrKey_;
		}
		set
		{
			BossSkillEffectRangeStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BossSkillEffectRange => ConfigDataUtils._0024kGb(BossSkillEffectRangeStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSkillRangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillRangeInfo(ConfigDataSkillRangeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SrcSkillFromType_ = _1.SrcSkillFromType_;
		MaxSelectRange_ = _1.MaxSelectRange_;
		SkillFormTypeTransformByAdditionalSkillSelectRange_ = _1.SkillFormTypeTransformByAdditionalSkillSelectRange_.Clone();
		SkillFormTypeTransformByAdditionalSkillEffectRange_ = _1.SkillFormTypeTransformByAdditionalSkillEffectRange_.Clone();
		SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = _1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Clone();
		SkillFormTypeTransformByLessSkillSelectRange_ = _1.SkillFormTypeTransformByLessSkillSelectRange_.Clone();
		SkillFormTypeTransformByLessSkillEffectRange_ = _1.SkillFormTypeTransformByLessSkillEffectRange_.Clone();
		SkillFormTypeTransformByLessCommonSkillSelectRange_ = _1.SkillFormTypeTransformByLessCommonSkillSelectRange_.Clone();
		SkillFormTypeTransformByFixedSelectRange_ = _1.SkillFormTypeTransformByFixedSelectRange_.Clone();
		CommonSkillSelectRangeStrKey_ = _1.CommonSkillSelectRangeStrKey_;
		AttackTypeNameStrKey_ = _1.AttackTypeNameStrKey_;
		SkillSelectRangeStrKey_ = _1.SkillSelectRangeStrKey_;
		SkillEffectRangeStrKey_ = _1.SkillEffectRangeStrKey_;
		BossSkillSelectRangeStrKey_ = _1.BossSkillSelectRangeStrKey_;
		BossSkillEffectRangeStrKey_ = _1.BossSkillEffectRangeStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillRangeInfo Clone()
	{
		return new ConfigDataSkillRangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillRangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillRangeInfo _1)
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
		if (SrcSkillFromType != _1.SrcSkillFromType)
		{
			return false;
		}
		if (MaxSelectRange != _1.MaxSelectRange)
		{
			return false;
		}
		if (!SkillFormTypeTransformByAdditionalSkillSelectRange_.Equals(_1.SkillFormTypeTransformByAdditionalSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByAdditionalSkillEffectRange_.Equals(_1.SkillFormTypeTransformByAdditionalSkillEffectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Equals(_1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByLessSkillSelectRange_.Equals(_1.SkillFormTypeTransformByLessSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByLessSkillEffectRange_.Equals(_1.SkillFormTypeTransformByLessSkillEffectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByLessCommonSkillSelectRange_.Equals(_1.SkillFormTypeTransformByLessCommonSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByFixedSelectRange_.Equals(_1.SkillFormTypeTransformByFixedSelectRange_))
		{
			return false;
		}
		if (CommonSkillSelectRangeStrKey != _1.CommonSkillSelectRangeStrKey)
		{
			return false;
		}
		if (AttackTypeNameStrKey != _1.AttackTypeNameStrKey)
		{
			return false;
		}
		if (SkillSelectRangeStrKey != _1.SkillSelectRangeStrKey)
		{
			return false;
		}
		if (SkillEffectRangeStrKey != _1.SkillEffectRangeStrKey)
		{
			return false;
		}
		if (BossSkillSelectRangeStrKey != _1.BossSkillSelectRangeStrKey)
		{
			return false;
		}
		if (BossSkillEffectRangeStrKey != _1.BossSkillEffectRangeStrKey)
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
		if (SrcSkillFromType != SkillFormType.SkillFormType_None)
		{
			num ^= SrcSkillFromType.GetHashCode();
		}
		if (MaxSelectRange != 0)
		{
			num ^= MaxSelectRange.GetHashCode();
		}
		num ^= SkillFormTypeTransformByAdditionalSkillSelectRange_.GetHashCode();
		num ^= SkillFormTypeTransformByAdditionalSkillEffectRange_.GetHashCode();
		num ^= SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.GetHashCode();
		num ^= SkillFormTypeTransformByLessSkillSelectRange_.GetHashCode();
		num ^= SkillFormTypeTransformByLessSkillEffectRange_.GetHashCode();
		num ^= SkillFormTypeTransformByLessCommonSkillSelectRange_.GetHashCode();
		num ^= SkillFormTypeTransformByFixedSelectRange_.GetHashCode();
		if (CommonSkillSelectRangeStrKey.Length != 0)
		{
			num ^= CommonSkillSelectRangeStrKey.GetHashCode();
		}
		if (AttackTypeNameStrKey.Length != 0)
		{
			num ^= AttackTypeNameStrKey.GetHashCode();
		}
		if (SkillSelectRangeStrKey.Length != 0)
		{
			num ^= SkillSelectRangeStrKey.GetHashCode();
		}
		if (SkillEffectRangeStrKey.Length != 0)
		{
			num ^= SkillEffectRangeStrKey.GetHashCode();
		}
		if (BossSkillSelectRangeStrKey.Length != 0)
		{
			num ^= BossSkillSelectRangeStrKey.GetHashCode();
		}
		if (BossSkillEffectRangeStrKey.Length != 0)
		{
			num ^= BossSkillEffectRangeStrKey.GetHashCode();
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
		if (SrcSkillFromType != SkillFormType.SkillFormType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SrcSkillFromType);
		}
		if (MaxSelectRange != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxSelectRange);
		}
		SkillFormTypeTransformByAdditionalSkillSelectRange_.WriteTo(_1, _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec);
		SkillFormTypeTransformByAdditionalSkillEffectRange_.WriteTo(_1, _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec);
		SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.WriteTo(_1, _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec);
		SkillFormTypeTransformByLessSkillSelectRange_.WriteTo(_1, _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec);
		SkillFormTypeTransformByLessSkillEffectRange_.WriteTo(_1, _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec);
		SkillFormTypeTransformByLessCommonSkillSelectRange_.WriteTo(_1, _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec);
		SkillFormTypeTransformByFixedSelectRange_.WriteTo(_1, _repeated_SkillFormTypeTransformByFixedSelectRange_codec);
		if (CommonSkillSelectRangeStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(CommonSkillSelectRangeStrKey);
		}
		if (AttackTypeNameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(AttackTypeNameStrKey);
		}
		if (SkillSelectRangeStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(SkillSelectRangeStrKey);
		}
		if (SkillEffectRangeStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(SkillEffectRangeStrKey);
		}
		if (BossSkillSelectRangeStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(BossSkillSelectRangeStrKey);
		}
		if (BossSkillEffectRangeStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(BossSkillEffectRangeStrKey);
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
		if (SrcSkillFromType != SkillFormType.SkillFormType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SrcSkillFromType);
		}
		if (MaxSelectRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSelectRange);
		}
		num += SkillFormTypeTransformByAdditionalSkillSelectRange_.CalculateSize(_repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec);
		num += SkillFormTypeTransformByAdditionalSkillEffectRange_.CalculateSize(_repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec);
		num += SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.CalculateSize(_repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec);
		num += SkillFormTypeTransformByLessSkillSelectRange_.CalculateSize(_repeated_SkillFormTypeTransformByLessSkillSelectRange_codec);
		num += SkillFormTypeTransformByLessSkillEffectRange_.CalculateSize(_repeated_SkillFormTypeTransformByLessSkillEffectRange_codec);
		num += SkillFormTypeTransformByLessCommonSkillSelectRange_.CalculateSize(_repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec);
		num += SkillFormTypeTransformByFixedSelectRange_.CalculateSize(_repeated_SkillFormTypeTransformByFixedSelectRange_codec);
		if (CommonSkillSelectRangeStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CommonSkillSelectRangeStrKey);
		}
		if (AttackTypeNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AttackTypeNameStrKey);
		}
		if (SkillSelectRangeStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillSelectRangeStrKey);
		}
		if (SkillEffectRangeStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillEffectRangeStrKey);
		}
		if (BossSkillSelectRangeStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BossSkillSelectRangeStrKey);
		}
		if (BossSkillEffectRangeStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BossSkillEffectRangeStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillRangeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SrcSkillFromType != SkillFormType.SkillFormType_None)
		{
			SrcSkillFromType = _1.SrcSkillFromType;
		}
		if (_1.MaxSelectRange != 0)
		{
			MaxSelectRange = _1.MaxSelectRange;
		}
		if (SkillFormTypeTransformByAdditionalSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByAdditionalSkillSelectRange_.Add(_1.SkillFormTypeTransformByAdditionalSkillSelectRange_);
			if (SkillFormTypeTransformByAdditionalSkillSelectRange_.Count != 0)
			{
				CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
			}
			else
			{
				SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
			}
		}
		else
		{
			SkillFormTypeTransformByAdditionalSkillSelectRange_.Add(_1.SkillFormTypeTransformByAdditionalSkillSelectRange_);
		}
		if (SkillFormTypeTransformByAdditionalSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByAdditionalSkillEffectRange_.Add(_1.SkillFormTypeTransformByAdditionalSkillEffectRange_);
			if (SkillFormTypeTransformByAdditionalSkillEffectRange_.Count != 0)
			{
				CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
			}
			else
			{
				SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;
			}
		}
		else
		{
			SkillFormTypeTransformByAdditionalSkillEffectRange_.Add(_1.SkillFormTypeTransformByAdditionalSkillEffectRange_);
		}
		if (SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Add(_1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_);
			if (SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Count != 0)
			{
				CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
			}
			else
			{
				SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
			}
		}
		else
		{
			SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Add(_1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_);
		}
		if (SkillFormTypeTransformByLessSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByLessSkillSelectRange_.Add(_1.SkillFormTypeTransformByLessSkillSelectRange_);
			if (SkillFormTypeTransformByLessSkillSelectRange_.Count != 0)
			{
				CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
			}
			else
			{
				SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
			}
		}
		else
		{
			SkillFormTypeTransformByLessSkillSelectRange_.Add(_1.SkillFormTypeTransformByLessSkillSelectRange_);
		}
		if (SkillFormTypeTransformByLessSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByLessSkillEffectRange_.Add(_1.SkillFormTypeTransformByLessSkillEffectRange_);
			if (SkillFormTypeTransformByLessSkillEffectRange_.Count != 0)
			{
				CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
			}
			else
			{
				SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;
			}
		}
		else
		{
			SkillFormTypeTransformByLessSkillEffectRange_.Add(_1.SkillFormTypeTransformByLessSkillEffectRange_);
		}
		if (SkillFormTypeTransformByLessCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByLessCommonSkillSelectRange_.Add(_1.SkillFormTypeTransformByLessCommonSkillSelectRange_);
			if (SkillFormTypeTransformByLessCommonSkillSelectRange_.Count != 0)
			{
				CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
			}
			else
			{
				SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
			}
		}
		else
		{
			SkillFormTypeTransformByLessCommonSkillSelectRange_.Add(_1.SkillFormTypeTransformByLessCommonSkillSelectRange_);
		}
		if (SkillFormTypeTransformByFixedSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByFixedSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByFixedSelectRange_.Add(_1.SkillFormTypeTransformByFixedSelectRange_);
			if (SkillFormTypeTransformByFixedSelectRange_.Count != 0)
			{
				CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
			}
			else
			{
				SkillFormTypeTransformByFixedSelectRange_ = CommonFields.DefaultSkillFormTypes;
			}
		}
		else
		{
			SkillFormTypeTransformByFixedSelectRange_.Add(_1.SkillFormTypeTransformByFixedSelectRange_);
		}
		if (_1.CommonSkillSelectRangeStrKey.Length != 0)
		{
			CommonSkillSelectRangeStrKey = _1.CommonSkillSelectRangeStrKey;
		}
		if (_1.AttackTypeNameStrKey.Length != 0)
		{
			AttackTypeNameStrKey = _1.AttackTypeNameStrKey;
		}
		if (_1.SkillSelectRangeStrKey.Length != 0)
		{
			SkillSelectRangeStrKey = _1.SkillSelectRangeStrKey;
		}
		if (_1.SkillEffectRangeStrKey.Length != 0)
		{
			SkillEffectRangeStrKey = _1.SkillEffectRangeStrKey;
		}
		if (_1.BossSkillSelectRangeStrKey.Length != 0)
		{
			BossSkillSelectRangeStrKey = _1.BossSkillSelectRangeStrKey;
		}
		if (_1.BossSkillEffectRangeStrKey.Length != 0)
		{
			BossSkillEffectRangeStrKey = _1.BossSkillEffectRangeStrKey;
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
				SrcSkillFromType_ = (SkillFormType)_1.ReadEnum();
				break;
			case 32u:
				MaxSelectRange = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (SkillFormTypeTransformByAdditionalSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByAdditionalSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec);
					if (SkillFormTypeTransformByAdditionalSkillSelectRange_.Count != 0)
					{
						CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
					}
					else
					{
						SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
					}
				}
				else
				{
					SkillFormTypeTransformByAdditionalSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec);
				}
				break;
			case 48u:
			case 50u:
				if (SkillFormTypeTransformByAdditionalSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByAdditionalSkillEffectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec);
					if (SkillFormTypeTransformByAdditionalSkillEffectRange_.Count != 0)
					{
						CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
					}
					else
					{
						SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;
					}
				}
				else
				{
					SkillFormTypeTransformByAdditionalSkillEffectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec);
				}
				break;
			case 56u:
			case 58u:
				if (SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec);
					if (SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Count != 0)
					{
						CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
					}
					else
					{
						SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
					}
				}
				else
				{
					SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec);
				}
				break;
			case 64u:
			case 66u:
				if (SkillFormTypeTransformByLessSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByLessSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec);
					if (SkillFormTypeTransformByLessSkillSelectRange_.Count != 0)
					{
						CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
					}
					else
					{
						SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
					}
				}
				else
				{
					SkillFormTypeTransformByLessSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec);
				}
				break;
			case 72u:
			case 74u:
				if (SkillFormTypeTransformByLessSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByLessSkillEffectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec);
					if (SkillFormTypeTransformByLessSkillEffectRange_.Count != 0)
					{
						CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
					}
					else
					{
						SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;
					}
				}
				else
				{
					SkillFormTypeTransformByLessSkillEffectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec);
				}
				break;
			case 80u:
			case 82u:
				if (SkillFormTypeTransformByLessCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByLessCommonSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec);
					if (SkillFormTypeTransformByLessCommonSkillSelectRange_.Count != 0)
					{
						CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
					}
					else
					{
						SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;
					}
				}
				else
				{
					SkillFormTypeTransformByLessCommonSkillSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec);
				}
				break;
			case 88u:
			case 90u:
				if (SkillFormTypeTransformByFixedSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByFixedSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByFixedSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByFixedSelectRange_codec);
					if (SkillFormTypeTransformByFixedSelectRange_.Count != 0)
					{
						CommonFields.TempSkillFormTypes = new RepeatedField<SkillFormType>();
					}
					else
					{
						SkillFormTypeTransformByFixedSelectRange_ = CommonFields.DefaultSkillFormTypes;
					}
				}
				else
				{
					SkillFormTypeTransformByFixedSelectRange_.AddEntriesFrom(_1, _repeated_SkillFormTypeTransformByFixedSelectRange_codec);
				}
				break;
			case 98u:
				CommonSkillSelectRangeStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				AttackTypeNameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				SkillSelectRangeStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				SkillEffectRangeStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				BossSkillSelectRangeStrKey = string.Intern(_1.ReadString());
				break;
			case 138u:
				BossSkillEffectRangeStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
