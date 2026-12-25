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

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec = FieldCodec.ForEnum(42u, (SkillFormType p1) => (int)p1, (int p1) => (SkillFormType)p1);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByAdditionalSkillEffectRangeFieldNumber = 6;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec = FieldCodec.ForEnum(50u, (SkillFormType p1) => (int)p1, (int p1) => (SkillFormType)p1);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByAdditionalCommonSkillSelectRangeFieldNumber = 7;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec = FieldCodec.ForEnum(58u, (SkillFormType p1) => (int)p1, (int p1) => (SkillFormType)p1);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByLessSkillSelectRangeFieldNumber = 8;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec = FieldCodec.ForEnum(66u, (SkillFormType p1) => (int)p1, (int p1) => (SkillFormType)p1);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByLessSkillEffectRangeFieldNumber = 9;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec = FieldCodec.ForEnum(74u, (SkillFormType p1) => (int)p1, (int p1) => (SkillFormType)p1);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByLessCommonSkillSelectRangeFieldNumber = 10;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec = FieldCodec.ForEnum(82u, (SkillFormType p1) => (int)p1, (int p1) => (SkillFormType)p1);

	private RepeatedField<SkillFormType> SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.DefaultSkillFormTypes;

	public const int SkillFormTypeTransformByFixedSelectRangeFieldNumber = 11;

	private static readonly FieldCodec<SkillFormType> _repeated_SkillFormTypeTransformByFixedSelectRange_codec = FieldCodec.ForEnum(90u, (SkillFormType p1) => (int)p1, (int p1) => (SkillFormType)p1);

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

	public string CommonSkillSelectRange => ConfigDataUtils._0024Shb(CommonSkillSelectRangeStrKey);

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

	public string AttackTypeName => ConfigDataUtils._0024Shb(AttackTypeNameStrKey);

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

	public string SkillSelectRange => ConfigDataUtils._0024Shb(SkillSelectRangeStrKey);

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

	public string SkillEffectRange => ConfigDataUtils._0024Shb(SkillEffectRangeStrKey);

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

	public string BossSkillSelectRange => ConfigDataUtils._0024Shb(BossSkillSelectRangeStrKey);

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

	public string BossSkillEffectRange => ConfigDataUtils._0024Shb(BossSkillEffectRangeStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSkillRangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillRangeInfo(ConfigDataSkillRangeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SrcSkillFromType_ = p1.SrcSkillFromType_;
		MaxSelectRange_ = p1.MaxSelectRange_;
		SkillFormTypeTransformByAdditionalSkillSelectRange_ = p1.SkillFormTypeTransformByAdditionalSkillSelectRange_.Clone();
		SkillFormTypeTransformByAdditionalSkillEffectRange_ = p1.SkillFormTypeTransformByAdditionalSkillEffectRange_.Clone();
		SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = p1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Clone();
		SkillFormTypeTransformByLessSkillSelectRange_ = p1.SkillFormTypeTransformByLessSkillSelectRange_.Clone();
		SkillFormTypeTransformByLessSkillEffectRange_ = p1.SkillFormTypeTransformByLessSkillEffectRange_.Clone();
		SkillFormTypeTransformByLessCommonSkillSelectRange_ = p1.SkillFormTypeTransformByLessCommonSkillSelectRange_.Clone();
		SkillFormTypeTransformByFixedSelectRange_ = p1.SkillFormTypeTransformByFixedSelectRange_.Clone();
		CommonSkillSelectRangeStrKey_ = p1.CommonSkillSelectRangeStrKey_;
		AttackTypeNameStrKey_ = p1.AttackTypeNameStrKey_;
		SkillSelectRangeStrKey_ = p1.SkillSelectRangeStrKey_;
		SkillEffectRangeStrKey_ = p1.SkillEffectRangeStrKey_;
		BossSkillSelectRangeStrKey_ = p1.BossSkillSelectRangeStrKey_;
		BossSkillEffectRangeStrKey_ = p1.BossSkillEffectRangeStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillRangeInfo Clone()
	{
		return new ConfigDataSkillRangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillRangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillRangeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (SrcSkillFromType != p1.SrcSkillFromType)
		{
			return false;
		}
		if (MaxSelectRange != p1.MaxSelectRange)
		{
			return false;
		}
		if (!SkillFormTypeTransformByAdditionalSkillSelectRange_.Equals(p1.SkillFormTypeTransformByAdditionalSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByAdditionalSkillEffectRange_.Equals(p1.SkillFormTypeTransformByAdditionalSkillEffectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Equals(p1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByLessSkillSelectRange_.Equals(p1.SkillFormTypeTransformByLessSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByLessSkillEffectRange_.Equals(p1.SkillFormTypeTransformByLessSkillEffectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByLessCommonSkillSelectRange_.Equals(p1.SkillFormTypeTransformByLessCommonSkillSelectRange_))
		{
			return false;
		}
		if (!SkillFormTypeTransformByFixedSelectRange_.Equals(p1.SkillFormTypeTransformByFixedSelectRange_))
		{
			return false;
		}
		if (CommonSkillSelectRangeStrKey != p1.CommonSkillSelectRangeStrKey)
		{
			return false;
		}
		if (AttackTypeNameStrKey != p1.AttackTypeNameStrKey)
		{
			return false;
		}
		if (SkillSelectRangeStrKey != p1.SkillSelectRangeStrKey)
		{
			return false;
		}
		if (SkillEffectRangeStrKey != p1.SkillEffectRangeStrKey)
		{
			return false;
		}
		if (BossSkillSelectRangeStrKey != p1.BossSkillSelectRangeStrKey)
		{
			return false;
		}
		if (BossSkillEffectRangeStrKey != p1.BossSkillEffectRangeStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SrcSkillFromType != SkillFormType.SkillFormType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SrcSkillFromType);
		}
		if (MaxSelectRange != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxSelectRange);
		}
		SkillFormTypeTransformByAdditionalSkillSelectRange_.WriteTo(p1, _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec);
		SkillFormTypeTransformByAdditionalSkillEffectRange_.WriteTo(p1, _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec);
		SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.WriteTo(p1, _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec);
		SkillFormTypeTransformByLessSkillSelectRange_.WriteTo(p1, _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec);
		SkillFormTypeTransformByLessSkillEffectRange_.WriteTo(p1, _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec);
		SkillFormTypeTransformByLessCommonSkillSelectRange_.WriteTo(p1, _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec);
		SkillFormTypeTransformByFixedSelectRange_.WriteTo(p1, _repeated_SkillFormTypeTransformByFixedSelectRange_codec);
		if (CommonSkillSelectRangeStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(CommonSkillSelectRangeStrKey);
		}
		if (AttackTypeNameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(AttackTypeNameStrKey);
		}
		if (SkillSelectRangeStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(SkillSelectRangeStrKey);
		}
		if (SkillEffectRangeStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(SkillEffectRangeStrKey);
		}
		if (BossSkillSelectRangeStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(BossSkillSelectRangeStrKey);
		}
		if (BossSkillEffectRangeStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(BossSkillEffectRangeStrKey);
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
	public void MergeFrom(ConfigDataSkillRangeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SrcSkillFromType != SkillFormType.SkillFormType_None)
		{
			SrcSkillFromType = p1.SrcSkillFromType;
		}
		if (p1.MaxSelectRange != 0)
		{
			MaxSelectRange = p1.MaxSelectRange;
		}
		if (SkillFormTypeTransformByAdditionalSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByAdditionalSkillSelectRange_.Add(p1.SkillFormTypeTransformByAdditionalSkillSelectRange_);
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
			SkillFormTypeTransformByAdditionalSkillSelectRange_.Add(p1.SkillFormTypeTransformByAdditionalSkillSelectRange_);
		}
		if (SkillFormTypeTransformByAdditionalSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByAdditionalSkillEffectRange_.Add(p1.SkillFormTypeTransformByAdditionalSkillEffectRange_);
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
			SkillFormTypeTransformByAdditionalSkillEffectRange_.Add(p1.SkillFormTypeTransformByAdditionalSkillEffectRange_);
		}
		if (SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Add(p1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_);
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
			SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.Add(p1.SkillFormTypeTransformByAdditionalCommonSkillSelectRange_);
		}
		if (SkillFormTypeTransformByLessSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByLessSkillSelectRange_.Add(p1.SkillFormTypeTransformByLessSkillSelectRange_);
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
			SkillFormTypeTransformByLessSkillSelectRange_.Add(p1.SkillFormTypeTransformByLessSkillSelectRange_);
		}
		if (SkillFormTypeTransformByLessSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByLessSkillEffectRange_.Add(p1.SkillFormTypeTransformByLessSkillEffectRange_);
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
			SkillFormTypeTransformByLessSkillEffectRange_.Add(p1.SkillFormTypeTransformByLessSkillEffectRange_);
		}
		if (SkillFormTypeTransformByLessCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByLessCommonSkillSelectRange_.Add(p1.SkillFormTypeTransformByLessCommonSkillSelectRange_);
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
			SkillFormTypeTransformByLessCommonSkillSelectRange_.Add(p1.SkillFormTypeTransformByLessCommonSkillSelectRange_);
		}
		if (SkillFormTypeTransformByFixedSelectRange_ == CommonFields.DefaultSkillFormTypes)
		{
			SkillFormTypeTransformByFixedSelectRange_ = CommonFields.TempSkillFormTypes;
			SkillFormTypeTransformByFixedSelectRange_.Add(p1.SkillFormTypeTransformByFixedSelectRange_);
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
			SkillFormTypeTransformByFixedSelectRange_.Add(p1.SkillFormTypeTransformByFixedSelectRange_);
		}
		if (p1.CommonSkillSelectRangeStrKey.Length != 0)
		{
			CommonSkillSelectRangeStrKey = p1.CommonSkillSelectRangeStrKey;
		}
		if (p1.AttackTypeNameStrKey.Length != 0)
		{
			AttackTypeNameStrKey = p1.AttackTypeNameStrKey;
		}
		if (p1.SkillSelectRangeStrKey.Length != 0)
		{
			SkillSelectRangeStrKey = p1.SkillSelectRangeStrKey;
		}
		if (p1.SkillEffectRangeStrKey.Length != 0)
		{
			SkillEffectRangeStrKey = p1.SkillEffectRangeStrKey;
		}
		if (p1.BossSkillSelectRangeStrKey.Length != 0)
		{
			BossSkillSelectRangeStrKey = p1.BossSkillSelectRangeStrKey;
		}
		if (p1.BossSkillEffectRangeStrKey.Length != 0)
		{
			BossSkillEffectRangeStrKey = p1.BossSkillEffectRangeStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				SrcSkillFromType_ = (SkillFormType)p1.ReadEnum();
				break;
			case 32u:
				MaxSelectRange = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (SkillFormTypeTransformByAdditionalSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByAdditionalSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByAdditionalSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec);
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
					SkillFormTypeTransformByAdditionalSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByAdditionalSkillSelectRange_codec);
				}
				break;
			case 48u:
			case 50u:
				if (SkillFormTypeTransformByAdditionalSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByAdditionalSkillEffectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByAdditionalSkillEffectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec);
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
					SkillFormTypeTransformByAdditionalSkillEffectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByAdditionalSkillEffectRange_codec);
				}
				break;
			case 56u:
			case 58u:
				if (SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByAdditionalCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec);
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
					SkillFormTypeTransformByAdditionalCommonSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByAdditionalCommonSkillSelectRange_codec);
				}
				break;
			case 64u:
			case 66u:
				if (SkillFormTypeTransformByLessSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByLessSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByLessSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec);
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
					SkillFormTypeTransformByLessSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByLessSkillSelectRange_codec);
				}
				break;
			case 72u:
			case 74u:
				if (SkillFormTypeTransformByLessSkillEffectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByLessSkillEffectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByLessSkillEffectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec);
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
					SkillFormTypeTransformByLessSkillEffectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByLessSkillEffectRange_codec);
				}
				break;
			case 80u:
			case 82u:
				if (SkillFormTypeTransformByLessCommonSkillSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByLessCommonSkillSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByLessCommonSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec);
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
					SkillFormTypeTransformByLessCommonSkillSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByLessCommonSkillSelectRange_codec);
				}
				break;
			case 88u:
			case 90u:
				if (SkillFormTypeTransformByFixedSelectRange_ == CommonFields.DefaultSkillFormTypes)
				{
					SkillFormTypeTransformByFixedSelectRange_ = CommonFields.TempSkillFormTypes;
					SkillFormTypeTransformByFixedSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByFixedSelectRange_codec);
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
					SkillFormTypeTransformByFixedSelectRange_.AddEntriesFrom(p1, _repeated_SkillFormTypeTransformByFixedSelectRange_codec);
				}
				break;
			case 98u:
				CommonSkillSelectRangeStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				AttackTypeNameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				SkillSelectRangeStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				SkillEffectRangeStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				BossSkillSelectRangeStrKey = string.Intern(p1.ReadString());
				break;
			case 138u:
				BossSkillEffectRangeStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
