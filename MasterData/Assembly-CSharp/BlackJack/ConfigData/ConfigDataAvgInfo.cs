using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAvgInfo : IMessage<ConfigDataAvgInfo>, IMessage, IEquatable<ConfigDataAvgInfo>, IDeepCloneable<ConfigDataAvgInfo>
{
	private static readonly MessageParser<ConfigDataAvgInfo> _parser = new MessageParser<ConfigDataAvgInfo>(() => new ConfigDataAvgInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int NextDialog_IDFieldNumber = 4;

	private int NextDialog_ID_;

	public const int FrameTypeFieldNumber = 5;

	private int FrameType_;

	public const int FrameEnterTypeFieldNumber = 6;

	private int FrameEnterType_;

	public const int PlaceNameFieldNumber = 7;

	private string PlaceName_ = "";

	public const int CharNameFieldNumber = 8;

	private string CharName_ = "";

	public const int CharImage_IDFieldNumber = 9;

	private int CharImage_ID_;

	public const int PositionFieldNumber = 10;

	private int Position_;

	public const int EnterTypeFieldNumber = 11;

	private int EnterType_;

	public const int BGMFieldNumber = 12;

	private string BGM_ = "";

	public const int LeaveTypeFieldNumber = 13;

	private int LeaveType_;

	public const int PreAnimationFieldNumber = 14;

	private string PreAnimation_ = "";

	public const int PreFacialAnimationFieldNumber = 15;

	private string PreFacialAnimation_ = "";

	public const int IdleAnimationFieldNumber = 16;

	private string IdleAnimation_ = "";

	public const int IdleFacialAnimationFieldNumber = 17;

	private string IdleFacialAnimation_ = "";

	public const int BackgroundFieldNumber = 18;

	private string Background_ = "";

	public const int BackgroundImageFieldNumber = 19;

	private string BackgroundImage_ = "";

	public const int BackgroundXFieldNumber = 20;

	private int BackgroundX_;

	public const int BackgroundAnimationTypeFieldNumber = 21;

	private string BackgroundAnimationType_ = "";

	public const int VoiceFieldNumber = 22;

	private string Voice_ = "";

	public const int WordsFieldNumber = 23;

	private string Words_ = "";

	public const int BeforeEnterEffectGroup1FieldNumber = 24;

	private static readonly FieldCodec<int> _repeated_BeforeEnterEffectGroup1_codec = FieldCodec.ForInt32(194u);

	private RepeatedField<int> BeforeEnterEffectGroup1_ = CommonFields.DefaultInts;

	public const int BeforeEnterEffectGroup2FieldNumber = 25;

	private static readonly FieldCodec<int> _repeated_BeforeEnterEffectGroup2_codec = FieldCodec.ForInt32(202u);

	private RepeatedField<int> BeforeEnterEffectGroup2_ = CommonFields.DefaultInts;

	public const int BeforeEnterEffectGroup3FieldNumber = 26;

	private static readonly FieldCodec<int> _repeated_BeforeEnterEffectGroup3_codec = FieldCodec.ForInt32(210u);

	private RepeatedField<int> BeforeEnterEffectGroup3_ = CommonFields.DefaultInts;

	public const int BeforeEnterInsertEffectFieldNumber = 27;

	private int BeforeEnterInsertEffect_;

	public const int BeforeTalkEffectGroup1FieldNumber = 28;

	private static readonly FieldCodec<int> _repeated_BeforeTalkEffectGroup1_codec = FieldCodec.ForInt32(226u);

	private RepeatedField<int> BeforeTalkEffectGroup1_ = CommonFields.DefaultInts;

	public const int BeforeTalkEffectGroup2FieldNumber = 29;

	private static readonly FieldCodec<int> _repeated_BeforeTalkEffectGroup2_codec = FieldCodec.ForInt32(234u);

	private RepeatedField<int> BeforeTalkEffectGroup2_ = CommonFields.DefaultInts;

	public const int BeforeTalkEffectGroup3FieldNumber = 30;

	private static readonly FieldCodec<int> _repeated_BeforeTalkEffectGroup3_codec = FieldCodec.ForInt32(242u);

	private RepeatedField<int> BeforeTalkEffectGroup3_ = CommonFields.DefaultInts;

	public const int BeforeTalkInsertEffectFieldNumber = 31;

	private int BeforeTalkInsertEffect_;

	public const int AfterTalkEffectGroup1FieldNumber = 32;

	private static readonly FieldCodec<int> _repeated_AfterTalkEffectGroup1_codec = FieldCodec.ForInt32(258u);

	private RepeatedField<int> AfterTalkEffectGroup1_ = CommonFields.DefaultInts;

	public const int AfterTalkEffectGroup2FieldNumber = 33;

	private static readonly FieldCodec<int> _repeated_AfterTalkEffectGroup2_codec = FieldCodec.ForInt32(266u);

	private RepeatedField<int> AfterTalkEffectGroup2_ = CommonFields.DefaultInts;

	public const int AfterTalkEffectGroup3FieldNumber = 34;

	private static readonly FieldCodec<int> _repeated_AfterTalkEffectGroup3_codec = FieldCodec.ForInt32(274u);

	private RepeatedField<int> AfterTalkEffectGroup3_ = CommonFields.DefaultInts;

	public const int AfterTalkInsertEffectFieldNumber = 35;

	private int AfterTalkInsertEffect_;

	public const int LeaveTimeFieldNumber = 36;

	private int LeaveTime_;

	public const int TogetherLeaveFieldNumber = 37;

	private bool TogetherLeave_;

	public const int SelectAnswer1FieldNumber = 38;

	private string SelectAnswer1_ = "";

	public const int SelectAnswer2FieldNumber = 39;

	private string SelectAnswer2_ = "";

	public const int SelectAnswer3FieldNumber = 40;

	private string SelectAnswer3_ = "";

	public const int SelectOne2DialogFieldNumber = 41;

	private int SelectOne2Dialog_;

	public const int SelectTwo2DialogFieldNumber = 42;

	private int SelectTwo2Dialog_;

	public const int SelectThree2DialogFieldNumber = 43;

	private int SelectThree2Dialog_;

	public const int canSkipFieldNumber = 44;

	private bool canSkip_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAvgInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAvgInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NextDialog_ID
	{
		get
		{
			return NextDialog_ID_;
		}
		set
		{
			NextDialog_ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FrameType
	{
		get
		{
			return FrameType_;
		}
		set
		{
			FrameType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FrameEnterType
	{
		get
		{
			return FrameEnterType_;
		}
		set
		{
			FrameEnterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PlaceName
	{
		get
		{
			return PlaceName_;
		}
		set
		{
			PlaceName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CharName
	{
		get
		{
			return CharName_;
		}
		set
		{
			CharName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CharImage_ID
	{
		get
		{
			return CharImage_ID_;
		}
		set
		{
			CharImage_ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Position
	{
		get
		{
			return Position_;
		}
		set
		{
			Position_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnterType
	{
		get
		{
			return EnterType_;
		}
		set
		{
			EnterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGM
	{
		get
		{
			return BGM_;
		}
		set
		{
			BGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int LeaveType
	{
		get
		{
			return LeaveType_;
		}
		set
		{
			LeaveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PreAnimation
	{
		get
		{
			return PreAnimation_;
		}
		set
		{
			PreAnimation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PreFacialAnimation
	{
		get
		{
			return PreFacialAnimation_;
		}
		set
		{
			PreFacialAnimation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IdleAnimation
	{
		get
		{
			return IdleAnimation_;
		}
		set
		{
			IdleAnimation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IdleFacialAnimation
	{
		get
		{
			return IdleFacialAnimation_;
		}
		set
		{
			IdleFacialAnimation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Background
	{
		get
		{
			return Background_;
		}
		set
		{
			Background_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BackgroundImage
	{
		get
		{
			return BackgroundImage_;
		}
		set
		{
			BackgroundImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BackgroundX
	{
		get
		{
			return BackgroundX_;
		}
		set
		{
			BackgroundX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BackgroundAnimationType
	{
		get
		{
			return BackgroundAnimationType_;
		}
		set
		{
			BackgroundAnimationType_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Voice
	{
		get
		{
			return Voice_;
		}
		set
		{
			Voice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Words
	{
		get
		{
			return Words_;
		}
		set
		{
			Words_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BeforeEnterEffectGroup1 => BeforeEnterEffectGroup1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BeforeEnterEffectGroup2 => BeforeEnterEffectGroup2_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BeforeEnterEffectGroup3 => BeforeEnterEffectGroup3_;

	[DebuggerNonUserCode]
	public int BeforeEnterInsertEffect
	{
		get
		{
			return BeforeEnterInsertEffect_;
		}
		set
		{
			BeforeEnterInsertEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BeforeTalkEffectGroup1 => BeforeTalkEffectGroup1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BeforeTalkEffectGroup2 => BeforeTalkEffectGroup2_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BeforeTalkEffectGroup3 => BeforeTalkEffectGroup3_;

	[DebuggerNonUserCode]
	public int BeforeTalkInsertEffect
	{
		get
		{
			return BeforeTalkInsertEffect_;
		}
		set
		{
			BeforeTalkInsertEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AfterTalkEffectGroup1 => AfterTalkEffectGroup1_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AfterTalkEffectGroup2 => AfterTalkEffectGroup2_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AfterTalkEffectGroup3 => AfterTalkEffectGroup3_;

	[DebuggerNonUserCode]
	public int AfterTalkInsertEffect
	{
		get
		{
			return AfterTalkInsertEffect_;
		}
		set
		{
			AfterTalkInsertEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeaveTime
	{
		get
		{
			return LeaveTime_;
		}
		set
		{
			LeaveTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool TogetherLeave
	{
		get
		{
			return TogetherLeave_;
		}
		set
		{
			TogetherLeave_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SelectAnswer1
	{
		get
		{
			return SelectAnswer1_;
		}
		set
		{
			SelectAnswer1_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SelectAnswer2
	{
		get
		{
			return SelectAnswer2_;
		}
		set
		{
			SelectAnswer2_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SelectAnswer3
	{
		get
		{
			return SelectAnswer3_;
		}
		set
		{
			SelectAnswer3_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SelectOne2Dialog
	{
		get
		{
			return SelectOne2Dialog_;
		}
		set
		{
			SelectOne2Dialog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectTwo2Dialog
	{
		get
		{
			return SelectTwo2Dialog_;
		}
		set
		{
			SelectTwo2Dialog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectThree2Dialog
	{
		get
		{
			return SelectThree2Dialog_;
		}
		set
		{
			SelectThree2Dialog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool canSkip
	{
		get
		{
			return canSkip_;
		}
		set
		{
			canSkip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataAvgInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAvgInfo(ConfigDataAvgInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		NextDialog_ID_ = _1.NextDialog_ID_;
		FrameType_ = _1.FrameType_;
		FrameEnterType_ = _1.FrameEnterType_;
		PlaceName_ = _1.PlaceName_;
		CharName_ = _1.CharName_;
		CharImage_ID_ = _1.CharImage_ID_;
		Position_ = _1.Position_;
		EnterType_ = _1.EnterType_;
		BGM_ = _1.BGM_;
		LeaveType_ = _1.LeaveType_;
		PreAnimation_ = _1.PreAnimation_;
		PreFacialAnimation_ = _1.PreFacialAnimation_;
		IdleAnimation_ = _1.IdleAnimation_;
		IdleFacialAnimation_ = _1.IdleFacialAnimation_;
		Background_ = _1.Background_;
		BackgroundImage_ = _1.BackgroundImage_;
		BackgroundX_ = _1.BackgroundX_;
		BackgroundAnimationType_ = _1.BackgroundAnimationType_;
		Voice_ = _1.Voice_;
		Words_ = _1.Words_;
		BeforeEnterEffectGroup1_ = _1.BeforeEnterEffectGroup1_.Clone();
		BeforeEnterEffectGroup2_ = _1.BeforeEnterEffectGroup2_.Clone();
		BeforeEnterEffectGroup3_ = _1.BeforeEnterEffectGroup3_.Clone();
		BeforeEnterInsertEffect_ = _1.BeforeEnterInsertEffect_;
		BeforeTalkEffectGroup1_ = _1.BeforeTalkEffectGroup1_.Clone();
		BeforeTalkEffectGroup2_ = _1.BeforeTalkEffectGroup2_.Clone();
		BeforeTalkEffectGroup3_ = _1.BeforeTalkEffectGroup3_.Clone();
		BeforeTalkInsertEffect_ = _1.BeforeTalkInsertEffect_;
		AfterTalkEffectGroup1_ = _1.AfterTalkEffectGroup1_.Clone();
		AfterTalkEffectGroup2_ = _1.AfterTalkEffectGroup2_.Clone();
		AfterTalkEffectGroup3_ = _1.AfterTalkEffectGroup3_.Clone();
		AfterTalkInsertEffect_ = _1.AfterTalkInsertEffect_;
		LeaveTime_ = _1.LeaveTime_;
		TogetherLeave_ = _1.TogetherLeave_;
		SelectAnswer1_ = _1.SelectAnswer1_;
		SelectAnswer2_ = _1.SelectAnswer2_;
		SelectAnswer3_ = _1.SelectAnswer3_;
		SelectOne2Dialog_ = _1.SelectOne2Dialog_;
		SelectTwo2Dialog_ = _1.SelectTwo2Dialog_;
		SelectThree2Dialog_ = _1.SelectThree2Dialog_;
		canSkip_ = _1.canSkip_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAvgInfo Clone()
	{
		return new ConfigDataAvgInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAvgInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAvgInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (NextDialog_ID != _1.NextDialog_ID)
		{
			return false;
		}
		if (FrameType != _1.FrameType)
		{
			return false;
		}
		if (FrameEnterType != _1.FrameEnterType)
		{
			return false;
		}
		if (PlaceName != _1.PlaceName)
		{
			return false;
		}
		if (CharName != _1.CharName)
		{
			return false;
		}
		if (CharImage_ID != _1.CharImage_ID)
		{
			return false;
		}
		if (Position != _1.Position)
		{
			return false;
		}
		if (EnterType != _1.EnterType)
		{
			return false;
		}
		if (BGM != _1.BGM)
		{
			return false;
		}
		if (LeaveType != _1.LeaveType)
		{
			return false;
		}
		if (PreAnimation != _1.PreAnimation)
		{
			return false;
		}
		if (PreFacialAnimation != _1.PreFacialAnimation)
		{
			return false;
		}
		if (IdleAnimation != _1.IdleAnimation)
		{
			return false;
		}
		if (IdleFacialAnimation != _1.IdleFacialAnimation)
		{
			return false;
		}
		if (Background != _1.Background)
		{
			return false;
		}
		if (BackgroundImage != _1.BackgroundImage)
		{
			return false;
		}
		if (BackgroundX != _1.BackgroundX)
		{
			return false;
		}
		if (BackgroundAnimationType != _1.BackgroundAnimationType)
		{
			return false;
		}
		if (Voice != _1.Voice)
		{
			return false;
		}
		if (Words != _1.Words)
		{
			return false;
		}
		if (!BeforeEnterEffectGroup1_.Equals(_1.BeforeEnterEffectGroup1_))
		{
			return false;
		}
		if (!BeforeEnterEffectGroup2_.Equals(_1.BeforeEnterEffectGroup2_))
		{
			return false;
		}
		if (!BeforeEnterEffectGroup3_.Equals(_1.BeforeEnterEffectGroup3_))
		{
			return false;
		}
		if (BeforeEnterInsertEffect != _1.BeforeEnterInsertEffect)
		{
			return false;
		}
		if (!BeforeTalkEffectGroup1_.Equals(_1.BeforeTalkEffectGroup1_))
		{
			return false;
		}
		if (!BeforeTalkEffectGroup2_.Equals(_1.BeforeTalkEffectGroup2_))
		{
			return false;
		}
		if (!BeforeTalkEffectGroup3_.Equals(_1.BeforeTalkEffectGroup3_))
		{
			return false;
		}
		if (BeforeTalkInsertEffect != _1.BeforeTalkInsertEffect)
		{
			return false;
		}
		if (!AfterTalkEffectGroup1_.Equals(_1.AfterTalkEffectGroup1_))
		{
			return false;
		}
		if (!AfterTalkEffectGroup2_.Equals(_1.AfterTalkEffectGroup2_))
		{
			return false;
		}
		if (!AfterTalkEffectGroup3_.Equals(_1.AfterTalkEffectGroup3_))
		{
			return false;
		}
		if (AfterTalkInsertEffect != _1.AfterTalkInsertEffect)
		{
			return false;
		}
		if (LeaveTime != _1.LeaveTime)
		{
			return false;
		}
		if (TogetherLeave != _1.TogetherLeave)
		{
			return false;
		}
		if (SelectAnswer1 != _1.SelectAnswer1)
		{
			return false;
		}
		if (SelectAnswer2 != _1.SelectAnswer2)
		{
			return false;
		}
		if (SelectAnswer3 != _1.SelectAnswer3)
		{
			return false;
		}
		if (SelectOne2Dialog != _1.SelectOne2Dialog)
		{
			return false;
		}
		if (SelectTwo2Dialog != _1.SelectTwo2Dialog)
		{
			return false;
		}
		if (SelectThree2Dialog != _1.SelectThree2Dialog)
		{
			return false;
		}
		if (canSkip != _1.canSkip)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (NextDialog_ID != 0)
		{
			num ^= NextDialog_ID.GetHashCode();
		}
		if (FrameType != 0)
		{
			num ^= FrameType.GetHashCode();
		}
		if (FrameEnterType != 0)
		{
			num ^= FrameEnterType.GetHashCode();
		}
		if (PlaceName.Length != 0)
		{
			num ^= PlaceName.GetHashCode();
		}
		if (CharName.Length != 0)
		{
			num ^= CharName.GetHashCode();
		}
		if (CharImage_ID != 0)
		{
			num ^= CharImage_ID.GetHashCode();
		}
		if (Position != 0)
		{
			num ^= Position.GetHashCode();
		}
		if (EnterType != 0)
		{
			num ^= EnterType.GetHashCode();
		}
		if (BGM.Length != 0)
		{
			num ^= BGM.GetHashCode();
		}
		if (LeaveType != 0)
		{
			num ^= LeaveType.GetHashCode();
		}
		if (PreAnimation.Length != 0)
		{
			num ^= PreAnimation.GetHashCode();
		}
		if (PreFacialAnimation.Length != 0)
		{
			num ^= PreFacialAnimation.GetHashCode();
		}
		if (IdleAnimation.Length != 0)
		{
			num ^= IdleAnimation.GetHashCode();
		}
		if (IdleFacialAnimation.Length != 0)
		{
			num ^= IdleFacialAnimation.GetHashCode();
		}
		if (Background.Length != 0)
		{
			num ^= Background.GetHashCode();
		}
		if (BackgroundImage.Length != 0)
		{
			num ^= BackgroundImage.GetHashCode();
		}
		if (BackgroundX != 0)
		{
			num ^= BackgroundX.GetHashCode();
		}
		if (BackgroundAnimationType.Length != 0)
		{
			num ^= BackgroundAnimationType.GetHashCode();
		}
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
		}
		if (Words.Length != 0)
		{
			num ^= Words.GetHashCode();
		}
		num ^= BeforeEnterEffectGroup1_.GetHashCode();
		num ^= BeforeEnterEffectGroup2_.GetHashCode();
		num ^= BeforeEnterEffectGroup3_.GetHashCode();
		if (BeforeEnterInsertEffect != 0)
		{
			num ^= BeforeEnterInsertEffect.GetHashCode();
		}
		num ^= BeforeTalkEffectGroup1_.GetHashCode();
		num ^= BeforeTalkEffectGroup2_.GetHashCode();
		num ^= BeforeTalkEffectGroup3_.GetHashCode();
		if (BeforeTalkInsertEffect != 0)
		{
			num ^= BeforeTalkInsertEffect.GetHashCode();
		}
		num ^= AfterTalkEffectGroup1_.GetHashCode();
		num ^= AfterTalkEffectGroup2_.GetHashCode();
		num ^= AfterTalkEffectGroup3_.GetHashCode();
		if (AfterTalkInsertEffect != 0)
		{
			num ^= AfterTalkInsertEffect.GetHashCode();
		}
		if (LeaveTime != 0)
		{
			num ^= LeaveTime.GetHashCode();
		}
		if (TogetherLeave)
		{
			num ^= TogetherLeave.GetHashCode();
		}
		if (SelectAnswer1.Length != 0)
		{
			num ^= SelectAnswer1.GetHashCode();
		}
		if (SelectAnswer2.Length != 0)
		{
			num ^= SelectAnswer2.GetHashCode();
		}
		if (SelectAnswer3.Length != 0)
		{
			num ^= SelectAnswer3.GetHashCode();
		}
		if (SelectOne2Dialog != 0)
		{
			num ^= SelectOne2Dialog.GetHashCode();
		}
		if (SelectTwo2Dialog != 0)
		{
			num ^= SelectTwo2Dialog.GetHashCode();
		}
		if (SelectThree2Dialog != 0)
		{
			num ^= SelectThree2Dialog.GetHashCode();
		}
		if (canSkip)
		{
			num ^= canSkip.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (NextDialog_ID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NextDialog_ID);
		}
		if (FrameType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FrameType);
		}
		if (FrameEnterType != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FrameEnterType);
		}
		if (PlaceName.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(PlaceName);
		}
		if (CharName.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(CharName);
		}
		if (CharImage_ID != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CharImage_ID);
		}
		if (Position != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Position);
		}
		if (EnterType != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(EnterType);
		}
		if (BGM.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(BGM);
		}
		if (LeaveType != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(LeaveType);
		}
		if (PreAnimation.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(PreAnimation);
		}
		if (PreFacialAnimation.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(PreFacialAnimation);
		}
		if (IdleAnimation.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(IdleAnimation);
		}
		if (IdleFacialAnimation.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(IdleFacialAnimation);
		}
		if (Background.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(Background);
		}
		if (BackgroundImage.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(BackgroundImage);
		}
		if (BackgroundX != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(BackgroundX);
		}
		if (BackgroundAnimationType.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(BackgroundAnimationType);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(Voice);
		}
		if (Words.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(Words);
		}
		BeforeEnterEffectGroup1_.WriteTo(_1, _repeated_BeforeEnterEffectGroup1_codec);
		BeforeEnterEffectGroup2_.WriteTo(_1, _repeated_BeforeEnterEffectGroup2_codec);
		BeforeEnterEffectGroup3_.WriteTo(_1, _repeated_BeforeEnterEffectGroup3_codec);
		if (BeforeEnterInsertEffect != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(BeforeEnterInsertEffect);
		}
		BeforeTalkEffectGroup1_.WriteTo(_1, _repeated_BeforeTalkEffectGroup1_codec);
		BeforeTalkEffectGroup2_.WriteTo(_1, _repeated_BeforeTalkEffectGroup2_codec);
		BeforeTalkEffectGroup3_.WriteTo(_1, _repeated_BeforeTalkEffectGroup3_codec);
		if (BeforeTalkInsertEffect != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(BeforeTalkInsertEffect);
		}
		AfterTalkEffectGroup1_.WriteTo(_1, _repeated_AfterTalkEffectGroup1_codec);
		AfterTalkEffectGroup2_.WriteTo(_1, _repeated_AfterTalkEffectGroup2_codec);
		AfterTalkEffectGroup3_.WriteTo(_1, _repeated_AfterTalkEffectGroup3_codec);
		if (AfterTalkInsertEffect != 0)
		{
			_1.WriteRawTag(152, 2);
			_1.WriteInt32(AfterTalkInsertEffect);
		}
		if (LeaveTime != 0)
		{
			_1.WriteRawTag(160, 2);
			_1.WriteInt32(LeaveTime);
		}
		if (TogetherLeave)
		{
			_1.WriteRawTag(168, 2);
			_1.WriteBool(TogetherLeave);
		}
		if (SelectAnswer1.Length != 0)
		{
			_1.WriteRawTag(178, 2);
			_1.WriteString(SelectAnswer1);
		}
		if (SelectAnswer2.Length != 0)
		{
			_1.WriteRawTag(186, 2);
			_1.WriteString(SelectAnswer2);
		}
		if (SelectAnswer3.Length != 0)
		{
			_1.WriteRawTag(194, 2);
			_1.WriteString(SelectAnswer3);
		}
		if (SelectOne2Dialog != 0)
		{
			_1.WriteRawTag(200, 2);
			_1.WriteInt32(SelectOne2Dialog);
		}
		if (SelectTwo2Dialog != 0)
		{
			_1.WriteRawTag(208, 2);
			_1.WriteInt32(SelectTwo2Dialog);
		}
		if (SelectThree2Dialog != 0)
		{
			_1.WriteRawTag(216, 2);
			_1.WriteInt32(SelectThree2Dialog);
		}
		if (canSkip)
		{
			_1.WriteRawTag(224, 2);
			_1.WriteBool(canSkip);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (NextDialog_ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextDialog_ID);
		}
		if (FrameType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameType);
		}
		if (FrameEnterType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameEnterType);
		}
		if (PlaceName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlaceName);
		}
		if (CharName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CharName);
		}
		if (CharImage_ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharImage_ID);
		}
		if (Position != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Position);
		}
		if (EnterType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnterType);
		}
		if (BGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGM);
		}
		if (LeaveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeaveType);
		}
		if (PreAnimation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PreAnimation);
		}
		if (PreFacialAnimation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PreFacialAnimation);
		}
		if (IdleAnimation.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IdleAnimation);
		}
		if (IdleFacialAnimation.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IdleFacialAnimation);
		}
		if (Background.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Background);
		}
		if (BackgroundImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BackgroundImage);
		}
		if (BackgroundX != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BackgroundX);
		}
		if (BackgroundAnimationType.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BackgroundAnimationType);
		}
		if (Voice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Voice);
		}
		if (Words.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Words);
		}
		num += BeforeEnterEffectGroup1_.CalculateSize(_repeated_BeforeEnterEffectGroup1_codec);
		num += BeforeEnterEffectGroup2_.CalculateSize(_repeated_BeforeEnterEffectGroup2_codec);
		num += BeforeEnterEffectGroup3_.CalculateSize(_repeated_BeforeEnterEffectGroup3_codec);
		if (BeforeEnterInsertEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BeforeEnterInsertEffect);
		}
		num += BeforeTalkEffectGroup1_.CalculateSize(_repeated_BeforeTalkEffectGroup1_codec);
		num += BeforeTalkEffectGroup2_.CalculateSize(_repeated_BeforeTalkEffectGroup2_codec);
		num += BeforeTalkEffectGroup3_.CalculateSize(_repeated_BeforeTalkEffectGroup3_codec);
		if (BeforeTalkInsertEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BeforeTalkInsertEffect);
		}
		num += AfterTalkEffectGroup1_.CalculateSize(_repeated_AfterTalkEffectGroup1_codec);
		num += AfterTalkEffectGroup2_.CalculateSize(_repeated_AfterTalkEffectGroup2_codec);
		num += AfterTalkEffectGroup3_.CalculateSize(_repeated_AfterTalkEffectGroup3_codec);
		if (AfterTalkInsertEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AfterTalkInsertEffect);
		}
		if (LeaveTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LeaveTime);
		}
		if (TogetherLeave)
		{
			num += 3;
		}
		if (SelectAnswer1.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SelectAnswer1);
		}
		if (SelectAnswer2.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SelectAnswer2);
		}
		if (SelectAnswer3.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SelectAnswer3);
		}
		if (SelectOne2Dialog != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SelectOne2Dialog);
		}
		if (SelectTwo2Dialog != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SelectTwo2Dialog);
		}
		if (SelectThree2Dialog != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SelectThree2Dialog);
		}
		if (canSkip)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAvgInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.NextDialog_ID != 0)
		{
			NextDialog_ID = _1.NextDialog_ID;
		}
		if (_1.FrameType != 0)
		{
			FrameType = _1.FrameType;
		}
		if (_1.FrameEnterType != 0)
		{
			FrameEnterType = _1.FrameEnterType;
		}
		if (_1.PlaceName.Length != 0)
		{
			PlaceName = _1.PlaceName;
		}
		if (_1.CharName.Length != 0)
		{
			CharName = _1.CharName;
		}
		if (_1.CharImage_ID != 0)
		{
			CharImage_ID = _1.CharImage_ID;
		}
		if (_1.Position != 0)
		{
			Position = _1.Position;
		}
		if (_1.EnterType != 0)
		{
			EnterType = _1.EnterType;
		}
		if (_1.BGM.Length != 0)
		{
			BGM = _1.BGM;
		}
		if (_1.LeaveType != 0)
		{
			LeaveType = _1.LeaveType;
		}
		if (_1.PreAnimation.Length != 0)
		{
			PreAnimation = _1.PreAnimation;
		}
		if (_1.PreFacialAnimation.Length != 0)
		{
			PreFacialAnimation = _1.PreFacialAnimation;
		}
		if (_1.IdleAnimation.Length != 0)
		{
			IdleAnimation = _1.IdleAnimation;
		}
		if (_1.IdleFacialAnimation.Length != 0)
		{
			IdleFacialAnimation = _1.IdleFacialAnimation;
		}
		if (_1.Background.Length != 0)
		{
			Background = _1.Background;
		}
		if (_1.BackgroundImage.Length != 0)
		{
			BackgroundImage = _1.BackgroundImage;
		}
		if (_1.BackgroundX != 0)
		{
			BackgroundX = _1.BackgroundX;
		}
		if (_1.BackgroundAnimationType.Length != 0)
		{
			BackgroundAnimationType = _1.BackgroundAnimationType;
		}
		if (_1.Voice.Length != 0)
		{
			Voice = _1.Voice;
		}
		if (_1.Words.Length != 0)
		{
			Words = _1.Words;
		}
		if (BeforeEnterEffectGroup1_ == CommonFields.DefaultInts)
		{
			BeforeEnterEffectGroup1_ = CommonFields.TempInts;
			BeforeEnterEffectGroup1_.Add(_1.BeforeEnterEffectGroup1_);
			if (BeforeEnterEffectGroup1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BeforeEnterEffectGroup1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BeforeEnterEffectGroup1_.Add(_1.BeforeEnterEffectGroup1_);
		}
		if (BeforeEnterEffectGroup2_ == CommonFields.DefaultInts)
		{
			BeforeEnterEffectGroup2_ = CommonFields.TempInts;
			BeforeEnterEffectGroup2_.Add(_1.BeforeEnterEffectGroup2_);
			if (BeforeEnterEffectGroup2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BeforeEnterEffectGroup2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BeforeEnterEffectGroup2_.Add(_1.BeforeEnterEffectGroup2_);
		}
		if (BeforeEnterEffectGroup3_ == CommonFields.DefaultInts)
		{
			BeforeEnterEffectGroup3_ = CommonFields.TempInts;
			BeforeEnterEffectGroup3_.Add(_1.BeforeEnterEffectGroup3_);
			if (BeforeEnterEffectGroup3_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BeforeEnterEffectGroup3_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BeforeEnterEffectGroup3_.Add(_1.BeforeEnterEffectGroup3_);
		}
		if (_1.BeforeEnterInsertEffect != 0)
		{
			BeforeEnterInsertEffect = _1.BeforeEnterInsertEffect;
		}
		if (BeforeTalkEffectGroup1_ == CommonFields.DefaultInts)
		{
			BeforeTalkEffectGroup1_ = CommonFields.TempInts;
			BeforeTalkEffectGroup1_.Add(_1.BeforeTalkEffectGroup1_);
			if (BeforeTalkEffectGroup1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BeforeTalkEffectGroup1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BeforeTalkEffectGroup1_.Add(_1.BeforeTalkEffectGroup1_);
		}
		if (BeforeTalkEffectGroup2_ == CommonFields.DefaultInts)
		{
			BeforeTalkEffectGroup2_ = CommonFields.TempInts;
			BeforeTalkEffectGroup2_.Add(_1.BeforeTalkEffectGroup2_);
			if (BeforeTalkEffectGroup2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BeforeTalkEffectGroup2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BeforeTalkEffectGroup2_.Add(_1.BeforeTalkEffectGroup2_);
		}
		if (BeforeTalkEffectGroup3_ == CommonFields.DefaultInts)
		{
			BeforeTalkEffectGroup3_ = CommonFields.TempInts;
			BeforeTalkEffectGroup3_.Add(_1.BeforeTalkEffectGroup3_);
			if (BeforeTalkEffectGroup3_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BeforeTalkEffectGroup3_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BeforeTalkEffectGroup3_.Add(_1.BeforeTalkEffectGroup3_);
		}
		if (_1.BeforeTalkInsertEffect != 0)
		{
			BeforeTalkInsertEffect = _1.BeforeTalkInsertEffect;
		}
		if (AfterTalkEffectGroup1_ == CommonFields.DefaultInts)
		{
			AfterTalkEffectGroup1_ = CommonFields.TempInts;
			AfterTalkEffectGroup1_.Add(_1.AfterTalkEffectGroup1_);
			if (AfterTalkEffectGroup1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AfterTalkEffectGroup1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AfterTalkEffectGroup1_.Add(_1.AfterTalkEffectGroup1_);
		}
		if (AfterTalkEffectGroup2_ == CommonFields.DefaultInts)
		{
			AfterTalkEffectGroup2_ = CommonFields.TempInts;
			AfterTalkEffectGroup2_.Add(_1.AfterTalkEffectGroup2_);
			if (AfterTalkEffectGroup2_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AfterTalkEffectGroup2_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AfterTalkEffectGroup2_.Add(_1.AfterTalkEffectGroup2_);
		}
		if (AfterTalkEffectGroup3_ == CommonFields.DefaultInts)
		{
			AfterTalkEffectGroup3_ = CommonFields.TempInts;
			AfterTalkEffectGroup3_.Add(_1.AfterTalkEffectGroup3_);
			if (AfterTalkEffectGroup3_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AfterTalkEffectGroup3_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AfterTalkEffectGroup3_.Add(_1.AfterTalkEffectGroup3_);
		}
		if (_1.AfterTalkInsertEffect != 0)
		{
			AfterTalkInsertEffect = _1.AfterTalkInsertEffect;
		}
		if (_1.LeaveTime != 0)
		{
			LeaveTime = _1.LeaveTime;
		}
		if (_1.TogetherLeave)
		{
			TogetherLeave = _1.TogetherLeave;
		}
		if (_1.SelectAnswer1.Length != 0)
		{
			SelectAnswer1 = _1.SelectAnswer1;
		}
		if (_1.SelectAnswer2.Length != 0)
		{
			SelectAnswer2 = _1.SelectAnswer2;
		}
		if (_1.SelectAnswer3.Length != 0)
		{
			SelectAnswer3 = _1.SelectAnswer3;
		}
		if (_1.SelectOne2Dialog != 0)
		{
			SelectOne2Dialog = _1.SelectOne2Dialog;
		}
		if (_1.SelectTwo2Dialog != 0)
		{
			SelectTwo2Dialog = _1.SelectTwo2Dialog;
		}
		if (_1.SelectThree2Dialog != 0)
		{
			SelectThree2Dialog = _1.SelectThree2Dialog;
		}
		if (_1.canSkip)
		{
			canSkip = _1.canSkip;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				NextDialog_ID = _1.ReadInt32();
				break;
			case 40u:
				FrameType = _1.ReadInt32();
				break;
			case 48u:
				FrameEnterType = _1.ReadInt32();
				break;
			case 58u:
				PlaceName = string.Intern(_1.ReadString());
				break;
			case 66u:
				CharName = string.Intern(_1.ReadString());
				break;
			case 72u:
				CharImage_ID = _1.ReadInt32();
				break;
			case 80u:
				Position = _1.ReadInt32();
				break;
			case 88u:
				EnterType = _1.ReadInt32();
				break;
			case 98u:
				BGM = string.Intern(_1.ReadString());
				break;
			case 104u:
				LeaveType = _1.ReadInt32();
				break;
			case 114u:
				PreAnimation = string.Intern(_1.ReadString());
				break;
			case 122u:
				PreFacialAnimation = string.Intern(_1.ReadString());
				break;
			case 130u:
				IdleAnimation = string.Intern(_1.ReadString());
				break;
			case 138u:
				IdleFacialAnimation = string.Intern(_1.ReadString());
				break;
			case 146u:
				Background = string.Intern(_1.ReadString());
				break;
			case 154u:
				BackgroundImage = string.Intern(_1.ReadString());
				break;
			case 160u:
				BackgroundX = _1.ReadInt32();
				break;
			case 170u:
				BackgroundAnimationType = string.Intern(_1.ReadString());
				break;
			case 178u:
				Voice = string.Intern(_1.ReadString());
				break;
			case 186u:
				Words = string.Intern(_1.ReadString());
				break;
			case 192u:
			case 194u:
				if (BeforeEnterEffectGroup1_ == CommonFields.DefaultInts)
				{
					BeforeEnterEffectGroup1_ = CommonFields.TempInts;
					BeforeEnterEffectGroup1_.AddEntriesFrom(_1, _repeated_BeforeEnterEffectGroup1_codec);
					if (BeforeEnterEffectGroup1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BeforeEnterEffectGroup1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BeforeEnterEffectGroup1_.AddEntriesFrom(_1, _repeated_BeforeEnterEffectGroup1_codec);
				}
				break;
			case 200u:
			case 202u:
				if (BeforeEnterEffectGroup2_ == CommonFields.DefaultInts)
				{
					BeforeEnterEffectGroup2_ = CommonFields.TempInts;
					BeforeEnterEffectGroup2_.AddEntriesFrom(_1, _repeated_BeforeEnterEffectGroup2_codec);
					if (BeforeEnterEffectGroup2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BeforeEnterEffectGroup2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BeforeEnterEffectGroup2_.AddEntriesFrom(_1, _repeated_BeforeEnterEffectGroup2_codec);
				}
				break;
			case 208u:
			case 210u:
				if (BeforeEnterEffectGroup3_ == CommonFields.DefaultInts)
				{
					BeforeEnterEffectGroup3_ = CommonFields.TempInts;
					BeforeEnterEffectGroup3_.AddEntriesFrom(_1, _repeated_BeforeEnterEffectGroup3_codec);
					if (BeforeEnterEffectGroup3_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BeforeEnterEffectGroup3_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BeforeEnterEffectGroup3_.AddEntriesFrom(_1, _repeated_BeforeEnterEffectGroup3_codec);
				}
				break;
			case 216u:
				BeforeEnterInsertEffect = _1.ReadInt32();
				break;
			case 224u:
			case 226u:
				if (BeforeTalkEffectGroup1_ == CommonFields.DefaultInts)
				{
					BeforeTalkEffectGroup1_ = CommonFields.TempInts;
					BeforeTalkEffectGroup1_.AddEntriesFrom(_1, _repeated_BeforeTalkEffectGroup1_codec);
					if (BeforeTalkEffectGroup1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BeforeTalkEffectGroup1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BeforeTalkEffectGroup1_.AddEntriesFrom(_1, _repeated_BeforeTalkEffectGroup1_codec);
				}
				break;
			case 232u:
			case 234u:
				if (BeforeTalkEffectGroup2_ == CommonFields.DefaultInts)
				{
					BeforeTalkEffectGroup2_ = CommonFields.TempInts;
					BeforeTalkEffectGroup2_.AddEntriesFrom(_1, _repeated_BeforeTalkEffectGroup2_codec);
					if (BeforeTalkEffectGroup2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BeforeTalkEffectGroup2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BeforeTalkEffectGroup2_.AddEntriesFrom(_1, _repeated_BeforeTalkEffectGroup2_codec);
				}
				break;
			case 240u:
			case 242u:
				if (BeforeTalkEffectGroup3_ == CommonFields.DefaultInts)
				{
					BeforeTalkEffectGroup3_ = CommonFields.TempInts;
					BeforeTalkEffectGroup3_.AddEntriesFrom(_1, _repeated_BeforeTalkEffectGroup3_codec);
					if (BeforeTalkEffectGroup3_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BeforeTalkEffectGroup3_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BeforeTalkEffectGroup3_.AddEntriesFrom(_1, _repeated_BeforeTalkEffectGroup3_codec);
				}
				break;
			case 248u:
				BeforeTalkInsertEffect = _1.ReadInt32();
				break;
			case 256u:
			case 258u:
				if (AfterTalkEffectGroup1_ == CommonFields.DefaultInts)
				{
					AfterTalkEffectGroup1_ = CommonFields.TempInts;
					AfterTalkEffectGroup1_.AddEntriesFrom(_1, _repeated_AfterTalkEffectGroup1_codec);
					if (AfterTalkEffectGroup1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AfterTalkEffectGroup1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AfterTalkEffectGroup1_.AddEntriesFrom(_1, _repeated_AfterTalkEffectGroup1_codec);
				}
				break;
			case 264u:
			case 266u:
				if (AfterTalkEffectGroup2_ == CommonFields.DefaultInts)
				{
					AfterTalkEffectGroup2_ = CommonFields.TempInts;
					AfterTalkEffectGroup2_.AddEntriesFrom(_1, _repeated_AfterTalkEffectGroup2_codec);
					if (AfterTalkEffectGroup2_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AfterTalkEffectGroup2_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AfterTalkEffectGroup2_.AddEntriesFrom(_1, _repeated_AfterTalkEffectGroup2_codec);
				}
				break;
			case 272u:
			case 274u:
				if (AfterTalkEffectGroup3_ == CommonFields.DefaultInts)
				{
					AfterTalkEffectGroup3_ = CommonFields.TempInts;
					AfterTalkEffectGroup3_.AddEntriesFrom(_1, _repeated_AfterTalkEffectGroup3_codec);
					if (AfterTalkEffectGroup3_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AfterTalkEffectGroup3_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AfterTalkEffectGroup3_.AddEntriesFrom(_1, _repeated_AfterTalkEffectGroup3_codec);
				}
				break;
			case 280u:
				AfterTalkInsertEffect = _1.ReadInt32();
				break;
			case 288u:
				LeaveTime = _1.ReadInt32();
				break;
			case 296u:
				TogetherLeave = _1.ReadBool();
				break;
			case 306u:
				SelectAnswer1 = string.Intern(_1.ReadString());
				break;
			case 314u:
				SelectAnswer2 = string.Intern(_1.ReadString());
				break;
			case 322u:
				SelectAnswer3 = string.Intern(_1.ReadString());
				break;
			case 328u:
				SelectOne2Dialog = _1.ReadInt32();
				break;
			case 336u:
				SelectTwo2Dialog = _1.ReadInt32();
				break;
			case 344u:
				SelectThree2Dialog = _1.ReadInt32();
				break;
			case 352u:
				canSkip = _1.ReadBool();
				break;
			}
		}
	}
}
