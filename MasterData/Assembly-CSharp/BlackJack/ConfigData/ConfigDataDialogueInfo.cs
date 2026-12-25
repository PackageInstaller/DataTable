using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDialogueInfo : IMessage<ConfigDataDialogueInfo>, IMessage, IEquatable<ConfigDataDialogueInfo>, IDeepCloneable<ConfigDataDialogueInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	public List<ConfigDataDialogChooseItem> ChooseItems;

	public int FinalChooseItemCount;

	private static readonly MessageParser<ConfigDataDialogueInfo> _parser = new MessageParser<ConfigDataDialogueInfo>(() => new ConfigDataDialogueInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int NextIDFieldNumber = 4;

	private int NextID_;

	public const int FrameTypeFieldNumber = 5;

	private FrameType FrameType_;

	public const int SceneActorIdFieldNumber = 6;

	private int SceneActorId_;

	public const int BeginEventsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_BeginEvents_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> BeginEvents_ = CommonFields.DefaultInts;

	public const int EndEventsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_EndEvents_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> EndEvents_ = CommonFields.DefaultInts;

	public const int BeginAudioFieldNumber = 9;

	private string BeginAudio_ = "";

	public const int EndAudioFieldNumber = 10;

	private string EndAudio_ = "";

	public const int LeftCharImageIdFieldNumber = 11;

	private int LeftCharImageId_;

	public const int CenterCharImageIdFieldNumber = 12;

	private int CenterCharImageId_;

	public const int RightCharImageIdFieldNumber = 13;

	private int RightCharImageId_;

	public const int PositionFieldNumber = 14;

	private PositionType Position_;

	public const int BackgroundBlurFieldNumber = 15;

	private bool BackgroundBlur_;

	public const int MotionNameFieldNumber = 16;

	private string MotionName_ = "";

	public const int EmotionNameFieldNumber = 17;

	private string EmotionName_ = "";

	public const int SpineTypeFieldNumber = 18;

	private int SpineType_;

	public const int ChooseItemListFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_ChooseItemList_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> ChooseItemList_ = CommonFields.DefaultInts;

	public const int BaoMuFieldNumber = 20;

	private int BaoMu_;

	public const int BackgroundFieldNumber = 21;

	private int Background_;

	public const int VoiceFieldNumber = 22;

	private string Voice_ = "";

	public const int ExtraVoiceFieldNumber = 23;

	private string ExtraVoice_ = "";

	public const int DialogEffectFieldNumber = 24;

	private int DialogEffect_;

	public const int WordFrameShakeFieldNumber = 25;

	private bool WordFrameShake_;

	public const int NextStillDialogFieldNumber = 26;

	private bool NextStillDialog_;

	public const int ForbidSkipFieldNumber = 27;

	private bool ForbidSkip_;

	public const int SkipMessageIDFieldNumber = 28;

	private int SkipMessageID_;

	public const int PlayModeFieldNumber = 29;

	private DialogPlayMode PlayMode_;

	public const int AutoPlayDelayTimeFieldNumber = 30;

	private int AutoPlayDelayTime_;

	public const int WordsStrKeyFieldNumber = 31;

	private string WordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDialogueInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDialogueInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextID
	{
		get
		{
			return NextID_;
		}
		set
		{
			NextID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FrameType FrameType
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
	public int SceneActorId
	{
		get
		{
			return SceneActorId_;
		}
		set
		{
			SceneActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BeginEvents => BeginEvents_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EndEvents => EndEvents_;

	[DebuggerNonUserCode]
	public string BeginAudio
	{
		get
		{
			return BeginAudio_;
		}
		set
		{
			BeginAudio_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EndAudio
	{
		get
		{
			return EndAudio_;
		}
		set
		{
			EndAudio_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int LeftCharImageId
	{
		get
		{
			return LeftCharImageId_;
		}
		set
		{
			LeftCharImageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CenterCharImageId
	{
		get
		{
			return CenterCharImageId_;
		}
		set
		{
			CenterCharImageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RightCharImageId
	{
		get
		{
			return RightCharImageId_;
		}
		set
		{
			RightCharImageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PositionType Position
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
	public bool BackgroundBlur
	{
		get
		{
			return BackgroundBlur_;
		}
		set
		{
			BackgroundBlur_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MotionName
	{
		get
		{
			return MotionName_;
		}
		set
		{
			MotionName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EmotionName
	{
		get
		{
			return EmotionName_;
		}
		set
		{
			EmotionName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SpineType
	{
		get
		{
			return SpineType_;
		}
		set
		{
			SpineType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ChooseItemList => ChooseItemList_;

	[DebuggerNonUserCode]
	public int BaoMu
	{
		get
		{
			return BaoMu_;
		}
		set
		{
			BaoMu_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Background
	{
		get
		{
			return Background_;
		}
		set
		{
			Background_ = value;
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
	public string ExtraVoice
	{
		get
		{
			return ExtraVoice_;
		}
		set
		{
			ExtraVoice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DialogEffect
	{
		get
		{
			return DialogEffect_;
		}
		set
		{
			DialogEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool WordFrameShake
	{
		get
		{
			return WordFrameShake_;
		}
		set
		{
			WordFrameShake_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NextStillDialog
	{
		get
		{
			return NextStillDialog_;
		}
		set
		{
			NextStillDialog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ForbidSkip
	{
		get
		{
			return ForbidSkip_;
		}
		set
		{
			ForbidSkip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkipMessageID
	{
		get
		{
			return SkipMessageID_;
		}
		set
		{
			SkipMessageID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DialogPlayMode PlayMode
	{
		get
		{
			return PlayMode_;
		}
		set
		{
			PlayMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoPlayDelayTime
	{
		get
		{
			return AutoPlayDelayTime_;
		}
		set
		{
			AutoPlayDelayTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WordsStrKey
	{
		get
		{
			return WordsStrKey_;
		}
		set
		{
			WordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Words => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDialogueInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogueInfo(ConfigDataDialogueInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		NextID_ = p1.NextID_;
		FrameType_ = p1.FrameType_;
		SceneActorId_ = p1.SceneActorId_;
		BeginEvents_ = p1.BeginEvents_.Clone();
		EndEvents_ = p1.EndEvents_.Clone();
		BeginAudio_ = p1.BeginAudio_;
		EndAudio_ = p1.EndAudio_;
		LeftCharImageId_ = p1.LeftCharImageId_;
		CenterCharImageId_ = p1.CenterCharImageId_;
		RightCharImageId_ = p1.RightCharImageId_;
		Position_ = p1.Position_;
		BackgroundBlur_ = p1.BackgroundBlur_;
		MotionName_ = p1.MotionName_;
		EmotionName_ = p1.EmotionName_;
		SpineType_ = p1.SpineType_;
		ChooseItemList_ = p1.ChooseItemList_.Clone();
		BaoMu_ = p1.BaoMu_;
		Background_ = p1.Background_;
		Voice_ = p1.Voice_;
		ExtraVoice_ = p1.ExtraVoice_;
		DialogEffect_ = p1.DialogEffect_;
		WordFrameShake_ = p1.WordFrameShake_;
		NextStillDialog_ = p1.NextStillDialog_;
		ForbidSkip_ = p1.ForbidSkip_;
		SkipMessageID_ = p1.SkipMessageID_;
		PlayMode_ = p1.PlayMode_;
		AutoPlayDelayTime_ = p1.AutoPlayDelayTime_;
		WordsStrKey_ = p1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogueInfo Clone()
	{
		return new ConfigDataDialogueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDialogueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogueInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (NextID != p1.NextID)
		{
			return false;
		}
		if (FrameType != p1.FrameType)
		{
			return false;
		}
		if (SceneActorId != p1.SceneActorId)
		{
			return false;
		}
		if (!BeginEvents_.Equals(p1.BeginEvents_))
		{
			return false;
		}
		if (!EndEvents_.Equals(p1.EndEvents_))
		{
			return false;
		}
		if (BeginAudio != p1.BeginAudio)
		{
			return false;
		}
		if (EndAudio != p1.EndAudio)
		{
			return false;
		}
		if (LeftCharImageId != p1.LeftCharImageId)
		{
			return false;
		}
		if (CenterCharImageId != p1.CenterCharImageId)
		{
			return false;
		}
		if (RightCharImageId != p1.RightCharImageId)
		{
			return false;
		}
		if (Position != p1.Position)
		{
			return false;
		}
		if (BackgroundBlur != p1.BackgroundBlur)
		{
			return false;
		}
		if (MotionName != p1.MotionName)
		{
			return false;
		}
		if (EmotionName != p1.EmotionName)
		{
			return false;
		}
		if (SpineType != p1.SpineType)
		{
			return false;
		}
		if (!ChooseItemList_.Equals(p1.ChooseItemList_))
		{
			return false;
		}
		if (BaoMu != p1.BaoMu)
		{
			return false;
		}
		if (Background != p1.Background)
		{
			return false;
		}
		if (Voice != p1.Voice)
		{
			return false;
		}
		if (ExtraVoice != p1.ExtraVoice)
		{
			return false;
		}
		if (DialogEffect != p1.DialogEffect)
		{
			return false;
		}
		if (WordFrameShake != p1.WordFrameShake)
		{
			return false;
		}
		if (NextStillDialog != p1.NextStillDialog)
		{
			return false;
		}
		if (ForbidSkip != p1.ForbidSkip)
		{
			return false;
		}
		if (SkipMessageID != p1.SkipMessageID)
		{
			return false;
		}
		if (PlayMode != p1.PlayMode)
		{
			return false;
		}
		if (AutoPlayDelayTime != p1.AutoPlayDelayTime)
		{
			return false;
		}
		if (WordsStrKey != p1.WordsStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (NextID != 0)
		{
			num ^= NextID.GetHashCode();
		}
		if (FrameType != FrameType.FrameType_Common)
		{
			num ^= FrameType.GetHashCode();
		}
		if (SceneActorId != 0)
		{
			num ^= SceneActorId.GetHashCode();
		}
		num ^= BeginEvents_.GetHashCode();
		num ^= EndEvents_.GetHashCode();
		if (BeginAudio.Length != 0)
		{
			num ^= BeginAudio.GetHashCode();
		}
		if (EndAudio.Length != 0)
		{
			num ^= EndAudio.GetHashCode();
		}
		if (LeftCharImageId != 0)
		{
			num ^= LeftCharImageId.GetHashCode();
		}
		if (CenterCharImageId != 0)
		{
			num ^= CenterCharImageId.GetHashCode();
		}
		if (RightCharImageId != 0)
		{
			num ^= RightCharImageId.GetHashCode();
		}
		if (Position != PositionType.PositionType_vacancy)
		{
			num ^= Position.GetHashCode();
		}
		if (BackgroundBlur)
		{
			num ^= BackgroundBlur.GetHashCode();
		}
		if (MotionName.Length != 0)
		{
			num ^= MotionName.GetHashCode();
		}
		if (EmotionName.Length != 0)
		{
			num ^= EmotionName.GetHashCode();
		}
		if (SpineType != 0)
		{
			num ^= SpineType.GetHashCode();
		}
		num ^= ChooseItemList_.GetHashCode();
		if (BaoMu != 0)
		{
			num ^= BaoMu.GetHashCode();
		}
		if (Background != 0)
		{
			num ^= Background.GetHashCode();
		}
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
		}
		if (ExtraVoice.Length != 0)
		{
			num ^= ExtraVoice.GetHashCode();
		}
		if (DialogEffect != 0)
		{
			num ^= DialogEffect.GetHashCode();
		}
		if (WordFrameShake)
		{
			num ^= WordFrameShake.GetHashCode();
		}
		if (NextStillDialog)
		{
			num ^= NextStillDialog.GetHashCode();
		}
		if (ForbidSkip)
		{
			num ^= ForbidSkip.GetHashCode();
		}
		if (SkipMessageID != 0)
		{
			num ^= SkipMessageID.GetHashCode();
		}
		if (PlayMode != DialogPlayMode.DialogPlayMode_Unknow)
		{
			num ^= PlayMode.GetHashCode();
		}
		if (AutoPlayDelayTime != 0)
		{
			num ^= AutoPlayDelayTime.GetHashCode();
		}
		if (WordsStrKey.Length != 0)
		{
			num ^= WordsStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (NextID != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NextID);
		}
		if (FrameType != FrameType.FrameType_Common)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)FrameType);
		}
		if (SceneActorId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SceneActorId);
		}
		BeginEvents_.WriteTo(p1, _repeated_BeginEvents_codec);
		EndEvents_.WriteTo(p1, _repeated_EndEvents_codec);
		if (BeginAudio.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(BeginAudio);
		}
		if (EndAudio.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(EndAudio);
		}
		if (LeftCharImageId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(LeftCharImageId);
		}
		if (CenterCharImageId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CenterCharImageId);
		}
		if (RightCharImageId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(RightCharImageId);
		}
		if (Position != PositionType.PositionType_vacancy)
		{
			p1.WriteRawTag(112);
			p1.WriteEnum((int)Position);
		}
		if (BackgroundBlur)
		{
			p1.WriteRawTag(120);
			p1.WriteBool(BackgroundBlur);
		}
		if (MotionName.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(MotionName);
		}
		if (EmotionName.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(EmotionName);
		}
		if (SpineType != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(SpineType);
		}
		ChooseItemList_.WriteTo(p1, _repeated_ChooseItemList_codec);
		if (BaoMu != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(BaoMu);
		}
		if (Background != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(Background);
		}
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(Voice);
		}
		if (ExtraVoice.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(ExtraVoice);
		}
		if (DialogEffect != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(DialogEffect);
		}
		if (WordFrameShake)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteBool(WordFrameShake);
		}
		if (NextStillDialog)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteBool(NextStillDialog);
		}
		if (ForbidSkip)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteBool(ForbidSkip);
		}
		if (SkipMessageID != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(SkipMessageID);
		}
		if (PlayMode != DialogPlayMode.DialogPlayMode_Unknow)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteEnum((int)PlayMode);
		}
		if (AutoPlayDelayTime != 0)
		{
			p1.WriteRawTag(240, 1);
			p1.WriteInt32(AutoPlayDelayTime);
		}
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(250, 1);
			p1.WriteString(WordsStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (NextID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextID);
		}
		if (FrameType != FrameType.FrameType_Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FrameType);
		}
		if (SceneActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneActorId);
		}
		num += BeginEvents_.CalculateSize(_repeated_BeginEvents_codec);
		num += EndEvents_.CalculateSize(_repeated_EndEvents_codec);
		if (BeginAudio.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BeginAudio);
		}
		if (EndAudio.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EndAudio);
		}
		if (LeftCharImageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftCharImageId);
		}
		if (CenterCharImageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CenterCharImageId);
		}
		if (RightCharImageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RightCharImageId);
		}
		if (Position != PositionType.PositionType_vacancy)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Position);
		}
		if (BackgroundBlur)
		{
			num += 2;
		}
		if (MotionName.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MotionName);
		}
		if (EmotionName.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(EmotionName);
		}
		if (SpineType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SpineType);
		}
		num += ChooseItemList_.CalculateSize(_repeated_ChooseItemList_codec);
		if (BaoMu != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BaoMu);
		}
		if (Background != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Background);
		}
		if (Voice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Voice);
		}
		if (ExtraVoice.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ExtraVoice);
		}
		if (DialogEffect != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogEffect);
		}
		if (WordFrameShake)
		{
			num += 3;
		}
		if (NextStillDialog)
		{
			num += 3;
		}
		if (ForbidSkip)
		{
			num += 3;
		}
		if (SkipMessageID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkipMessageID);
		}
		if (PlayMode != DialogPlayMode.DialogPlayMode_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)PlayMode);
		}
		if (AutoPlayDelayTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AutoPlayDelayTime);
		}
		if (WordsStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(WordsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDialogueInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.NextID != 0)
		{
			NextID = p1.NextID;
		}
		if (p1.FrameType != FrameType.FrameType_Common)
		{
			FrameType = p1.FrameType;
		}
		if (p1.SceneActorId != 0)
		{
			SceneActorId = p1.SceneActorId;
		}
		if (BeginEvents_ == CommonFields.DefaultInts)
		{
			BeginEvents_ = CommonFields.TempInts;
			BeginEvents_.Add(p1.BeginEvents_);
			if (BeginEvents_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BeginEvents_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BeginEvents_.Add(p1.BeginEvents_);
		}
		if (EndEvents_ == CommonFields.DefaultInts)
		{
			EndEvents_ = CommonFields.TempInts;
			EndEvents_.Add(p1.EndEvents_);
			if (EndEvents_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EndEvents_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EndEvents_.Add(p1.EndEvents_);
		}
		if (p1.BeginAudio.Length != 0)
		{
			BeginAudio = p1.BeginAudio;
		}
		if (p1.EndAudio.Length != 0)
		{
			EndAudio = p1.EndAudio;
		}
		if (p1.LeftCharImageId != 0)
		{
			LeftCharImageId = p1.LeftCharImageId;
		}
		if (p1.CenterCharImageId != 0)
		{
			CenterCharImageId = p1.CenterCharImageId;
		}
		if (p1.RightCharImageId != 0)
		{
			RightCharImageId = p1.RightCharImageId;
		}
		if (p1.Position != PositionType.PositionType_vacancy)
		{
			Position = p1.Position;
		}
		if (p1.BackgroundBlur)
		{
			BackgroundBlur = p1.BackgroundBlur;
		}
		if (p1.MotionName.Length != 0)
		{
			MotionName = p1.MotionName;
		}
		if (p1.EmotionName.Length != 0)
		{
			EmotionName = p1.EmotionName;
		}
		if (p1.SpineType != 0)
		{
			SpineType = p1.SpineType;
		}
		if (ChooseItemList_ == CommonFields.DefaultInts)
		{
			ChooseItemList_ = CommonFields.TempInts;
			ChooseItemList_.Add(p1.ChooseItemList_);
			if (ChooseItemList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChooseItemList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChooseItemList_.Add(p1.ChooseItemList_);
		}
		if (p1.BaoMu != 0)
		{
			BaoMu = p1.BaoMu;
		}
		if (p1.Background != 0)
		{
			Background = p1.Background;
		}
		if (p1.Voice.Length != 0)
		{
			Voice = p1.Voice;
		}
		if (p1.ExtraVoice.Length != 0)
		{
			ExtraVoice = p1.ExtraVoice;
		}
		if (p1.DialogEffect != 0)
		{
			DialogEffect = p1.DialogEffect;
		}
		if (p1.WordFrameShake)
		{
			WordFrameShake = p1.WordFrameShake;
		}
		if (p1.NextStillDialog)
		{
			NextStillDialog = p1.NextStillDialog;
		}
		if (p1.ForbidSkip)
		{
			ForbidSkip = p1.ForbidSkip;
		}
		if (p1.SkipMessageID != 0)
		{
			SkipMessageID = p1.SkipMessageID;
		}
		if (p1.PlayMode != DialogPlayMode.DialogPlayMode_Unknow)
		{
			PlayMode = p1.PlayMode;
		}
		if (p1.AutoPlayDelayTime != 0)
		{
			AutoPlayDelayTime = p1.AutoPlayDelayTime;
		}
		if (p1.WordsStrKey.Length != 0)
		{
			WordsStrKey = p1.WordsStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				NextID = p1.ReadInt32();
				break;
			case 40u:
				FrameType_ = (FrameType)p1.ReadEnum();
				break;
			case 48u:
				SceneActorId = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (BeginEvents_ == CommonFields.DefaultInts)
				{
					BeginEvents_ = CommonFields.TempInts;
					BeginEvents_.AddEntriesFrom(p1, _repeated_BeginEvents_codec);
					if (BeginEvents_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BeginEvents_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BeginEvents_.AddEntriesFrom(p1, _repeated_BeginEvents_codec);
				}
				break;
			case 64u:
			case 66u:
				if (EndEvents_ == CommonFields.DefaultInts)
				{
					EndEvents_ = CommonFields.TempInts;
					EndEvents_.AddEntriesFrom(p1, _repeated_EndEvents_codec);
					if (EndEvents_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EndEvents_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EndEvents_.AddEntriesFrom(p1, _repeated_EndEvents_codec);
				}
				break;
			case 74u:
				BeginAudio = string.Intern(p1.ReadString());
				break;
			case 82u:
				EndAudio = string.Intern(p1.ReadString());
				break;
			case 88u:
				LeftCharImageId = p1.ReadInt32();
				break;
			case 96u:
				CenterCharImageId = p1.ReadInt32();
				break;
			case 104u:
				RightCharImageId = p1.ReadInt32();
				break;
			case 112u:
				Position_ = (PositionType)p1.ReadEnum();
				break;
			case 120u:
				BackgroundBlur = p1.ReadBool();
				break;
			case 130u:
				MotionName = string.Intern(p1.ReadString());
				break;
			case 138u:
				EmotionName = string.Intern(p1.ReadString());
				break;
			case 144u:
				SpineType = p1.ReadInt32();
				break;
			case 152u:
			case 154u:
				if (ChooseItemList_ == CommonFields.DefaultInts)
				{
					ChooseItemList_ = CommonFields.TempInts;
					ChooseItemList_.AddEntriesFrom(p1, _repeated_ChooseItemList_codec);
					if (ChooseItemList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChooseItemList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChooseItemList_.AddEntriesFrom(p1, _repeated_ChooseItemList_codec);
				}
				break;
			case 160u:
				BaoMu = p1.ReadInt32();
				break;
			case 168u:
				Background = p1.ReadInt32();
				break;
			case 178u:
				Voice = string.Intern(p1.ReadString());
				break;
			case 186u:
				ExtraVoice = string.Intern(p1.ReadString());
				break;
			case 192u:
				DialogEffect = p1.ReadInt32();
				break;
			case 200u:
				WordFrameShake = p1.ReadBool();
				break;
			case 208u:
				NextStillDialog = p1.ReadBool();
				break;
			case 216u:
				ForbidSkip = p1.ReadBool();
				break;
			case 224u:
				SkipMessageID = p1.ReadInt32();
				break;
			case 232u:
				PlayMode_ = (DialogPlayMode)p1.ReadEnum();
				break;
			case 240u:
				AutoPlayDelayTime = p1.ReadInt32();
				break;
			case 250u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
