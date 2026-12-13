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

	public string Words => ConfigDataUtils._0024kGb(WordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataDialogueInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogueInfo(ConfigDataDialogueInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		NextID_ = _1.NextID_;
		FrameType_ = _1.FrameType_;
		SceneActorId_ = _1.SceneActorId_;
		BeginEvents_ = _1.BeginEvents_.Clone();
		EndEvents_ = _1.EndEvents_.Clone();
		BeginAudio_ = _1.BeginAudio_;
		EndAudio_ = _1.EndAudio_;
		LeftCharImageId_ = _1.LeftCharImageId_;
		CenterCharImageId_ = _1.CenterCharImageId_;
		RightCharImageId_ = _1.RightCharImageId_;
		Position_ = _1.Position_;
		BackgroundBlur_ = _1.BackgroundBlur_;
		MotionName_ = _1.MotionName_;
		EmotionName_ = _1.EmotionName_;
		SpineType_ = _1.SpineType_;
		ChooseItemList_ = _1.ChooseItemList_.Clone();
		BaoMu_ = _1.BaoMu_;
		Background_ = _1.Background_;
		Voice_ = _1.Voice_;
		ExtraVoice_ = _1.ExtraVoice_;
		DialogEffect_ = _1.DialogEffect_;
		WordFrameShake_ = _1.WordFrameShake_;
		NextStillDialog_ = _1.NextStillDialog_;
		ForbidSkip_ = _1.ForbidSkip_;
		SkipMessageID_ = _1.SkipMessageID_;
		PlayMode_ = _1.PlayMode_;
		AutoPlayDelayTime_ = _1.AutoPlayDelayTime_;
		WordsStrKey_ = _1.WordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogueInfo Clone()
	{
		return new ConfigDataDialogueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDialogueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogueInfo _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (NextID != _1.NextID)
		{
			return false;
		}
		if (FrameType != _1.FrameType)
		{
			return false;
		}
		if (SceneActorId != _1.SceneActorId)
		{
			return false;
		}
		if (!BeginEvents_.Equals(_1.BeginEvents_))
		{
			return false;
		}
		if (!EndEvents_.Equals(_1.EndEvents_))
		{
			return false;
		}
		if (BeginAudio != _1.BeginAudio)
		{
			return false;
		}
		if (EndAudio != _1.EndAudio)
		{
			return false;
		}
		if (LeftCharImageId != _1.LeftCharImageId)
		{
			return false;
		}
		if (CenterCharImageId != _1.CenterCharImageId)
		{
			return false;
		}
		if (RightCharImageId != _1.RightCharImageId)
		{
			return false;
		}
		if (Position != _1.Position)
		{
			return false;
		}
		if (BackgroundBlur != _1.BackgroundBlur)
		{
			return false;
		}
		if (MotionName != _1.MotionName)
		{
			return false;
		}
		if (EmotionName != _1.EmotionName)
		{
			return false;
		}
		if (SpineType != _1.SpineType)
		{
			return false;
		}
		if (!ChooseItemList_.Equals(_1.ChooseItemList_))
		{
			return false;
		}
		if (BaoMu != _1.BaoMu)
		{
			return false;
		}
		if (Background != _1.Background)
		{
			return false;
		}
		if (Voice != _1.Voice)
		{
			return false;
		}
		if (ExtraVoice != _1.ExtraVoice)
		{
			return false;
		}
		if (DialogEffect != _1.DialogEffect)
		{
			return false;
		}
		if (WordFrameShake != _1.WordFrameShake)
		{
			return false;
		}
		if (NextStillDialog != _1.NextStillDialog)
		{
			return false;
		}
		if (ForbidSkip != _1.ForbidSkip)
		{
			return false;
		}
		if (SkipMessageID != _1.SkipMessageID)
		{
			return false;
		}
		if (PlayMode != _1.PlayMode)
		{
			return false;
		}
		if (AutoPlayDelayTime != _1.AutoPlayDelayTime)
		{
			return false;
		}
		if (WordsStrKey != _1.WordsStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (NextID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NextID);
		}
		if (FrameType != FrameType.FrameType_Common)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)FrameType);
		}
		if (SceneActorId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SceneActorId);
		}
		BeginEvents_.WriteTo(_1, _repeated_BeginEvents_codec);
		EndEvents_.WriteTo(_1, _repeated_EndEvents_codec);
		if (BeginAudio.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(BeginAudio);
		}
		if (EndAudio.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(EndAudio);
		}
		if (LeftCharImageId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(LeftCharImageId);
		}
		if (CenterCharImageId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CenterCharImageId);
		}
		if (RightCharImageId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(RightCharImageId);
		}
		if (Position != PositionType.PositionType_vacancy)
		{
			_1.WriteRawTag(112);
			_1.WriteEnum((int)Position);
		}
		if (BackgroundBlur)
		{
			_1.WriteRawTag(120);
			_1.WriteBool(BackgroundBlur);
		}
		if (MotionName.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(MotionName);
		}
		if (EmotionName.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(EmotionName);
		}
		if (SpineType != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(SpineType);
		}
		ChooseItemList_.WriteTo(_1, _repeated_ChooseItemList_codec);
		if (BaoMu != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(BaoMu);
		}
		if (Background != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(Background);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(Voice);
		}
		if (ExtraVoice.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(ExtraVoice);
		}
		if (DialogEffect != 0)
		{
			_1.WriteRawTag(192, 1);
			_1.WriteInt32(DialogEffect);
		}
		if (WordFrameShake)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteBool(WordFrameShake);
		}
		if (NextStillDialog)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteBool(NextStillDialog);
		}
		if (ForbidSkip)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteBool(ForbidSkip);
		}
		if (SkipMessageID != 0)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteInt32(SkipMessageID);
		}
		if (PlayMode != DialogPlayMode.DialogPlayMode_Unknow)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteEnum((int)PlayMode);
		}
		if (AutoPlayDelayTime != 0)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteInt32(AutoPlayDelayTime);
		}
		if (WordsStrKey.Length != 0)
		{
			_1.WriteRawTag(250, 1);
			_1.WriteString(WordsStrKey);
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
	public void MergeFrom(ConfigDataDialogueInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.NextID != 0)
		{
			NextID = _1.NextID;
		}
		if (_1.FrameType != FrameType.FrameType_Common)
		{
			FrameType = _1.FrameType;
		}
		if (_1.SceneActorId != 0)
		{
			SceneActorId = _1.SceneActorId;
		}
		if (BeginEvents_ == CommonFields.DefaultInts)
		{
			BeginEvents_ = CommonFields.TempInts;
			BeginEvents_.Add(_1.BeginEvents_);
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
			BeginEvents_.Add(_1.BeginEvents_);
		}
		if (EndEvents_ == CommonFields.DefaultInts)
		{
			EndEvents_ = CommonFields.TempInts;
			EndEvents_.Add(_1.EndEvents_);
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
			EndEvents_.Add(_1.EndEvents_);
		}
		if (_1.BeginAudio.Length != 0)
		{
			BeginAudio = _1.BeginAudio;
		}
		if (_1.EndAudio.Length != 0)
		{
			EndAudio = _1.EndAudio;
		}
		if (_1.LeftCharImageId != 0)
		{
			LeftCharImageId = _1.LeftCharImageId;
		}
		if (_1.CenterCharImageId != 0)
		{
			CenterCharImageId = _1.CenterCharImageId;
		}
		if (_1.RightCharImageId != 0)
		{
			RightCharImageId = _1.RightCharImageId;
		}
		if (_1.Position != PositionType.PositionType_vacancy)
		{
			Position = _1.Position;
		}
		if (_1.BackgroundBlur)
		{
			BackgroundBlur = _1.BackgroundBlur;
		}
		if (_1.MotionName.Length != 0)
		{
			MotionName = _1.MotionName;
		}
		if (_1.EmotionName.Length != 0)
		{
			EmotionName = _1.EmotionName;
		}
		if (_1.SpineType != 0)
		{
			SpineType = _1.SpineType;
		}
		if (ChooseItemList_ == CommonFields.DefaultInts)
		{
			ChooseItemList_ = CommonFields.TempInts;
			ChooseItemList_.Add(_1.ChooseItemList_);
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
			ChooseItemList_.Add(_1.ChooseItemList_);
		}
		if (_1.BaoMu != 0)
		{
			BaoMu = _1.BaoMu;
		}
		if (_1.Background != 0)
		{
			Background = _1.Background;
		}
		if (_1.Voice.Length != 0)
		{
			Voice = _1.Voice;
		}
		if (_1.ExtraVoice.Length != 0)
		{
			ExtraVoice = _1.ExtraVoice;
		}
		if (_1.DialogEffect != 0)
		{
			DialogEffect = _1.DialogEffect;
		}
		if (_1.WordFrameShake)
		{
			WordFrameShake = _1.WordFrameShake;
		}
		if (_1.NextStillDialog)
		{
			NextStillDialog = _1.NextStillDialog;
		}
		if (_1.ForbidSkip)
		{
			ForbidSkip = _1.ForbidSkip;
		}
		if (_1.SkipMessageID != 0)
		{
			SkipMessageID = _1.SkipMessageID;
		}
		if (_1.PlayMode != DialogPlayMode.DialogPlayMode_Unknow)
		{
			PlayMode = _1.PlayMode;
		}
		if (_1.AutoPlayDelayTime != 0)
		{
			AutoPlayDelayTime = _1.AutoPlayDelayTime;
		}
		if (_1.WordsStrKey.Length != 0)
		{
			WordsStrKey = _1.WordsStrKey;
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
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				NextID = _1.ReadInt32();
				break;
			case 40u:
				FrameType_ = (FrameType)_1.ReadEnum();
				break;
			case 48u:
				SceneActorId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (BeginEvents_ == CommonFields.DefaultInts)
				{
					BeginEvents_ = CommonFields.TempInts;
					BeginEvents_.AddEntriesFrom(_1, _repeated_BeginEvents_codec);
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
					BeginEvents_.AddEntriesFrom(_1, _repeated_BeginEvents_codec);
				}
				break;
			case 64u:
			case 66u:
				if (EndEvents_ == CommonFields.DefaultInts)
				{
					EndEvents_ = CommonFields.TempInts;
					EndEvents_.AddEntriesFrom(_1, _repeated_EndEvents_codec);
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
					EndEvents_.AddEntriesFrom(_1, _repeated_EndEvents_codec);
				}
				break;
			case 74u:
				BeginAudio = string.Intern(_1.ReadString());
				break;
			case 82u:
				EndAudio = string.Intern(_1.ReadString());
				break;
			case 88u:
				LeftCharImageId = _1.ReadInt32();
				break;
			case 96u:
				CenterCharImageId = _1.ReadInt32();
				break;
			case 104u:
				RightCharImageId = _1.ReadInt32();
				break;
			case 112u:
				Position_ = (PositionType)_1.ReadEnum();
				break;
			case 120u:
				BackgroundBlur = _1.ReadBool();
				break;
			case 130u:
				MotionName = string.Intern(_1.ReadString());
				break;
			case 138u:
				EmotionName = string.Intern(_1.ReadString());
				break;
			case 144u:
				SpineType = _1.ReadInt32();
				break;
			case 152u:
			case 154u:
				if (ChooseItemList_ == CommonFields.DefaultInts)
				{
					ChooseItemList_ = CommonFields.TempInts;
					ChooseItemList_.AddEntriesFrom(_1, _repeated_ChooseItemList_codec);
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
					ChooseItemList_.AddEntriesFrom(_1, _repeated_ChooseItemList_codec);
				}
				break;
			case 160u:
				BaoMu = _1.ReadInt32();
				break;
			case 168u:
				Background = _1.ReadInt32();
				break;
			case 178u:
				Voice = string.Intern(_1.ReadString());
				break;
			case 186u:
				ExtraVoice = string.Intern(_1.ReadString());
				break;
			case 192u:
				DialogEffect = _1.ReadInt32();
				break;
			case 200u:
				WordFrameShake = _1.ReadBool();
				break;
			case 208u:
				NextStillDialog = _1.ReadBool();
				break;
			case 216u:
				ForbidSkip = _1.ReadBool();
				break;
			case 224u:
				SkipMessageID = _1.ReadInt32();
				break;
			case 232u:
				PlayMode_ = (DialogPlayMode)_1.ReadEnum();
				break;
			case 240u:
				AutoPlayDelayTime = _1.ReadInt32();
				break;
			case 250u:
				WordsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
