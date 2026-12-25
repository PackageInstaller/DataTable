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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string ArriveDesc1 => ConfigDataUtils._0024Shb(ArriveDesc1StrKey);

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

	public string ArriveDesc2 => ConfigDataUtils._0024Shb(ArriveDesc2StrKey);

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

	public string ArriveDesc3 => ConfigDataUtils._0024Shb(ArriveDesc3StrKey);

	public static List<ConfigDataSBSectHuanShouBaseInfo> GetSeasonAllHuanShou(int p1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouBaseInfo();
		}
		if (s_SeasonHuanShouBaseList.ContainsKey(p1))
		{
			return s_SeasonHuanShouBaseList.get_Item(p1);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouBaseInfo(ConfigDataSBSectHuanShouBaseInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SeasonId_ = p1.SeasonId_;
		UnlockSectLevel_ = p1.UnlockSectLevel_;
		HeadImage_ = p1.HeadImage_;
		InheritRate_ = p1.InheritRate_.Clone();
		CharId_ = p1.CharId_;
		SummonRange_ = p1.SummonRange_;
		SummonCoolDown_ = p1.SummonCoolDown_;
		InitActionPoints_ = p1.InitActionPoints_;
		ActionCost_ = p1.ActionCost_;
		RetreatEffectId_ = p1.RetreatEffectId_;
		NameStrKey_ = p1.NameStrKey_;
		ArriveDesc1StrKey_ = p1.ArriveDesc1StrKey_;
		ArriveDesc2StrKey_ = p1.ArriveDesc2StrKey_;
		ArriveDesc3StrKey_ = p1.ArriveDesc3StrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouBaseInfo Clone()
	{
		return new ConfigDataSBSectHuanShouBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouBaseInfo p1)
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
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (UnlockSectLevel != p1.UnlockSectLevel)
		{
			return false;
		}
		if (HeadImage != p1.HeadImage)
		{
			return false;
		}
		if (!InheritRate_.Equals(p1.InheritRate_))
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SummonRange != p1.SummonRange)
		{
			return false;
		}
		if (SummonCoolDown != p1.SummonCoolDown)
		{
			return false;
		}
		if (InitActionPoints != p1.InitActionPoints)
		{
			return false;
		}
		if (ActionCost != p1.ActionCost)
		{
			return false;
		}
		if (RetreatEffectId != p1.RetreatEffectId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ArriveDesc1StrKey != p1.ArriveDesc1StrKey)
		{
			return false;
		}
		if (ArriveDesc2StrKey != p1.ArriveDesc2StrKey)
		{
			return false;
		}
		if (ArriveDesc3StrKey != p1.ArriveDesc3StrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SeasonId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SeasonId);
		}
		if (UnlockSectLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockSectLevel);
		}
		if (HeadImage.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(HeadImage);
		}
		InheritRate_.WriteTo(p1, _repeated_InheritRate_codec);
		if (CharId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CharId);
		}
		if (SummonRange != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SummonRange);
		}
		if (SummonCoolDown != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SummonCoolDown);
		}
		if (InitActionPoints != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(InitActionPoints);
		}
		if (ActionCost != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ActionCost);
		}
		if (RetreatEffectId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(RetreatEffectId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (ArriveDesc1StrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ArriveDesc1StrKey);
		}
		if (ArriveDesc2StrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(ArriveDesc2StrKey);
		}
		if (ArriveDesc3StrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(ArriveDesc3StrKey);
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
	public void MergeFrom(ConfigDataSBSectHuanShouBaseInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SeasonId != 0)
		{
			SeasonId = p1.SeasonId;
		}
		if (p1.UnlockSectLevel != 0)
		{
			UnlockSectLevel = p1.UnlockSectLevel;
		}
		if (p1.HeadImage.Length != 0)
		{
			HeadImage = p1.HeadImage;
		}
		if (InheritRate_ == CommonFields.DefaultInts)
		{
			InheritRate_ = CommonFields.TempInts;
			InheritRate_.Add(p1.InheritRate_);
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
			InheritRate_.Add(p1.InheritRate_);
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.SummonRange != 0)
		{
			SummonRange = p1.SummonRange;
		}
		if (p1.SummonCoolDown != 0)
		{
			SummonCoolDown = p1.SummonCoolDown;
		}
		if (p1.InitActionPoints != 0)
		{
			InitActionPoints = p1.InitActionPoints;
		}
		if (p1.ActionCost != 0)
		{
			ActionCost = p1.ActionCost;
		}
		if (p1.RetreatEffectId != 0)
		{
			RetreatEffectId = p1.RetreatEffectId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.ArriveDesc1StrKey.Length != 0)
		{
			ArriveDesc1StrKey = p1.ArriveDesc1StrKey;
		}
		if (p1.ArriveDesc2StrKey.Length != 0)
		{
			ArriveDesc2StrKey = p1.ArriveDesc2StrKey;
		}
		if (p1.ArriveDesc3StrKey.Length != 0)
		{
			ArriveDesc3StrKey = p1.ArriveDesc3StrKey;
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
				SeasonId = p1.ReadInt32();
				break;
			case 32u:
				UnlockSectLevel = p1.ReadInt32();
				break;
			case 42u:
				HeadImage = string.Intern(p1.ReadString());
				break;
			case 48u:
			case 50u:
				if (InheritRate_ == CommonFields.DefaultInts)
				{
					InheritRate_ = CommonFields.TempInts;
					InheritRate_.AddEntriesFrom(p1, _repeated_InheritRate_codec);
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
					InheritRate_.AddEntriesFrom(p1, _repeated_InheritRate_codec);
				}
				break;
			case 56u:
				CharId = p1.ReadInt32();
				break;
			case 64u:
				SummonRange = p1.ReadInt32();
				break;
			case 72u:
				SummonCoolDown = p1.ReadInt32();
				break;
			case 80u:
				InitActionPoints = p1.ReadInt32();
				break;
			case 88u:
				ActionCost = p1.ReadInt32();
				break;
			case 96u:
				RetreatEffectId = p1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				ArriveDesc1StrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				ArriveDesc2StrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				ArriveDesc3StrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
