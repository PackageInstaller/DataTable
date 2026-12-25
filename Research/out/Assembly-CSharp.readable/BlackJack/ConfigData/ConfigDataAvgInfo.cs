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
	public ConfigDataAvgInfo(ConfigDataAvgInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		NextDialog_ID_ = p1.NextDialog_ID_;
		FrameType_ = p1.FrameType_;
		FrameEnterType_ = p1.FrameEnterType_;
		PlaceName_ = p1.PlaceName_;
		CharName_ = p1.CharName_;
		CharImage_ID_ = p1.CharImage_ID_;
		Position_ = p1.Position_;
		EnterType_ = p1.EnterType_;
		BGM_ = p1.BGM_;
		LeaveType_ = p1.LeaveType_;
		PreAnimation_ = p1.PreAnimation_;
		PreFacialAnimation_ = p1.PreFacialAnimation_;
		IdleAnimation_ = p1.IdleAnimation_;
		IdleFacialAnimation_ = p1.IdleFacialAnimation_;
		Background_ = p1.Background_;
		BackgroundImage_ = p1.BackgroundImage_;
		BackgroundX_ = p1.BackgroundX_;
		BackgroundAnimationType_ = p1.BackgroundAnimationType_;
		Voice_ = p1.Voice_;
		Words_ = p1.Words_;
		BeforeEnterEffectGroup1_ = p1.BeforeEnterEffectGroup1_.Clone();
		BeforeEnterEffectGroup2_ = p1.BeforeEnterEffectGroup2_.Clone();
		BeforeEnterEffectGroup3_ = p1.BeforeEnterEffectGroup3_.Clone();
		BeforeEnterInsertEffect_ = p1.BeforeEnterInsertEffect_;
		BeforeTalkEffectGroup1_ = p1.BeforeTalkEffectGroup1_.Clone();
		BeforeTalkEffectGroup2_ = p1.BeforeTalkEffectGroup2_.Clone();
		BeforeTalkEffectGroup3_ = p1.BeforeTalkEffectGroup3_.Clone();
		BeforeTalkInsertEffect_ = p1.BeforeTalkInsertEffect_;
		AfterTalkEffectGroup1_ = p1.AfterTalkEffectGroup1_.Clone();
		AfterTalkEffectGroup2_ = p1.AfterTalkEffectGroup2_.Clone();
		AfterTalkEffectGroup3_ = p1.AfterTalkEffectGroup3_.Clone();
		AfterTalkInsertEffect_ = p1.AfterTalkInsertEffect_;
		LeaveTime_ = p1.LeaveTime_;
		TogetherLeave_ = p1.TogetherLeave_;
		SelectAnswer1_ = p1.SelectAnswer1_;
		SelectAnswer2_ = p1.SelectAnswer2_;
		SelectAnswer3_ = p1.SelectAnswer3_;
		SelectOne2Dialog_ = p1.SelectOne2Dialog_;
		SelectTwo2Dialog_ = p1.SelectTwo2Dialog_;
		SelectThree2Dialog_ = p1.SelectThree2Dialog_;
		canSkip_ = p1.canSkip_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAvgInfo Clone()
	{
		return new ConfigDataAvgInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAvgInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAvgInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (NextDialog_ID != p1.NextDialog_ID)
		{
			return false;
		}
		if (FrameType != p1.FrameType)
		{
			return false;
		}
		if (FrameEnterType != p1.FrameEnterType)
		{
			return false;
		}
		if (PlaceName != p1.PlaceName)
		{
			return false;
		}
		if (CharName != p1.CharName)
		{
			return false;
		}
		if (CharImage_ID != p1.CharImage_ID)
		{
			return false;
		}
		if (Position != p1.Position)
		{
			return false;
		}
		if (EnterType != p1.EnterType)
		{
			return false;
		}
		if (BGM != p1.BGM)
		{
			return false;
		}
		if (LeaveType != p1.LeaveType)
		{
			return false;
		}
		if (PreAnimation != p1.PreAnimation)
		{
			return false;
		}
		if (PreFacialAnimation != p1.PreFacialAnimation)
		{
			return false;
		}
		if (IdleAnimation != p1.IdleAnimation)
		{
			return false;
		}
		if (IdleFacialAnimation != p1.IdleFacialAnimation)
		{
			return false;
		}
		if (Background != p1.Background)
		{
			return false;
		}
		if (BackgroundImage != p1.BackgroundImage)
		{
			return false;
		}
		if (BackgroundX != p1.BackgroundX)
		{
			return false;
		}
		if (BackgroundAnimationType != p1.BackgroundAnimationType)
		{
			return false;
		}
		if (Voice != p1.Voice)
		{
			return false;
		}
		if (Words != p1.Words)
		{
			return false;
		}
		if (!BeforeEnterEffectGroup1_.Equals(p1.BeforeEnterEffectGroup1_))
		{
			return false;
		}
		if (!BeforeEnterEffectGroup2_.Equals(p1.BeforeEnterEffectGroup2_))
		{
			return false;
		}
		if (!BeforeEnterEffectGroup3_.Equals(p1.BeforeEnterEffectGroup3_))
		{
			return false;
		}
		if (BeforeEnterInsertEffect != p1.BeforeEnterInsertEffect)
		{
			return false;
		}
		if (!BeforeTalkEffectGroup1_.Equals(p1.BeforeTalkEffectGroup1_))
		{
			return false;
		}
		if (!BeforeTalkEffectGroup2_.Equals(p1.BeforeTalkEffectGroup2_))
		{
			return false;
		}
		if (!BeforeTalkEffectGroup3_.Equals(p1.BeforeTalkEffectGroup3_))
		{
			return false;
		}
		if (BeforeTalkInsertEffect != p1.BeforeTalkInsertEffect)
		{
			return false;
		}
		if (!AfterTalkEffectGroup1_.Equals(p1.AfterTalkEffectGroup1_))
		{
			return false;
		}
		if (!AfterTalkEffectGroup2_.Equals(p1.AfterTalkEffectGroup2_))
		{
			return false;
		}
		if (!AfterTalkEffectGroup3_.Equals(p1.AfterTalkEffectGroup3_))
		{
			return false;
		}
		if (AfterTalkInsertEffect != p1.AfterTalkInsertEffect)
		{
			return false;
		}
		if (LeaveTime != p1.LeaveTime)
		{
			return false;
		}
		if (TogetherLeave != p1.TogetherLeave)
		{
			return false;
		}
		if (SelectAnswer1 != p1.SelectAnswer1)
		{
			return false;
		}
		if (SelectAnswer2 != p1.SelectAnswer2)
		{
			return false;
		}
		if (SelectAnswer3 != p1.SelectAnswer3)
		{
			return false;
		}
		if (SelectOne2Dialog != p1.SelectOne2Dialog)
		{
			return false;
		}
		if (SelectTwo2Dialog != p1.SelectTwo2Dialog)
		{
			return false;
		}
		if (SelectThree2Dialog != p1.SelectThree2Dialog)
		{
			return false;
		}
		if (canSkip != p1.canSkip)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (NextDialog_ID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NextDialog_ID);
		}
		if (FrameType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FrameType);
		}
		if (FrameEnterType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FrameEnterType);
		}
		if (PlaceName.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(PlaceName);
		}
		if (CharName.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(CharName);
		}
		if (CharImage_ID != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CharImage_ID);
		}
		if (Position != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Position);
		}
		if (EnterType != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(EnterType);
		}
		if (BGM.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(BGM);
		}
		if (LeaveType != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(LeaveType);
		}
		if (PreAnimation.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(PreAnimation);
		}
		if (PreFacialAnimation.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(PreFacialAnimation);
		}
		if (IdleAnimation.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(IdleAnimation);
		}
		if (IdleFacialAnimation.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(IdleFacialAnimation);
		}
		if (Background.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(Background);
		}
		if (BackgroundImage.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(BackgroundImage);
		}
		if (BackgroundX != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(BackgroundX);
		}
		if (BackgroundAnimationType.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(BackgroundAnimationType);
		}
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(Voice);
		}
		if (Words.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(Words);
		}
		BeforeEnterEffectGroup1_.WriteTo(p1, _repeated_BeforeEnterEffectGroup1_codec);
		BeforeEnterEffectGroup2_.WriteTo(p1, _repeated_BeforeEnterEffectGroup2_codec);
		BeforeEnterEffectGroup3_.WriteTo(p1, _repeated_BeforeEnterEffectGroup3_codec);
		if (BeforeEnterInsertEffect != 0)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteInt32(BeforeEnterInsertEffect);
		}
		BeforeTalkEffectGroup1_.WriteTo(p1, _repeated_BeforeTalkEffectGroup1_codec);
		BeforeTalkEffectGroup2_.WriteTo(p1, _repeated_BeforeTalkEffectGroup2_codec);
		BeforeTalkEffectGroup3_.WriteTo(p1, _repeated_BeforeTalkEffectGroup3_codec);
		if (BeforeTalkInsertEffect != 0)
		{
			p1.WriteRawTag(248, 1);
			p1.WriteInt32(BeforeTalkInsertEffect);
		}
		AfterTalkEffectGroup1_.WriteTo(p1, _repeated_AfterTalkEffectGroup1_codec);
		AfterTalkEffectGroup2_.WriteTo(p1, _repeated_AfterTalkEffectGroup2_codec);
		AfterTalkEffectGroup3_.WriteTo(p1, _repeated_AfterTalkEffectGroup3_codec);
		if (AfterTalkInsertEffect != 0)
		{
			p1.WriteRawTag(152, 2);
			p1.WriteInt32(AfterTalkInsertEffect);
		}
		if (LeaveTime != 0)
		{
			p1.WriteRawTag(160, 2);
			p1.WriteInt32(LeaveTime);
		}
		if (TogetherLeave)
		{
			p1.WriteRawTag(168, 2);
			p1.WriteBool(TogetherLeave);
		}
		if (SelectAnswer1.Length != 0)
		{
			p1.WriteRawTag(178, 2);
			p1.WriteString(SelectAnswer1);
		}
		if (SelectAnswer2.Length != 0)
		{
			p1.WriteRawTag(186, 2);
			p1.WriteString(SelectAnswer2);
		}
		if (SelectAnswer3.Length != 0)
		{
			p1.WriteRawTag(194, 2);
			p1.WriteString(SelectAnswer3);
		}
		if (SelectOne2Dialog != 0)
		{
			p1.WriteRawTag(200, 2);
			p1.WriteInt32(SelectOne2Dialog);
		}
		if (SelectTwo2Dialog != 0)
		{
			p1.WriteRawTag(208, 2);
			p1.WriteInt32(SelectTwo2Dialog);
		}
		if (SelectThree2Dialog != 0)
		{
			p1.WriteRawTag(216, 2);
			p1.WriteInt32(SelectThree2Dialog);
		}
		if (canSkip)
		{
			p1.WriteRawTag(224, 2);
			p1.WriteBool(canSkip);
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
	public void MergeFrom(ConfigDataAvgInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (p1.NextDialog_ID != 0)
		{
			NextDialog_ID = p1.NextDialog_ID;
		}
		if (p1.FrameType != 0)
		{
			FrameType = p1.FrameType;
		}
		if (p1.FrameEnterType != 0)
		{
			FrameEnterType = p1.FrameEnterType;
		}
		if (p1.PlaceName.Length != 0)
		{
			PlaceName = p1.PlaceName;
		}
		if (p1.CharName.Length != 0)
		{
			CharName = p1.CharName;
		}
		if (p1.CharImage_ID != 0)
		{
			CharImage_ID = p1.CharImage_ID;
		}
		if (p1.Position != 0)
		{
			Position = p1.Position;
		}
		if (p1.EnterType != 0)
		{
			EnterType = p1.EnterType;
		}
		if (p1.BGM.Length != 0)
		{
			BGM = p1.BGM;
		}
		if (p1.LeaveType != 0)
		{
			LeaveType = p1.LeaveType;
		}
		if (p1.PreAnimation.Length != 0)
		{
			PreAnimation = p1.PreAnimation;
		}
		if (p1.PreFacialAnimation.Length != 0)
		{
			PreFacialAnimation = p1.PreFacialAnimation;
		}
		if (p1.IdleAnimation.Length != 0)
		{
			IdleAnimation = p1.IdleAnimation;
		}
		if (p1.IdleFacialAnimation.Length != 0)
		{
			IdleFacialAnimation = p1.IdleFacialAnimation;
		}
		if (p1.Background.Length != 0)
		{
			Background = p1.Background;
		}
		if (p1.BackgroundImage.Length != 0)
		{
			BackgroundImage = p1.BackgroundImage;
		}
		if (p1.BackgroundX != 0)
		{
			BackgroundX = p1.BackgroundX;
		}
		if (p1.BackgroundAnimationType.Length != 0)
		{
			BackgroundAnimationType = p1.BackgroundAnimationType;
		}
		if (p1.Voice.Length != 0)
		{
			Voice = p1.Voice;
		}
		if (p1.Words.Length != 0)
		{
			Words = p1.Words;
		}
		if (BeforeEnterEffectGroup1_ == CommonFields.DefaultInts)
		{
			BeforeEnterEffectGroup1_ = CommonFields.TempInts;
			BeforeEnterEffectGroup1_.Add(p1.BeforeEnterEffectGroup1_);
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
			BeforeEnterEffectGroup1_.Add(p1.BeforeEnterEffectGroup1_);
		}
		if (BeforeEnterEffectGroup2_ == CommonFields.DefaultInts)
		{
			BeforeEnterEffectGroup2_ = CommonFields.TempInts;
			BeforeEnterEffectGroup2_.Add(p1.BeforeEnterEffectGroup2_);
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
			BeforeEnterEffectGroup2_.Add(p1.BeforeEnterEffectGroup2_);
		}
		if (BeforeEnterEffectGroup3_ == CommonFields.DefaultInts)
		{
			BeforeEnterEffectGroup3_ = CommonFields.TempInts;
			BeforeEnterEffectGroup3_.Add(p1.BeforeEnterEffectGroup3_);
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
			BeforeEnterEffectGroup3_.Add(p1.BeforeEnterEffectGroup3_);
		}
		if (p1.BeforeEnterInsertEffect != 0)
		{
			BeforeEnterInsertEffect = p1.BeforeEnterInsertEffect;
		}
		if (BeforeTalkEffectGroup1_ == CommonFields.DefaultInts)
		{
			BeforeTalkEffectGroup1_ = CommonFields.TempInts;
			BeforeTalkEffectGroup1_.Add(p1.BeforeTalkEffectGroup1_);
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
			BeforeTalkEffectGroup1_.Add(p1.BeforeTalkEffectGroup1_);
		}
		if (BeforeTalkEffectGroup2_ == CommonFields.DefaultInts)
		{
			BeforeTalkEffectGroup2_ = CommonFields.TempInts;
			BeforeTalkEffectGroup2_.Add(p1.BeforeTalkEffectGroup2_);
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
			BeforeTalkEffectGroup2_.Add(p1.BeforeTalkEffectGroup2_);
		}
		if (BeforeTalkEffectGroup3_ == CommonFields.DefaultInts)
		{
			BeforeTalkEffectGroup3_ = CommonFields.TempInts;
			BeforeTalkEffectGroup3_.Add(p1.BeforeTalkEffectGroup3_);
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
			BeforeTalkEffectGroup3_.Add(p1.BeforeTalkEffectGroup3_);
		}
		if (p1.BeforeTalkInsertEffect != 0)
		{
			BeforeTalkInsertEffect = p1.BeforeTalkInsertEffect;
		}
		if (AfterTalkEffectGroup1_ == CommonFields.DefaultInts)
		{
			AfterTalkEffectGroup1_ = CommonFields.TempInts;
			AfterTalkEffectGroup1_.Add(p1.AfterTalkEffectGroup1_);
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
			AfterTalkEffectGroup1_.Add(p1.AfterTalkEffectGroup1_);
		}
		if (AfterTalkEffectGroup2_ == CommonFields.DefaultInts)
		{
			AfterTalkEffectGroup2_ = CommonFields.TempInts;
			AfterTalkEffectGroup2_.Add(p1.AfterTalkEffectGroup2_);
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
			AfterTalkEffectGroup2_.Add(p1.AfterTalkEffectGroup2_);
		}
		if (AfterTalkEffectGroup3_ == CommonFields.DefaultInts)
		{
			AfterTalkEffectGroup3_ = CommonFields.TempInts;
			AfterTalkEffectGroup3_.Add(p1.AfterTalkEffectGroup3_);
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
			AfterTalkEffectGroup3_.Add(p1.AfterTalkEffectGroup3_);
		}
		if (p1.AfterTalkInsertEffect != 0)
		{
			AfterTalkInsertEffect = p1.AfterTalkInsertEffect;
		}
		if (p1.LeaveTime != 0)
		{
			LeaveTime = p1.LeaveTime;
		}
		if (p1.TogetherLeave)
		{
			TogetherLeave = p1.TogetherLeave;
		}
		if (p1.SelectAnswer1.Length != 0)
		{
			SelectAnswer1 = p1.SelectAnswer1;
		}
		if (p1.SelectAnswer2.Length != 0)
		{
			SelectAnswer2 = p1.SelectAnswer2;
		}
		if (p1.SelectAnswer3.Length != 0)
		{
			SelectAnswer3 = p1.SelectAnswer3;
		}
		if (p1.SelectOne2Dialog != 0)
		{
			SelectOne2Dialog = p1.SelectOne2Dialog;
		}
		if (p1.SelectTwo2Dialog != 0)
		{
			SelectTwo2Dialog = p1.SelectTwo2Dialog;
		}
		if (p1.SelectThree2Dialog != 0)
		{
			SelectThree2Dialog = p1.SelectThree2Dialog;
		}
		if (p1.canSkip)
		{
			canSkip = p1.canSkip;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				NextDialog_ID = p1.ReadInt32();
				break;
			case 40u:
				FrameType = p1.ReadInt32();
				break;
			case 48u:
				FrameEnterType = p1.ReadInt32();
				break;
			case 58u:
				PlaceName = string.Intern(p1.ReadString());
				break;
			case 66u:
				CharName = string.Intern(p1.ReadString());
				break;
			case 72u:
				CharImage_ID = p1.ReadInt32();
				break;
			case 80u:
				Position = p1.ReadInt32();
				break;
			case 88u:
				EnterType = p1.ReadInt32();
				break;
			case 98u:
				BGM = string.Intern(p1.ReadString());
				break;
			case 104u:
				LeaveType = p1.ReadInt32();
				break;
			case 114u:
				PreAnimation = string.Intern(p1.ReadString());
				break;
			case 122u:
				PreFacialAnimation = string.Intern(p1.ReadString());
				break;
			case 130u:
				IdleAnimation = string.Intern(p1.ReadString());
				break;
			case 138u:
				IdleFacialAnimation = string.Intern(p1.ReadString());
				break;
			case 146u:
				Background = string.Intern(p1.ReadString());
				break;
			case 154u:
				BackgroundImage = string.Intern(p1.ReadString());
				break;
			case 160u:
				BackgroundX = p1.ReadInt32();
				break;
			case 170u:
				BackgroundAnimationType = string.Intern(p1.ReadString());
				break;
			case 178u:
				Voice = string.Intern(p1.ReadString());
				break;
			case 186u:
				Words = string.Intern(p1.ReadString());
				break;
			case 192u:
			case 194u:
				if (BeforeEnterEffectGroup1_ == CommonFields.DefaultInts)
				{
					BeforeEnterEffectGroup1_ = CommonFields.TempInts;
					BeforeEnterEffectGroup1_.AddEntriesFrom(p1, _repeated_BeforeEnterEffectGroup1_codec);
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
					BeforeEnterEffectGroup1_.AddEntriesFrom(p1, _repeated_BeforeEnterEffectGroup1_codec);
				}
				break;
			case 200u:
			case 202u:
				if (BeforeEnterEffectGroup2_ == CommonFields.DefaultInts)
				{
					BeforeEnterEffectGroup2_ = CommonFields.TempInts;
					BeforeEnterEffectGroup2_.AddEntriesFrom(p1, _repeated_BeforeEnterEffectGroup2_codec);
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
					BeforeEnterEffectGroup2_.AddEntriesFrom(p1, _repeated_BeforeEnterEffectGroup2_codec);
				}
				break;
			case 208u:
			case 210u:
				if (BeforeEnterEffectGroup3_ == CommonFields.DefaultInts)
				{
					BeforeEnterEffectGroup3_ = CommonFields.TempInts;
					BeforeEnterEffectGroup3_.AddEntriesFrom(p1, _repeated_BeforeEnterEffectGroup3_codec);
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
					BeforeEnterEffectGroup3_.AddEntriesFrom(p1, _repeated_BeforeEnterEffectGroup3_codec);
				}
				break;
			case 216u:
				BeforeEnterInsertEffect = p1.ReadInt32();
				break;
			case 224u:
			case 226u:
				if (BeforeTalkEffectGroup1_ == CommonFields.DefaultInts)
				{
					BeforeTalkEffectGroup1_ = CommonFields.TempInts;
					BeforeTalkEffectGroup1_.AddEntriesFrom(p1, _repeated_BeforeTalkEffectGroup1_codec);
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
					BeforeTalkEffectGroup1_.AddEntriesFrom(p1, _repeated_BeforeTalkEffectGroup1_codec);
				}
				break;
			case 232u:
			case 234u:
				if (BeforeTalkEffectGroup2_ == CommonFields.DefaultInts)
				{
					BeforeTalkEffectGroup2_ = CommonFields.TempInts;
					BeforeTalkEffectGroup2_.AddEntriesFrom(p1, _repeated_BeforeTalkEffectGroup2_codec);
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
					BeforeTalkEffectGroup2_.AddEntriesFrom(p1, _repeated_BeforeTalkEffectGroup2_codec);
				}
				break;
			case 240u:
			case 242u:
				if (BeforeTalkEffectGroup3_ == CommonFields.DefaultInts)
				{
					BeforeTalkEffectGroup3_ = CommonFields.TempInts;
					BeforeTalkEffectGroup3_.AddEntriesFrom(p1, _repeated_BeforeTalkEffectGroup3_codec);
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
					BeforeTalkEffectGroup3_.AddEntriesFrom(p1, _repeated_BeforeTalkEffectGroup3_codec);
				}
				break;
			case 248u:
				BeforeTalkInsertEffect = p1.ReadInt32();
				break;
			case 256u:
			case 258u:
				if (AfterTalkEffectGroup1_ == CommonFields.DefaultInts)
				{
					AfterTalkEffectGroup1_ = CommonFields.TempInts;
					AfterTalkEffectGroup1_.AddEntriesFrom(p1, _repeated_AfterTalkEffectGroup1_codec);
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
					AfterTalkEffectGroup1_.AddEntriesFrom(p1, _repeated_AfterTalkEffectGroup1_codec);
				}
				break;
			case 264u:
			case 266u:
				if (AfterTalkEffectGroup2_ == CommonFields.DefaultInts)
				{
					AfterTalkEffectGroup2_ = CommonFields.TempInts;
					AfterTalkEffectGroup2_.AddEntriesFrom(p1, _repeated_AfterTalkEffectGroup2_codec);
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
					AfterTalkEffectGroup2_.AddEntriesFrom(p1, _repeated_AfterTalkEffectGroup2_codec);
				}
				break;
			case 272u:
			case 274u:
				if (AfterTalkEffectGroup3_ == CommonFields.DefaultInts)
				{
					AfterTalkEffectGroup3_ = CommonFields.TempInts;
					AfterTalkEffectGroup3_.AddEntriesFrom(p1, _repeated_AfterTalkEffectGroup3_codec);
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
					AfterTalkEffectGroup3_.AddEntriesFrom(p1, _repeated_AfterTalkEffectGroup3_codec);
				}
				break;
			case 280u:
				AfterTalkInsertEffect = p1.ReadInt32();
				break;
			case 288u:
				LeaveTime = p1.ReadInt32();
				break;
			case 296u:
				TogetherLeave = p1.ReadBool();
				break;
			case 306u:
				SelectAnswer1 = string.Intern(p1.ReadString());
				break;
			case 314u:
				SelectAnswer2 = string.Intern(p1.ReadString());
				break;
			case 322u:
				SelectAnswer3 = string.Intern(p1.ReadString());
				break;
			case 328u:
				SelectOne2Dialog = p1.ReadInt32();
				break;
			case 336u:
				SelectTwo2Dialog = p1.ReadInt32();
				break;
			case 344u:
				SelectThree2Dialog = p1.ReadInt32();
				break;
			case 352u:
				canSkip = p1.ReadBool();
				break;
			}
		}
	}
}
