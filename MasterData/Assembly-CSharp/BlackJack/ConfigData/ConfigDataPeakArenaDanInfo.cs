using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaDanInfo : IMessage<ConfigDataPeakArenaDanInfo>, IMessage, IEquatable<ConfigDataPeakArenaDanInfo>, IDeepCloneable<ConfigDataPeakArenaDanInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaDanInfo> _parser = new MessageParser<ConfigDataPeakArenaDanInfo>(() => new ConfigDataPeakArenaDanInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DisplayDanFieldNumber = 3;

	private int DisplayDan_;

	public const int DanGroupFieldNumber = 4;

	private int DanGroup_;

	public const int IsDanProtectedFieldNumber = 5;

	private bool IsDanProtected_;

	public const int BaselineScoreFieldNumber = 6;

	private int BaselineScore_;

	public const int BaselineStarFieldNumber = 7;

	private int BaselineStar_;

	public const int WinBasicStarFieldNumber = 8;

	private int WinBasicStar_;

	public const int LossBasicStarFieldNumber = 9;

	private int LossBasicStar_;

	public const int NextSeasonDanFieldNumber = 10;

	private int NextSeasonDan_;

	public const int WinScoreDiffBonusFieldNumber = 11;

	private static readonly FieldCodec<PeakArenaScoreDiff> _repeated_WinScoreDiffBonus_codec = FieldCodec.ForMessage(90u, PeakArenaScoreDiff.Parser);

	private RepeatedField<PeakArenaScoreDiff> WinScoreDiffBonus_ = CommonFields.DefaultPeakArenaScoreDiffs;

	public const int LossScoreDiffBonusFieldNumber = 12;

	private static readonly FieldCodec<PeakArenaScoreDiff> _repeated_LossScoreDiffBonus_codec = FieldCodec.ForMessage(98u, PeakArenaScoreDiff.Parser);

	private RepeatedField<PeakArenaScoreDiff> LossScoreDiffBonus_ = CommonFields.DefaultPeakArenaScoreDiffs;

	public const int ConsecutiveWinScoreBonusFieldNumber = 13;

	private static readonly FieldCodec<PeakArenaConsecutiveWins> _repeated_ConsecutiveWinScoreBonus_codec = FieldCodec.ForMessage(106u, PeakArenaConsecutiveWins.Parser);

	private RepeatedField<PeakArenaConsecutiveWins> ConsecutiveWinScoreBonus_ = CommonFields.DefaultPeakArenaConsecutiveWinss;

	public const int WinBasicScoreFieldNumber = 14;

	private int WinBasicScore_;

	public const int LossBasicScoreFieldNumber = 15;

	private int LossBasicScore_;

	public const int WaitingTimeAdjustmentFieldNumber = 16;

	private static readonly FieldCodec<WaitingTimeInfo> _repeated_WaitingTimeAdjustment_codec = FieldCodec.ForMessage(130u, WaitingTimeInfo.Parser);

	private RepeatedField<WaitingTimeInfo> WaitingTimeAdjustment_ = CommonFields.DefaultWaitingTimeInfos;

	public const int ContinueMatchProtectionFieldNumber = 17;

	private int ContinueMatchProtection_;

	public const int ConsecutiveWinsMatchmakingScoreAdjustmentFieldNumber = 18;

	private static readonly FieldCodec<PeakArenaConsecutiveWinsMatchmakingScoreInfo> _repeated_ConsecutiveWinsMatchmakingScoreAdjustment_codec = FieldCodec.ForMessage(146u, PeakArenaConsecutiveWinsMatchmakingScoreInfo.Parser);

	private RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo> ConsecutiveWinsMatchmakingScoreAdjustment_ = CommonFields.DefaultPeakArenaConsecutiveWinsMatchmakingScoreInfos;

	public const int HotBasicScoreFieldNumber = 19;

	private int HotBasicScore_;

	public const int HotScoreAdjustmentFieldNumber = 20;

	private int HotScoreAdjustment_;

	public const int HotScoreRangeFieldNumber = 21;

	private int HotScoreRange_;

	public const int ActivityHotScoreFieldNumber = 22;

	private int ActivityHotScore_;

	public const int IconFieldNumber = 23;

	private string Icon_ = "";

	public const int IconPrefabFieldNumber = 24;

	private string IconPrefab_ = "";

	public const int DanRewardMailTemplateIdFieldNumber = 25;

	private int DanRewardMailTemplateId_;

	public const int FirstDanRewardDropIdFieldNumber = 26;

	private int FirstDanRewardDropId_;

	public const int DanRewardConditionFieldNumber = 27;

	private int DanRewardCondition_;

	public const int IsBanPickModFieldNumber = 28;

	private bool IsBanPickMod_;

	public const int IsTeamCheckFieldNumber = 29;

	private bool IsTeamCheck_;

	public const int CanUseProtectItemFieldNumber = 30;

	private bool CanUseProtectItem_;

	public const int UsePublicBoxPlayerCountFieldNumber = 31;

	private int UsePublicBoxPlayerCount_;

	public const int NameStrKeyFieldNumber = 32;

	private string NameStrKey_ = "";

	public const int MinorLvStrKeyFieldNumber = 33;

	private string MinorLvStrKey_ = "";

	public int LowerMatchingTime { get; set; }

	public int UpperMatchingTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaDanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaDanInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DisplayDan
	{
		get
		{
			return DisplayDan_;
		}
		set
		{
			DisplayDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DanGroup
	{
		get
		{
			return DanGroup_;
		}
		set
		{
			DanGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsDanProtected
	{
		get
		{
			return IsDanProtected_;
		}
		set
		{
			IsDanProtected_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BaselineScore
	{
		get
		{
			return BaselineScore_;
		}
		set
		{
			BaselineScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BaselineStar
	{
		get
		{
			return BaselineStar_;
		}
		set
		{
			BaselineStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinBasicStar
	{
		get
		{
			return WinBasicStar_;
		}
		set
		{
			WinBasicStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LossBasicStar
	{
		get
		{
			return LossBasicStar_;
		}
		set
		{
			LossBasicStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextSeasonDan
	{
		get
		{
			return NextSeasonDan_;
		}
		set
		{
			NextSeasonDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<PeakArenaScoreDiff> WinScoreDiffBonus => WinScoreDiffBonus_;

	[DebuggerNonUserCode]
	public RepeatedField<PeakArenaScoreDiff> LossScoreDiffBonus => LossScoreDiffBonus_;

	[DebuggerNonUserCode]
	public RepeatedField<PeakArenaConsecutiveWins> ConsecutiveWinScoreBonus => ConsecutiveWinScoreBonus_;

	[DebuggerNonUserCode]
	public int WinBasicScore
	{
		get
		{
			return WinBasicScore_;
		}
		set
		{
			WinBasicScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LossBasicScore
	{
		get
		{
			return LossBasicScore_;
		}
		set
		{
			LossBasicScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WaitingTimeInfo> WaitingTimeAdjustment => WaitingTimeAdjustment_;

	[DebuggerNonUserCode]
	public int ContinueMatchProtection
	{
		get
		{
			return ContinueMatchProtection_;
		}
		set
		{
			ContinueMatchProtection_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo> ConsecutiveWinsMatchmakingScoreAdjustment => ConsecutiveWinsMatchmakingScoreAdjustment_;

	[DebuggerNonUserCode]
	public int HotBasicScore
	{
		get
		{
			return HotBasicScore_;
		}
		set
		{
			HotBasicScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HotScoreAdjustment
	{
		get
		{
			return HotScoreAdjustment_;
		}
		set
		{
			HotScoreAdjustment_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HotScoreRange
	{
		get
		{
			return HotScoreRange_;
		}
		set
		{
			HotScoreRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityHotScore
	{
		get
		{
			return ActivityHotScore_;
		}
		set
		{
			ActivityHotScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IconPrefab
	{
		get
		{
			return IconPrefab_;
		}
		set
		{
			IconPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DanRewardMailTemplateId
	{
		get
		{
			return DanRewardMailTemplateId_;
		}
		set
		{
			DanRewardMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstDanRewardDropId
	{
		get
		{
			return FirstDanRewardDropId_;
		}
		set
		{
			FirstDanRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DanRewardCondition
	{
		get
		{
			return DanRewardCondition_;
		}
		set
		{
			DanRewardCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBanPickMod
	{
		get
		{
			return IsBanPickMod_;
		}
		set
		{
			IsBanPickMod_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTeamCheck
	{
		get
		{
			return IsTeamCheck_;
		}
		set
		{
			IsTeamCheck_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanUseProtectItem
	{
		get
		{
			return CanUseProtectItem_;
		}
		set
		{
			CanUseProtectItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UsePublicBoxPlayerCount
	{
		get
		{
			return UsePublicBoxPlayerCount_;
		}
		set
		{
			UsePublicBoxPlayerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string MinorLvStrKey
	{
		get
		{
			return MinorLvStrKey_;
		}
		set
		{
			MinorLvStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MinorLv => ConfigDataUtils._0024kGb(MinorLvStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaDanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaDanInfo(ConfigDataPeakArenaDanInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DisplayDan_ = _1.DisplayDan_;
		DanGroup_ = _1.DanGroup_;
		IsDanProtected_ = _1.IsDanProtected_;
		BaselineScore_ = _1.BaselineScore_;
		BaselineStar_ = _1.BaselineStar_;
		WinBasicStar_ = _1.WinBasicStar_;
		LossBasicStar_ = _1.LossBasicStar_;
		NextSeasonDan_ = _1.NextSeasonDan_;
		WinScoreDiffBonus_ = _1.WinScoreDiffBonus_.Clone();
		LossScoreDiffBonus_ = _1.LossScoreDiffBonus_.Clone();
		ConsecutiveWinScoreBonus_ = _1.ConsecutiveWinScoreBonus_.Clone();
		WinBasicScore_ = _1.WinBasicScore_;
		LossBasicScore_ = _1.LossBasicScore_;
		WaitingTimeAdjustment_ = _1.WaitingTimeAdjustment_.Clone();
		ContinueMatchProtection_ = _1.ContinueMatchProtection_;
		ConsecutiveWinsMatchmakingScoreAdjustment_ = _1.ConsecutiveWinsMatchmakingScoreAdjustment_.Clone();
		HotBasicScore_ = _1.HotBasicScore_;
		HotScoreAdjustment_ = _1.HotScoreAdjustment_;
		HotScoreRange_ = _1.HotScoreRange_;
		ActivityHotScore_ = _1.ActivityHotScore_;
		Icon_ = _1.Icon_;
		IconPrefab_ = _1.IconPrefab_;
		DanRewardMailTemplateId_ = _1.DanRewardMailTemplateId_;
		FirstDanRewardDropId_ = _1.FirstDanRewardDropId_;
		DanRewardCondition_ = _1.DanRewardCondition_;
		IsBanPickMod_ = _1.IsBanPickMod_;
		IsTeamCheck_ = _1.IsTeamCheck_;
		CanUseProtectItem_ = _1.CanUseProtectItem_;
		UsePublicBoxPlayerCount_ = _1.UsePublicBoxPlayerCount_;
		NameStrKey_ = _1.NameStrKey_;
		MinorLvStrKey_ = _1.MinorLvStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaDanInfo Clone()
	{
		return new ConfigDataPeakArenaDanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaDanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaDanInfo _1)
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
		if (DisplayDan != _1.DisplayDan)
		{
			return false;
		}
		if (DanGroup != _1.DanGroup)
		{
			return false;
		}
		if (IsDanProtected != _1.IsDanProtected)
		{
			return false;
		}
		if (BaselineScore != _1.BaselineScore)
		{
			return false;
		}
		if (BaselineStar != _1.BaselineStar)
		{
			return false;
		}
		if (WinBasicStar != _1.WinBasicStar)
		{
			return false;
		}
		if (LossBasicStar != _1.LossBasicStar)
		{
			return false;
		}
		if (NextSeasonDan != _1.NextSeasonDan)
		{
			return false;
		}
		if (!WinScoreDiffBonus_.Equals(_1.WinScoreDiffBonus_))
		{
			return false;
		}
		if (!LossScoreDiffBonus_.Equals(_1.LossScoreDiffBonus_))
		{
			return false;
		}
		if (!ConsecutiveWinScoreBonus_.Equals(_1.ConsecutiveWinScoreBonus_))
		{
			return false;
		}
		if (WinBasicScore != _1.WinBasicScore)
		{
			return false;
		}
		if (LossBasicScore != _1.LossBasicScore)
		{
			return false;
		}
		if (!WaitingTimeAdjustment_.Equals(_1.WaitingTimeAdjustment_))
		{
			return false;
		}
		if (ContinueMatchProtection != _1.ContinueMatchProtection)
		{
			return false;
		}
		if (!ConsecutiveWinsMatchmakingScoreAdjustment_.Equals(_1.ConsecutiveWinsMatchmakingScoreAdjustment_))
		{
			return false;
		}
		if (HotBasicScore != _1.HotBasicScore)
		{
			return false;
		}
		if (HotScoreAdjustment != _1.HotScoreAdjustment)
		{
			return false;
		}
		if (HotScoreRange != _1.HotScoreRange)
		{
			return false;
		}
		if (ActivityHotScore != _1.ActivityHotScore)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (IconPrefab != _1.IconPrefab)
		{
			return false;
		}
		if (DanRewardMailTemplateId != _1.DanRewardMailTemplateId)
		{
			return false;
		}
		if (FirstDanRewardDropId != _1.FirstDanRewardDropId)
		{
			return false;
		}
		if (DanRewardCondition != _1.DanRewardCondition)
		{
			return false;
		}
		if (IsBanPickMod != _1.IsBanPickMod)
		{
			return false;
		}
		if (IsTeamCheck != _1.IsTeamCheck)
		{
			return false;
		}
		if (CanUseProtectItem != _1.CanUseProtectItem)
		{
			return false;
		}
		if (UsePublicBoxPlayerCount != _1.UsePublicBoxPlayerCount)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (MinorLvStrKey != _1.MinorLvStrKey)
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
		if (DisplayDan != 0)
		{
			num ^= DisplayDan.GetHashCode();
		}
		if (DanGroup != 0)
		{
			num ^= DanGroup.GetHashCode();
		}
		if (IsDanProtected)
		{
			num ^= IsDanProtected.GetHashCode();
		}
		if (BaselineScore != 0)
		{
			num ^= BaselineScore.GetHashCode();
		}
		if (BaselineStar != 0)
		{
			num ^= BaselineStar.GetHashCode();
		}
		if (WinBasicStar != 0)
		{
			num ^= WinBasicStar.GetHashCode();
		}
		if (LossBasicStar != 0)
		{
			num ^= LossBasicStar.GetHashCode();
		}
		if (NextSeasonDan != 0)
		{
			num ^= NextSeasonDan.GetHashCode();
		}
		num ^= WinScoreDiffBonus_.GetHashCode();
		num ^= LossScoreDiffBonus_.GetHashCode();
		num ^= ConsecutiveWinScoreBonus_.GetHashCode();
		if (WinBasicScore != 0)
		{
			num ^= WinBasicScore.GetHashCode();
		}
		if (LossBasicScore != 0)
		{
			num ^= LossBasicScore.GetHashCode();
		}
		num ^= WaitingTimeAdjustment_.GetHashCode();
		if (ContinueMatchProtection != 0)
		{
			num ^= ContinueMatchProtection.GetHashCode();
		}
		num ^= ConsecutiveWinsMatchmakingScoreAdjustment_.GetHashCode();
		if (HotBasicScore != 0)
		{
			num ^= HotBasicScore.GetHashCode();
		}
		if (HotScoreAdjustment != 0)
		{
			num ^= HotScoreAdjustment.GetHashCode();
		}
		if (HotScoreRange != 0)
		{
			num ^= HotScoreRange.GetHashCode();
		}
		if (ActivityHotScore != 0)
		{
			num ^= ActivityHotScore.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (IconPrefab.Length != 0)
		{
			num ^= IconPrefab.GetHashCode();
		}
		if (DanRewardMailTemplateId != 0)
		{
			num ^= DanRewardMailTemplateId.GetHashCode();
		}
		if (FirstDanRewardDropId != 0)
		{
			num ^= FirstDanRewardDropId.GetHashCode();
		}
		if (DanRewardCondition != 0)
		{
			num ^= DanRewardCondition.GetHashCode();
		}
		if (IsBanPickMod)
		{
			num ^= IsBanPickMod.GetHashCode();
		}
		if (IsTeamCheck)
		{
			num ^= IsTeamCheck.GetHashCode();
		}
		if (CanUseProtectItem)
		{
			num ^= CanUseProtectItem.GetHashCode();
		}
		if (UsePublicBoxPlayerCount != 0)
		{
			num ^= UsePublicBoxPlayerCount.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (MinorLvStrKey.Length != 0)
		{
			num ^= MinorLvStrKey.GetHashCode();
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
		if (DisplayDan != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DisplayDan);
		}
		if (DanGroup != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DanGroup);
		}
		if (IsDanProtected)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsDanProtected);
		}
		if (BaselineScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BaselineScore);
		}
		if (BaselineStar != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BaselineStar);
		}
		if (WinBasicStar != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(WinBasicStar);
		}
		if (LossBasicStar != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(LossBasicStar);
		}
		if (NextSeasonDan != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(NextSeasonDan);
		}
		WinScoreDiffBonus_.WriteTo(_1, _repeated_WinScoreDiffBonus_codec);
		LossScoreDiffBonus_.WriteTo(_1, _repeated_LossScoreDiffBonus_codec);
		ConsecutiveWinScoreBonus_.WriteTo(_1, _repeated_ConsecutiveWinScoreBonus_codec);
		if (WinBasicScore != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(WinBasicScore);
		}
		if (LossBasicScore != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(LossBasicScore);
		}
		WaitingTimeAdjustment_.WriteTo(_1, _repeated_WaitingTimeAdjustment_codec);
		if (ContinueMatchProtection != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(ContinueMatchProtection);
		}
		ConsecutiveWinsMatchmakingScoreAdjustment_.WriteTo(_1, _repeated_ConsecutiveWinsMatchmakingScoreAdjustment_codec);
		if (HotBasicScore != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(HotBasicScore);
		}
		if (HotScoreAdjustment != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(HotScoreAdjustment);
		}
		if (HotScoreRange != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(HotScoreRange);
		}
		if (ActivityHotScore != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(ActivityHotScore);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(Icon);
		}
		if (IconPrefab.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(IconPrefab);
		}
		if (DanRewardMailTemplateId != 0)
		{
			_1.WriteRawTag(200, 1);
			_1.WriteInt32(DanRewardMailTemplateId);
		}
		if (FirstDanRewardDropId != 0)
		{
			_1.WriteRawTag(208, 1);
			_1.WriteInt32(FirstDanRewardDropId);
		}
		if (DanRewardCondition != 0)
		{
			_1.WriteRawTag(216, 1);
			_1.WriteInt32(DanRewardCondition);
		}
		if (IsBanPickMod)
		{
			_1.WriteRawTag(224, 1);
			_1.WriteBool(IsBanPickMod);
		}
		if (IsTeamCheck)
		{
			_1.WriteRawTag(232, 1);
			_1.WriteBool(IsTeamCheck);
		}
		if (CanUseProtectItem)
		{
			_1.WriteRawTag(240, 1);
			_1.WriteBool(CanUseProtectItem);
		}
		if (UsePublicBoxPlayerCount != 0)
		{
			_1.WriteRawTag(248, 1);
			_1.WriteInt32(UsePublicBoxPlayerCount);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 2);
			_1.WriteString(NameStrKey);
		}
		if (MinorLvStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 2);
			_1.WriteString(MinorLvStrKey);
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
		if (DisplayDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisplayDan);
		}
		if (DanGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DanGroup);
		}
		if (IsDanProtected)
		{
			num += 2;
		}
		if (BaselineScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaselineScore);
		}
		if (BaselineStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaselineStar);
		}
		if (WinBasicStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinBasicStar);
		}
		if (LossBasicStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LossBasicStar);
		}
		if (NextSeasonDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextSeasonDan);
		}
		num += WinScoreDiffBonus_.CalculateSize(_repeated_WinScoreDiffBonus_codec);
		num += LossScoreDiffBonus_.CalculateSize(_repeated_LossScoreDiffBonus_codec);
		num += ConsecutiveWinScoreBonus_.CalculateSize(_repeated_ConsecutiveWinScoreBonus_codec);
		if (WinBasicScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinBasicScore);
		}
		if (LossBasicScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LossBasicScore);
		}
		num += WaitingTimeAdjustment_.CalculateSize(_repeated_WaitingTimeAdjustment_codec);
		if (ContinueMatchProtection != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ContinueMatchProtection);
		}
		num += ConsecutiveWinsMatchmakingScoreAdjustment_.CalculateSize(_repeated_ConsecutiveWinsMatchmakingScoreAdjustment_codec);
		if (HotBasicScore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HotBasicScore);
		}
		if (HotScoreAdjustment != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HotScoreAdjustment);
		}
		if (HotScoreRange != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HotScoreRange);
		}
		if (ActivityHotScore != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActivityHotScore);
		}
		if (Icon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (IconPrefab.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IconPrefab);
		}
		if (DanRewardMailTemplateId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DanRewardMailTemplateId);
		}
		if (FirstDanRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FirstDanRewardDropId);
		}
		if (DanRewardCondition != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DanRewardCondition);
		}
		if (IsBanPickMod)
		{
			num += 3;
		}
		if (IsTeamCheck)
		{
			num += 3;
		}
		if (CanUseProtectItem)
		{
			num += 3;
		}
		if (UsePublicBoxPlayerCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UsePublicBoxPlayerCount);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (MinorLvStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MinorLvStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaDanInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.DisplayDan != 0)
		{
			DisplayDan = _1.DisplayDan;
		}
		if (_1.DanGroup != 0)
		{
			DanGroup = _1.DanGroup;
		}
		if (_1.IsDanProtected)
		{
			IsDanProtected = _1.IsDanProtected;
		}
		if (_1.BaselineScore != 0)
		{
			BaselineScore = _1.BaselineScore;
		}
		if (_1.BaselineStar != 0)
		{
			BaselineStar = _1.BaselineStar;
		}
		if (_1.WinBasicStar != 0)
		{
			WinBasicStar = _1.WinBasicStar;
		}
		if (_1.LossBasicStar != 0)
		{
			LossBasicStar = _1.LossBasicStar;
		}
		if (_1.NextSeasonDan != 0)
		{
			NextSeasonDan = _1.NextSeasonDan;
		}
		if (WinScoreDiffBonus_ == CommonFields.DefaultPeakArenaScoreDiffs)
		{
			WinScoreDiffBonus_ = CommonFields.TempPeakArenaScoreDiffs;
			WinScoreDiffBonus_.Add(_1.WinScoreDiffBonus_);
			if (WinScoreDiffBonus_.Count != 0)
			{
				CommonFields.TempPeakArenaScoreDiffs = new RepeatedField<PeakArenaScoreDiff>();
			}
			else
			{
				WinScoreDiffBonus_ = CommonFields.DefaultPeakArenaScoreDiffs;
			}
		}
		else
		{
			WinScoreDiffBonus_.Add(_1.WinScoreDiffBonus_);
		}
		if (LossScoreDiffBonus_ == CommonFields.DefaultPeakArenaScoreDiffs)
		{
			LossScoreDiffBonus_ = CommonFields.TempPeakArenaScoreDiffs;
			LossScoreDiffBonus_.Add(_1.LossScoreDiffBonus_);
			if (LossScoreDiffBonus_.Count != 0)
			{
				CommonFields.TempPeakArenaScoreDiffs = new RepeatedField<PeakArenaScoreDiff>();
			}
			else
			{
				LossScoreDiffBonus_ = CommonFields.DefaultPeakArenaScoreDiffs;
			}
		}
		else
		{
			LossScoreDiffBonus_.Add(_1.LossScoreDiffBonus_);
		}
		if (ConsecutiveWinScoreBonus_ == CommonFields.DefaultPeakArenaConsecutiveWinss)
		{
			ConsecutiveWinScoreBonus_ = CommonFields.TempPeakArenaConsecutiveWinss;
			ConsecutiveWinScoreBonus_.Add(_1.ConsecutiveWinScoreBonus_);
			if (ConsecutiveWinScoreBonus_.Count != 0)
			{
				CommonFields.TempPeakArenaConsecutiveWinss = new RepeatedField<PeakArenaConsecutiveWins>();
			}
			else
			{
				ConsecutiveWinScoreBonus_ = CommonFields.DefaultPeakArenaConsecutiveWinss;
			}
		}
		else
		{
			ConsecutiveWinScoreBonus_.Add(_1.ConsecutiveWinScoreBonus_);
		}
		if (_1.WinBasicScore != 0)
		{
			WinBasicScore = _1.WinBasicScore;
		}
		if (_1.LossBasicScore != 0)
		{
			LossBasicScore = _1.LossBasicScore;
		}
		if (WaitingTimeAdjustment_ == CommonFields.DefaultWaitingTimeInfos)
		{
			WaitingTimeAdjustment_ = CommonFields.TempWaitingTimeInfos;
			WaitingTimeAdjustment_.Add(_1.WaitingTimeAdjustment_);
			if (WaitingTimeAdjustment_.Count != 0)
			{
				CommonFields.TempWaitingTimeInfos = new RepeatedField<WaitingTimeInfo>();
			}
			else
			{
				WaitingTimeAdjustment_ = CommonFields.DefaultWaitingTimeInfos;
			}
		}
		else
		{
			WaitingTimeAdjustment_.Add(_1.WaitingTimeAdjustment_);
		}
		if (_1.ContinueMatchProtection != 0)
		{
			ContinueMatchProtection = _1.ContinueMatchProtection;
		}
		if (ConsecutiveWinsMatchmakingScoreAdjustment_ == CommonFields.DefaultPeakArenaConsecutiveWinsMatchmakingScoreInfos)
		{
			ConsecutiveWinsMatchmakingScoreAdjustment_ = CommonFields.TempPeakArenaConsecutiveWinsMatchmakingScoreInfos;
			ConsecutiveWinsMatchmakingScoreAdjustment_.Add(_1.ConsecutiveWinsMatchmakingScoreAdjustment_);
			if (ConsecutiveWinsMatchmakingScoreAdjustment_.Count != 0)
			{
				CommonFields.TempPeakArenaConsecutiveWinsMatchmakingScoreInfos = new RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo>();
			}
			else
			{
				ConsecutiveWinsMatchmakingScoreAdjustment_ = CommonFields.DefaultPeakArenaConsecutiveWinsMatchmakingScoreInfos;
			}
		}
		else
		{
			ConsecutiveWinsMatchmakingScoreAdjustment_.Add(_1.ConsecutiveWinsMatchmakingScoreAdjustment_);
		}
		if (_1.HotBasicScore != 0)
		{
			HotBasicScore = _1.HotBasicScore;
		}
		if (_1.HotScoreAdjustment != 0)
		{
			HotScoreAdjustment = _1.HotScoreAdjustment;
		}
		if (_1.HotScoreRange != 0)
		{
			HotScoreRange = _1.HotScoreRange;
		}
		if (_1.ActivityHotScore != 0)
		{
			ActivityHotScore = _1.ActivityHotScore;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.IconPrefab.Length != 0)
		{
			IconPrefab = _1.IconPrefab;
		}
		if (_1.DanRewardMailTemplateId != 0)
		{
			DanRewardMailTemplateId = _1.DanRewardMailTemplateId;
		}
		if (_1.FirstDanRewardDropId != 0)
		{
			FirstDanRewardDropId = _1.FirstDanRewardDropId;
		}
		if (_1.DanRewardCondition != 0)
		{
			DanRewardCondition = _1.DanRewardCondition;
		}
		if (_1.IsBanPickMod)
		{
			IsBanPickMod = _1.IsBanPickMod;
		}
		if (_1.IsTeamCheck)
		{
			IsTeamCheck = _1.IsTeamCheck;
		}
		if (_1.CanUseProtectItem)
		{
			CanUseProtectItem = _1.CanUseProtectItem;
		}
		if (_1.UsePublicBoxPlayerCount != 0)
		{
			UsePublicBoxPlayerCount = _1.UsePublicBoxPlayerCount;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.MinorLvStrKey.Length != 0)
		{
			MinorLvStrKey = _1.MinorLvStrKey;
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
				DisplayDan = _1.ReadInt32();
				break;
			case 32u:
				DanGroup = _1.ReadInt32();
				break;
			case 40u:
				IsDanProtected = _1.ReadBool();
				break;
			case 48u:
				BaselineScore = _1.ReadInt32();
				break;
			case 56u:
				BaselineStar = _1.ReadInt32();
				break;
			case 64u:
				WinBasicStar = _1.ReadInt32();
				break;
			case 72u:
				LossBasicStar = _1.ReadInt32();
				break;
			case 80u:
				NextSeasonDan = _1.ReadInt32();
				break;
			case 90u:
				if (WinScoreDiffBonus_ == CommonFields.DefaultPeakArenaScoreDiffs)
				{
					WinScoreDiffBonus_ = CommonFields.TempPeakArenaScoreDiffs;
					WinScoreDiffBonus_.AddEntriesFrom(_1, _repeated_WinScoreDiffBonus_codec);
					if (WinScoreDiffBonus_.Count != 0)
					{
						CommonFields.TempPeakArenaScoreDiffs = new RepeatedField<PeakArenaScoreDiff>();
					}
					else
					{
						WinScoreDiffBonus_ = CommonFields.DefaultPeakArenaScoreDiffs;
					}
				}
				else
				{
					WinScoreDiffBonus_.AddEntriesFrom(_1, _repeated_WinScoreDiffBonus_codec);
				}
				break;
			case 98u:
				if (LossScoreDiffBonus_ == CommonFields.DefaultPeakArenaScoreDiffs)
				{
					LossScoreDiffBonus_ = CommonFields.TempPeakArenaScoreDiffs;
					LossScoreDiffBonus_.AddEntriesFrom(_1, _repeated_LossScoreDiffBonus_codec);
					if (LossScoreDiffBonus_.Count != 0)
					{
						CommonFields.TempPeakArenaScoreDiffs = new RepeatedField<PeakArenaScoreDiff>();
					}
					else
					{
						LossScoreDiffBonus_ = CommonFields.DefaultPeakArenaScoreDiffs;
					}
				}
				else
				{
					LossScoreDiffBonus_.AddEntriesFrom(_1, _repeated_LossScoreDiffBonus_codec);
				}
				break;
			case 106u:
				if (ConsecutiveWinScoreBonus_ == CommonFields.DefaultPeakArenaConsecutiveWinss)
				{
					ConsecutiveWinScoreBonus_ = CommonFields.TempPeakArenaConsecutiveWinss;
					ConsecutiveWinScoreBonus_.AddEntriesFrom(_1, _repeated_ConsecutiveWinScoreBonus_codec);
					if (ConsecutiveWinScoreBonus_.Count != 0)
					{
						CommonFields.TempPeakArenaConsecutiveWinss = new RepeatedField<PeakArenaConsecutiveWins>();
					}
					else
					{
						ConsecutiveWinScoreBonus_ = CommonFields.DefaultPeakArenaConsecutiveWinss;
					}
				}
				else
				{
					ConsecutiveWinScoreBonus_.AddEntriesFrom(_1, _repeated_ConsecutiveWinScoreBonus_codec);
				}
				break;
			case 112u:
				WinBasicScore = _1.ReadInt32();
				break;
			case 120u:
				LossBasicScore = _1.ReadInt32();
				break;
			case 130u:
				if (WaitingTimeAdjustment_ == CommonFields.DefaultWaitingTimeInfos)
				{
					WaitingTimeAdjustment_ = CommonFields.TempWaitingTimeInfos;
					WaitingTimeAdjustment_.AddEntriesFrom(_1, _repeated_WaitingTimeAdjustment_codec);
					if (WaitingTimeAdjustment_.Count != 0)
					{
						CommonFields.TempWaitingTimeInfos = new RepeatedField<WaitingTimeInfo>();
					}
					else
					{
						WaitingTimeAdjustment_ = CommonFields.DefaultWaitingTimeInfos;
					}
				}
				else
				{
					WaitingTimeAdjustment_.AddEntriesFrom(_1, _repeated_WaitingTimeAdjustment_codec);
				}
				break;
			case 136u:
				ContinueMatchProtection = _1.ReadInt32();
				break;
			case 146u:
				if (ConsecutiveWinsMatchmakingScoreAdjustment_ == CommonFields.DefaultPeakArenaConsecutiveWinsMatchmakingScoreInfos)
				{
					ConsecutiveWinsMatchmakingScoreAdjustment_ = CommonFields.TempPeakArenaConsecutiveWinsMatchmakingScoreInfos;
					ConsecutiveWinsMatchmakingScoreAdjustment_.AddEntriesFrom(_1, _repeated_ConsecutiveWinsMatchmakingScoreAdjustment_codec);
					if (ConsecutiveWinsMatchmakingScoreAdjustment_.Count != 0)
					{
						CommonFields.TempPeakArenaConsecutiveWinsMatchmakingScoreInfos = new RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo>();
					}
					else
					{
						ConsecutiveWinsMatchmakingScoreAdjustment_ = CommonFields.DefaultPeakArenaConsecutiveWinsMatchmakingScoreInfos;
					}
				}
				else
				{
					ConsecutiveWinsMatchmakingScoreAdjustment_.AddEntriesFrom(_1, _repeated_ConsecutiveWinsMatchmakingScoreAdjustment_codec);
				}
				break;
			case 152u:
				HotBasicScore = _1.ReadInt32();
				break;
			case 160u:
				HotScoreAdjustment = _1.ReadInt32();
				break;
			case 168u:
				HotScoreRange = _1.ReadInt32();
				break;
			case 176u:
				ActivityHotScore = _1.ReadInt32();
				break;
			case 186u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 194u:
				IconPrefab = string.Intern(_1.ReadString());
				break;
			case 200u:
				DanRewardMailTemplateId = _1.ReadInt32();
				break;
			case 208u:
				FirstDanRewardDropId = _1.ReadInt32();
				break;
			case 216u:
				DanRewardCondition = _1.ReadInt32();
				break;
			case 224u:
				IsBanPickMod = _1.ReadBool();
				break;
			case 232u:
				IsTeamCheck = _1.ReadBool();
				break;
			case 240u:
				CanUseProtectItem = _1.ReadBool();
				break;
			case 248u:
				UsePublicBoxPlayerCount = _1.ReadInt32();
				break;
			case 258u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 266u:
				MinorLvStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
