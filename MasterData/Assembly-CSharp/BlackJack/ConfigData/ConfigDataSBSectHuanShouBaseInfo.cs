using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouBaseInfo : IMessage<ConfigDataSBSectHuanShouBaseInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouBaseInfo>, IDeepCloneable<ConfigDataSBSectHuanShouBaseInfo>
{
	public static Dictionary<int, List<ConfigDataSBSectHuanShouBaseInfo>> s_SeasonHuanShouBaseList = new Dictionary<int, List<ConfigDataSBSectHuanShouBaseInfo>>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouBaseInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouBaseInfo>(() => new ConfigDataSBSectHuanShouBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int UnlockSectLevelFieldNumber = 4;

	private int UnlockSectLevel_;

	public const int HeadImageFieldNumber = 5;

	private string HeadImage_ = "";

	public const int InheritRateFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_InheritRate_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> InheritRate_ = CommonFields.DefaultInts;

	public const int CharIdFieldNumber = 7;

	private int CharId_;

	public const int SummonRangeFieldNumber = 8;

	private int SummonRange_;

	public const int SummonCoolDownFieldNumber = 9;

	private int SummonCoolDown_;

	public const int InitActionPointsFieldNumber = 10;

	private int InitActionPoints_;

	public const int ActionCostFieldNumber = 11;

	private int ActionCost_;

	public const int RetreatEffectIdFieldNumber = 12;

	private int RetreatEffectId_;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int ArriveDesc1StrKeyFieldNumber = 14;

	private string ArriveDesc1StrKey_ = "";

	public const int ArriveDesc2StrKeyFieldNumber = 15;

	private string ArriveDesc2StrKey_ = "";

	public const int ArriveDesc3StrKeyFieldNumber = 16;

	private string ArriveDesc3StrKey_ = "";

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouBaseInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockSectLevel
	{
		get
		{
			return UnlockSectLevel_;
		}
		set
		{
			UnlockSectLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeadImage
	{
		get
		{
			return HeadImage_;
		}
		set
		{
			HeadImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InheritRate => InheritRate_;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SummonRange
	{
		get
		{
			return SummonRange_;
		}
		set
		{
			SummonRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SummonCoolDown
	{
		get
		{
			return SummonCoolDown_;
		}
		set
		{
			SummonCoolDown_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitActionPoints
	{
		get
		{
			return InitActionPoints_;
		}
		set
		{
			InitActionPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActionCost
	{
		get
		{
			return ActionCost_;
		}
		set
		{
			ActionCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RetreatEffectId
	{
		get
		{
			return RetreatEffectId_;
		}
		set
		{
			RetreatEffectId_ = value;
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
	public string ArriveDesc1StrKey
	{
		get
		{
			return ArriveDesc1StrKey_;
		}
		set
		{
			ArriveDesc1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ArriveDesc1 => ConfigDataUtils._0024kGb(ArriveDesc1StrKey);

	[DebuggerNonUserCode]
	public string ArriveDesc2StrKey
	{
		get
		{
			return ArriveDesc2StrKey_;
		}
		set
		{
			ArriveDesc2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ArriveDesc2 => ConfigDataUtils._0024kGb(ArriveDesc2StrKey);

	[DebuggerNonUserCode]
	public string ArriveDesc3StrKey
	{
		get
		{
			return ArriveDesc3StrKey_;
		}
		set
		{
			ArriveDesc3StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ArriveDesc3 => ConfigDataUtils._0024kGb(ArriveDesc3StrKey);

	public static List<ConfigDataSBSectHuanShouBaseInfo> GetSeasonAllHuanShou(int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouBaseInfo();
		}
		if (s_SeasonHuanShouBaseList.ContainsKey(_1))
		{
			return s_SeasonHuanShouBaseList.get_Item(_1);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouBaseInfo(ConfigDataSBSectHuanShouBaseInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SeasonId_ = _1.SeasonId_;
		UnlockSectLevel_ = _1.UnlockSectLevel_;
		HeadImage_ = _1.HeadImage_;
		InheritRate_ = _1.InheritRate_.Clone();
		CharId_ = _1.CharId_;
		SummonRange_ = _1.SummonRange_;
		SummonCoolDown_ = _1.SummonCoolDown_;
		InitActionPoints_ = _1.InitActionPoints_;
		ActionCost_ = _1.ActionCost_;
		RetreatEffectId_ = _1.RetreatEffectId_;
		NameStrKey_ = _1.NameStrKey_;
		ArriveDesc1StrKey_ = _1.ArriveDesc1StrKey_;
		ArriveDesc2StrKey_ = _1.ArriveDesc2StrKey_;
		ArriveDesc3StrKey_ = _1.ArriveDesc3StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouBaseInfo Clone()
	{
		return new ConfigDataSBSectHuanShouBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouBaseInfo _1)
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
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (UnlockSectLevel != _1.UnlockSectLevel)
		{
			return false;
		}
		if (HeadImage != _1.HeadImage)
		{
			return false;
		}
		if (!InheritRate_.Equals(_1.InheritRate_))
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SummonRange != _1.SummonRange)
		{
			return false;
		}
		if (SummonCoolDown != _1.SummonCoolDown)
		{
			return false;
		}
		if (InitActionPoints != _1.InitActionPoints)
		{
			return false;
		}
		if (ActionCost != _1.ActionCost)
		{
			return false;
		}
		if (RetreatEffectId != _1.RetreatEffectId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (ArriveDesc1StrKey != _1.ArriveDesc1StrKey)
		{
			return false;
		}
		if (ArriveDesc2StrKey != _1.ArriveDesc2StrKey)
		{
			return false;
		}
		if (ArriveDesc3StrKey != _1.ArriveDesc3StrKey)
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (UnlockSectLevel != 0)
		{
			num ^= UnlockSectLevel.GetHashCode();
		}
		if (HeadImage.Length != 0)
		{
			num ^= HeadImage.GetHashCode();
		}
		num ^= InheritRate_.GetHashCode();
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SummonRange != 0)
		{
			num ^= SummonRange.GetHashCode();
		}
		if (SummonCoolDown != 0)
		{
			num ^= SummonCoolDown.GetHashCode();
		}
		if (InitActionPoints != 0)
		{
			num ^= InitActionPoints.GetHashCode();
		}
		if (ActionCost != 0)
		{
			num ^= ActionCost.GetHashCode();
		}
		if (RetreatEffectId != 0)
		{
			num ^= RetreatEffectId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ArriveDesc1StrKey.Length != 0)
		{
			num ^= ArriveDesc1StrKey.GetHashCode();
		}
		if (ArriveDesc2StrKey.Length != 0)
		{
			num ^= ArriveDesc2StrKey.GetHashCode();
		}
		if (ArriveDesc3StrKey.Length != 0)
		{
			num ^= ArriveDesc3StrKey.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SeasonId);
		}
		if (UnlockSectLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockSectLevel);
		}
		if (HeadImage.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(HeadImage);
		}
		InheritRate_.WriteTo(_1, _repeated_InheritRate_codec);
		if (CharId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CharId);
		}
		if (SummonRange != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SummonRange);
		}
		if (SummonCoolDown != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SummonCoolDown);
		}
		if (InitActionPoints != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(InitActionPoints);
		}
		if (ActionCost != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(ActionCost);
		}
		if (RetreatEffectId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(RetreatEffectId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
		}
		if (ArriveDesc1StrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(ArriveDesc1StrKey);
		}
		if (ArriveDesc2StrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(ArriveDesc2StrKey);
		}
		if (ArriveDesc3StrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(ArriveDesc3StrKey);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (UnlockSectLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockSectLevel);
		}
		if (HeadImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadImage);
		}
		num += InheritRate_.CalculateSize(_repeated_InheritRate_codec);
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SummonRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonRange);
		}
		if (SummonCoolDown != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonCoolDown);
		}
		if (InitActionPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitActionPoints);
		}
		if (ActionCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionCost);
		}
		if (RetreatEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RetreatEffectId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ArriveDesc1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ArriveDesc1StrKey);
		}
		if (ArriveDesc2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ArriveDesc2StrKey);
		}
		if (ArriveDesc3StrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ArriveDesc3StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouBaseInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.UnlockSectLevel != 0)
		{
			UnlockSectLevel = _1.UnlockSectLevel;
		}
		if (_1.HeadImage.Length != 0)
		{
			HeadImage = _1.HeadImage;
		}
		if (InheritRate_ == CommonFields.DefaultInts)
		{
			InheritRate_ = CommonFields.TempInts;
			InheritRate_.Add(_1.InheritRate_);
			if (InheritRate_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InheritRate_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InheritRate_.Add(_1.InheritRate_);
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.SummonRange != 0)
		{
			SummonRange = _1.SummonRange;
		}
		if (_1.SummonCoolDown != 0)
		{
			SummonCoolDown = _1.SummonCoolDown;
		}
		if (_1.InitActionPoints != 0)
		{
			InitActionPoints = _1.InitActionPoints;
		}
		if (_1.ActionCost != 0)
		{
			ActionCost = _1.ActionCost;
		}
		if (_1.RetreatEffectId != 0)
		{
			RetreatEffectId = _1.RetreatEffectId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.ArriveDesc1StrKey.Length != 0)
		{
			ArriveDesc1StrKey = _1.ArriveDesc1StrKey;
		}
		if (_1.ArriveDesc2StrKey.Length != 0)
		{
			ArriveDesc2StrKey = _1.ArriveDesc2StrKey;
		}
		if (_1.ArriveDesc3StrKey.Length != 0)
		{
			ArriveDesc3StrKey = _1.ArriveDesc3StrKey;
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
				SeasonId = _1.ReadInt32();
				break;
			case 32u:
				UnlockSectLevel = _1.ReadInt32();
				break;
			case 42u:
				HeadImage = string.Intern(_1.ReadString());
				break;
			case 48u:
			case 50u:
				if (InheritRate_ == CommonFields.DefaultInts)
				{
					InheritRate_ = CommonFields.TempInts;
					InheritRate_.AddEntriesFrom(_1, _repeated_InheritRate_codec);
					if (InheritRate_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InheritRate_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InheritRate_.AddEntriesFrom(_1, _repeated_InheritRate_codec);
				}
				break;
			case 56u:
				CharId = _1.ReadInt32();
				break;
			case 64u:
				SummonRange = _1.ReadInt32();
				break;
			case 72u:
				SummonCoolDown = _1.ReadInt32();
				break;
			case 80u:
				InitActionPoints = _1.ReadInt32();
				break;
			case 88u:
				ActionCost = _1.ReadInt32();
				break;
			case 96u:
				RetreatEffectId = _1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				ArriveDesc1StrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				ArriveDesc2StrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				ArriveDesc3StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
