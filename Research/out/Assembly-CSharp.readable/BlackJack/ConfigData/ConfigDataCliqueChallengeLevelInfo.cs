using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeLevelInfo : IMessage<ConfigDataCliqueChallengeLevelInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeLevelInfo>, IDeepCloneable<ConfigDataCliqueChallengeLevelInfo>
{
	private static readonly MessageParser<ConfigDataCliqueChallengeLevelInfo> _parser = new MessageParser<ConfigDataCliqueChallengeLevelInfo>(() => new ConfigDataCliqueChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CliqueTypeFieldNumber = 3;

	private CliqueChallengeCliqueType CliqueType_;

	public const int LevelTypeFieldNumber = 4;

	private CliqueChallengeLevelType LevelType_;

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int UILevelFieldNumber = 6;

	private int UILevel_;

	public const int UnlockCondFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int StartTimeStrFieldNumber = 8;

	private string StartTimeStr_ = "";

	public const int EnergyCostFieldNumber = 9;

	private int EnergyCost_;

	public const int PlayerExpFieldNumber = 10;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 11;

	private int CharExp_;

	public const int FirstPassDropIdFieldNumber = 12;

	private int FirstPassDropId_;

	public const int SweepPlayerExpFieldNumber = 13;

	private int SweepPlayerExp_;

	public const int SweepEnergyCostFieldNumber = 14;

	private int SweepEnergyCost_;

	public const int SweepDropListFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_SweepDropList_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> SweepDropList_ = CommonFields.DefaultInts;

	public const int SweapRareDropRateFieldNumber = 16;

	private int SweapRareDropRate_;

	public const int SweapRareDropIdFieldNumber = 17;

	private int SweapRareDropId_;

	public const int CollectDropListFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_CollectDropList_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> CollectDropList_ = CommonFields.DefaultInts;

	public const int CollectRareDropRateFieldNumber = 19;

	private int CollectRareDropRate_;

	public const int CollectRareDropIdFieldNumber = 20;

	private int CollectRareDropId_;

	public const int LimitOpenDropIdFieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_LimitOpenDropId_codec = FieldCodec.ForInt32(170u);

	private RepeatedField<int> LimitOpenDropId_ = CommonFields.DefaultInts;

	public const int ActivityDropIdFieldNumber = 22;

	private static readonly FieldCodec<int> _repeated_ActivityDropId_codec = FieldCodec.ForInt32(178u);

	private RepeatedField<int> ActivityDropId_ = CommonFields.DefaultInts;

	public const int EventIdFieldNumber = 23;

	private int EventId_;

	public const int BattleSceneIdFieldNumber = 24;

	private int BattleSceneId_;

	public const int BattleAssistIdFieldNumber = 25;

	private int BattleAssistId_;

	public const int IsBossLevelFieldNumber = 26;

	private bool IsBossLevel_;

	public const int IsBigPathPointFieldNumber = 27;

	private bool IsBigPathPoint_;

	public const int DialogBeforBattleeIdFieldNumber = 28;

	private int DialogBeforBattleeId_;

	public const int DialogAfterBattleIdFieldNumber = 29;

	private int DialogAfterBattleId_;

	public const int BgResPathFieldNumber = 30;

	private string BgResPath_ = "";

	public const int NameStrKeyFieldNumber = 31;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 32;

	private string DescStrKey_ = "";

	public DateTime StartTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CliqueChallengeCliqueType CliqueType
	{
		get
		{
			return CliqueType_;
		}
		set
		{
			CliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeLevelType LevelType
	{
		get
		{
			return LevelType_;
		}
		set
		{
			LevelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UILevel
	{
		get
		{
			return UILevel_;
		}
		set
		{
			UILevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public string StartTimeStr
	{
		get
		{
			return StartTimeStr_;
		}
		set
		{
			StartTimeStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EnergyCost
	{
		get
		{
			return EnergyCost_;
		}
		set
		{
			EnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPassDropId
	{
		get
		{
			return FirstPassDropId_;
		}
		set
		{
			FirstPassDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepPlayerExp
	{
		get
		{
			return SweepPlayerExp_;
		}
		set
		{
			SweepPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepEnergyCost
	{
		get
		{
			return SweepEnergyCost_;
		}
		set
		{
			SweepEnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SweepDropList => SweepDropList_;

	[DebuggerNonUserCode]
	public int SweapRareDropRate
	{
		get
		{
			return SweapRareDropRate_;
		}
		set
		{
			SweapRareDropRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweapRareDropId
	{
		get
		{
			return SweapRareDropId_;
		}
		set
		{
			SweapRareDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CollectDropList => CollectDropList_;

	[DebuggerNonUserCode]
	public int CollectRareDropRate
	{
		get
		{
			return CollectRareDropRate_;
		}
		set
		{
			CollectRareDropRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CollectRareDropId
	{
		get
		{
			return CollectRareDropId_;
		}
		set
		{
			CollectRareDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LimitOpenDropId => LimitOpenDropId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ActivityDropId => ActivityDropId_;

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBossLevel
	{
		get
		{
			return IsBossLevel_;
		}
		set
		{
			IsBossLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBigPathPoint
	{
		get
		{
			return IsBigPathPoint_;
		}
		set
		{
			IsBigPathPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforBattleeId
	{
		get
		{
			return DialogBeforBattleeId_;
		}
		set
		{
			DialogBeforBattleeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterBattleId
	{
		get
		{
			return DialogAfterBattleId_;
		}
		set
		{
			DialogAfterBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BgResPath
	{
		get
		{
			return BgResPath_;
		}
		set
		{
			BgResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeLevelInfo(ConfigDataCliqueChallengeLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CliqueType_ = p1.CliqueType_;
		LevelType_ = p1.LevelType_;
		Level_ = p1.Level_;
		UILevel_ = p1.UILevel_;
		UnlockCond_ = p1.UnlockCond_.Clone();
		StartTimeStr_ = p1.StartTimeStr_;
		EnergyCost_ = p1.EnergyCost_;
		PlayerExp_ = p1.PlayerExp_;
		CharExp_ = p1.CharExp_;
		FirstPassDropId_ = p1.FirstPassDropId_;
		SweepPlayerExp_ = p1.SweepPlayerExp_;
		SweepEnergyCost_ = p1.SweepEnergyCost_;
		SweepDropList_ = p1.SweepDropList_.Clone();
		SweapRareDropRate_ = p1.SweapRareDropRate_;
		SweapRareDropId_ = p1.SweapRareDropId_;
		CollectDropList_ = p1.CollectDropList_.Clone();
		CollectRareDropRate_ = p1.CollectRareDropRate_;
		CollectRareDropId_ = p1.CollectRareDropId_;
		LimitOpenDropId_ = p1.LimitOpenDropId_.Clone();
		ActivityDropId_ = p1.ActivityDropId_.Clone();
		EventId_ = p1.EventId_;
		BattleSceneId_ = p1.BattleSceneId_;
		BattleAssistId_ = p1.BattleAssistId_;
		IsBossLevel_ = p1.IsBossLevel_;
		IsBigPathPoint_ = p1.IsBigPathPoint_;
		DialogBeforBattleeId_ = p1.DialogBeforBattleeId_;
		DialogAfterBattleId_ = p1.DialogAfterBattleId_;
		BgResPath_ = p1.BgResPath_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeLevelInfo Clone()
	{
		return new ConfigDataCliqueChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeLevelInfo p1)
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
		if (CliqueType != p1.CliqueType)
		{
			return false;
		}
		if (LevelType != p1.LevelType)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (UILevel != p1.UILevel)
		{
			return false;
		}
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (StartTimeStr != p1.StartTimeStr)
		{
			return false;
		}
		if (EnergyCost != p1.EnergyCost)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (FirstPassDropId != p1.FirstPassDropId)
		{
			return false;
		}
		if (SweepPlayerExp != p1.SweepPlayerExp)
		{
			return false;
		}
		if (SweepEnergyCost != p1.SweepEnergyCost)
		{
			return false;
		}
		if (!SweepDropList_.Equals(p1.SweepDropList_))
		{
			return false;
		}
		if (SweapRareDropRate != p1.SweapRareDropRate)
		{
			return false;
		}
		if (SweapRareDropId != p1.SweapRareDropId)
		{
			return false;
		}
		if (!CollectDropList_.Equals(p1.CollectDropList_))
		{
			return false;
		}
		if (CollectRareDropRate != p1.CollectRareDropRate)
		{
			return false;
		}
		if (CollectRareDropId != p1.CollectRareDropId)
		{
			return false;
		}
		if (!LimitOpenDropId_.Equals(p1.LimitOpenDropId_))
		{
			return false;
		}
		if (!ActivityDropId_.Equals(p1.ActivityDropId_))
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (IsBossLevel != p1.IsBossLevel)
		{
			return false;
		}
		if (IsBigPathPoint != p1.IsBigPathPoint)
		{
			return false;
		}
		if (DialogBeforBattleeId != p1.DialogBeforBattleeId)
		{
			return false;
		}
		if (DialogAfterBattleId != p1.DialogAfterBattleId)
		{
			return false;
		}
		if (BgResPath != p1.BgResPath)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num ^= CliqueType.GetHashCode();
		}
		if (LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_Unknow)
		{
			num ^= LevelType.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (UILevel != 0)
		{
			num ^= UILevel.GetHashCode();
		}
		num ^= UnlockCond_.GetHashCode();
		if (StartTimeStr.Length != 0)
		{
			num ^= StartTimeStr.GetHashCode();
		}
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (FirstPassDropId != 0)
		{
			num ^= FirstPassDropId.GetHashCode();
		}
		if (SweepPlayerExp != 0)
		{
			num ^= SweepPlayerExp.GetHashCode();
		}
		if (SweepEnergyCost != 0)
		{
			num ^= SweepEnergyCost.GetHashCode();
		}
		num ^= SweepDropList_.GetHashCode();
		if (SweapRareDropRate != 0)
		{
			num ^= SweapRareDropRate.GetHashCode();
		}
		if (SweapRareDropId != 0)
		{
			num ^= SweapRareDropId.GetHashCode();
		}
		num ^= CollectDropList_.GetHashCode();
		if (CollectRareDropRate != 0)
		{
			num ^= CollectRareDropRate.GetHashCode();
		}
		if (CollectRareDropId != 0)
		{
			num ^= CollectRareDropId.GetHashCode();
		}
		num ^= LimitOpenDropId_.GetHashCode();
		num ^= ActivityDropId_.GetHashCode();
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		if (IsBossLevel)
		{
			num ^= IsBossLevel.GetHashCode();
		}
		if (IsBigPathPoint)
		{
			num ^= IsBigPathPoint.GetHashCode();
		}
		if (DialogBeforBattleeId != 0)
		{
			num ^= DialogBeforBattleeId.GetHashCode();
		}
		if (DialogAfterBattleId != 0)
		{
			num ^= DialogAfterBattleId.GetHashCode();
		}
		if (BgResPath.Length != 0)
		{
			num ^= BgResPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CliqueType);
		}
		if (LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)LevelType);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Level);
		}
		if (UILevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(UILevel);
		}
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		if (StartTimeStr.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(StartTimeStr);
		}
		if (EnergyCost != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CharExp);
		}
		if (FirstPassDropId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(FirstPassDropId);
		}
		if (SweepPlayerExp != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(SweepPlayerExp);
		}
		if (SweepEnergyCost != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(SweepEnergyCost);
		}
		SweepDropList_.WriteTo(p1, _repeated_SweepDropList_codec);
		if (SweapRareDropRate != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(SweapRareDropRate);
		}
		if (SweapRareDropId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(SweapRareDropId);
		}
		CollectDropList_.WriteTo(p1, _repeated_CollectDropList_codec);
		if (CollectRareDropRate != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(CollectRareDropRate);
		}
		if (CollectRareDropId != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(CollectRareDropId);
		}
		LimitOpenDropId_.WriteTo(p1, _repeated_LimitOpenDropId_codec);
		ActivityDropId_.WriteTo(p1, _repeated_ActivityDropId_codec);
		if (EventId != 0)
		{
			p1.WriteRawTag(184, 1);
			p1.WriteInt32(EventId);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(192, 1);
			p1.WriteInt32(BattleSceneId);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(200, 1);
			p1.WriteInt32(BattleAssistId);
		}
		if (IsBossLevel)
		{
			p1.WriteRawTag(208, 1);
			p1.WriteBool(IsBossLevel);
		}
		if (IsBigPathPoint)
		{
			p1.WriteRawTag(216, 1);
			p1.WriteBool(IsBigPathPoint);
		}
		if (DialogBeforBattleeId != 0)
		{
			p1.WriteRawTag(224, 1);
			p1.WriteInt32(DialogBeforBattleeId);
		}
		if (DialogAfterBattleId != 0)
		{
			p1.WriteRawTag(232, 1);
			p1.WriteInt32(DialogAfterBattleId);
		}
		if (BgResPath.Length != 0)
		{
			p1.WriteRawTag(242, 1);
			p1.WriteString(BgResPath);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(250, 1);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 2);
			p1.WriteString(DescStrKey);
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
		if (CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CliqueType);
		}
		if (LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelType);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (UILevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UILevel);
		}
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (StartTimeStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTimeStr);
		}
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (FirstPassDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPassDropId);
		}
		if (SweepPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepPlayerExp);
		}
		if (SweepEnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepEnergyCost);
		}
		num += SweepDropList_.CalculateSize(_repeated_SweepDropList_codec);
		if (SweapRareDropRate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweapRareDropRate);
		}
		if (SweapRareDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweapRareDropId);
		}
		num += CollectDropList_.CalculateSize(_repeated_CollectDropList_codec);
		if (CollectRareDropRate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CollectRareDropRate);
		}
		if (CollectRareDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CollectRareDropId);
		}
		num += LimitOpenDropId_.CalculateSize(_repeated_LimitOpenDropId_codec);
		num += ActivityDropId_.CalculateSize(_repeated_ActivityDropId_codec);
		if (EventId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (BattleSceneId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (BattleAssistId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (IsBossLevel)
		{
			num += 3;
		}
		if (IsBigPathPoint)
		{
			num += 3;
		}
		if (DialogBeforBattleeId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogBeforBattleeId);
		}
		if (DialogAfterBattleId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogAfterBattleId);
		}
		if (BgResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(BgResPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CliqueType != CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow)
		{
			CliqueType = p1.CliqueType;
		}
		if (p1.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_Unknow)
		{
			LevelType = p1.LevelType;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.UILevel != 0)
		{
			UILevel = p1.UILevel;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(p1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(p1.UnlockCond_);
		}
		if (p1.StartTimeStr.Length != 0)
		{
			StartTimeStr = p1.StartTimeStr;
		}
		if (p1.EnergyCost != 0)
		{
			EnergyCost = p1.EnergyCost;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.CharExp != 0)
		{
			CharExp = p1.CharExp;
		}
		if (p1.FirstPassDropId != 0)
		{
			FirstPassDropId = p1.FirstPassDropId;
		}
		if (p1.SweepPlayerExp != 0)
		{
			SweepPlayerExp = p1.SweepPlayerExp;
		}
		if (p1.SweepEnergyCost != 0)
		{
			SweepEnergyCost = p1.SweepEnergyCost;
		}
		if (SweepDropList_ == CommonFields.DefaultInts)
		{
			SweepDropList_ = CommonFields.TempInts;
			SweepDropList_.Add(p1.SweepDropList_);
			if (SweepDropList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SweepDropList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SweepDropList_.Add(p1.SweepDropList_);
		}
		if (p1.SweapRareDropRate != 0)
		{
			SweapRareDropRate = p1.SweapRareDropRate;
		}
		if (p1.SweapRareDropId != 0)
		{
			SweapRareDropId = p1.SweapRareDropId;
		}
		if (CollectDropList_ == CommonFields.DefaultInts)
		{
			CollectDropList_ = CommonFields.TempInts;
			CollectDropList_.Add(p1.CollectDropList_);
			if (CollectDropList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CollectDropList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CollectDropList_.Add(p1.CollectDropList_);
		}
		if (p1.CollectRareDropRate != 0)
		{
			CollectRareDropRate = p1.CollectRareDropRate;
		}
		if (p1.CollectRareDropId != 0)
		{
			CollectRareDropId = p1.CollectRareDropId;
		}
		if (LimitOpenDropId_ == CommonFields.DefaultInts)
		{
			LimitOpenDropId_ = CommonFields.TempInts;
			LimitOpenDropId_.Add(p1.LimitOpenDropId_);
			if (LimitOpenDropId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LimitOpenDropId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LimitOpenDropId_.Add(p1.LimitOpenDropId_);
		}
		if (ActivityDropId_ == CommonFields.DefaultInts)
		{
			ActivityDropId_ = CommonFields.TempInts;
			ActivityDropId_.Add(p1.ActivityDropId_);
			if (ActivityDropId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActivityDropId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActivityDropId_.Add(p1.ActivityDropId_);
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.BattleAssistId != 0)
		{
			BattleAssistId = p1.BattleAssistId;
		}
		if (p1.IsBossLevel)
		{
			IsBossLevel = p1.IsBossLevel;
		}
		if (p1.IsBigPathPoint)
		{
			IsBigPathPoint = p1.IsBigPathPoint;
		}
		if (p1.DialogBeforBattleeId != 0)
		{
			DialogBeforBattleeId = p1.DialogBeforBattleeId;
		}
		if (p1.DialogAfterBattleId != 0)
		{
			DialogAfterBattleId = p1.DialogAfterBattleId;
		}
		if (p1.BgResPath.Length != 0)
		{
			BgResPath = p1.BgResPath;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				CliqueType_ = (CliqueChallengeCliqueType)p1.ReadEnum();
				break;
			case 32u:
				LevelType_ = (CliqueChallengeLevelType)p1.ReadEnum();
				break;
			case 40u:
				Level = p1.ReadInt32();
				break;
			case 48u:
				UILevel = p1.ReadInt32();
				break;
			case 58u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
				}
				break;
			case 66u:
				StartTimeStr = string.Intern(p1.ReadString());
				break;
			case 72u:
				EnergyCost = p1.ReadInt32();
				break;
			case 80u:
				PlayerExp = p1.ReadInt32();
				break;
			case 88u:
				CharExp = p1.ReadInt32();
				break;
			case 96u:
				FirstPassDropId = p1.ReadInt32();
				break;
			case 104u:
				SweepPlayerExp = p1.ReadInt32();
				break;
			case 112u:
				SweepEnergyCost = p1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (SweepDropList_ == CommonFields.DefaultInts)
				{
					SweepDropList_ = CommonFields.TempInts;
					SweepDropList_.AddEntriesFrom(p1, _repeated_SweepDropList_codec);
					if (SweepDropList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SweepDropList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SweepDropList_.AddEntriesFrom(p1, _repeated_SweepDropList_codec);
				}
				break;
			case 128u:
				SweapRareDropRate = p1.ReadInt32();
				break;
			case 136u:
				SweapRareDropId = p1.ReadInt32();
				break;
			case 144u:
			case 146u:
				if (CollectDropList_ == CommonFields.DefaultInts)
				{
					CollectDropList_ = CommonFields.TempInts;
					CollectDropList_.AddEntriesFrom(p1, _repeated_CollectDropList_codec);
					if (CollectDropList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CollectDropList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CollectDropList_.AddEntriesFrom(p1, _repeated_CollectDropList_codec);
				}
				break;
			case 152u:
				CollectRareDropRate = p1.ReadInt32();
				break;
			case 160u:
				CollectRareDropId = p1.ReadInt32();
				break;
			case 168u:
			case 170u:
				if (LimitOpenDropId_ == CommonFields.DefaultInts)
				{
					LimitOpenDropId_ = CommonFields.TempInts;
					LimitOpenDropId_.AddEntriesFrom(p1, _repeated_LimitOpenDropId_codec);
					if (LimitOpenDropId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LimitOpenDropId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LimitOpenDropId_.AddEntriesFrom(p1, _repeated_LimitOpenDropId_codec);
				}
				break;
			case 176u:
			case 178u:
				if (ActivityDropId_ == CommonFields.DefaultInts)
				{
					ActivityDropId_ = CommonFields.TempInts;
					ActivityDropId_.AddEntriesFrom(p1, _repeated_ActivityDropId_codec);
					if (ActivityDropId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActivityDropId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActivityDropId_.AddEntriesFrom(p1, _repeated_ActivityDropId_codec);
				}
				break;
			case 184u:
				EventId = p1.ReadInt32();
				break;
			case 192u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 200u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 208u:
				IsBossLevel = p1.ReadBool();
				break;
			case 216u:
				IsBigPathPoint = p1.ReadBool();
				break;
			case 224u:
				DialogBeforBattleeId = p1.ReadInt32();
				break;
			case 232u:
				DialogAfterBattleId = p1.ReadInt32();
				break;
			case 242u:
				BgResPath = string.Intern(p1.ReadString());
				break;
			case 250u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 258u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
