using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouResourcePointInfo : IMessage<ConfigDataSBSectHuanShouResourcePointInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouResourcePointInfo>, IDeepCloneable<ConfigDataSBSectHuanShouResourcePointInfo>
{
	public static Dictionary<int, List<ConfigDataSBSectHuanShouResourcePointInfo>> s_SeasonHuanShouResourcePointList = new Dictionary<int, List<ConfigDataSBSectHuanShouResourcePointInfo>>();

	public List<ConfigDataSBSectHuanShouResourcePointRewardInfo> m_rewardInfoList = new List<ConfigDataSBSectHuanShouResourcePointRewardInfo>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouResourcePointInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouResourcePointInfo>(() => new ConfigDataSBSectHuanShouResourcePointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeasonIdFieldNumber = 3;

	private int SeasonId_;

	public const int ImageFieldNumber = 4;

	private string Image_ = "";

	public const int RewardInfoListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RewardInfoList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> RewardInfoList_ = CommonFields.DefaultInts;

	public const int MaxStoreAmountFieldNumber = 6;

	private int MaxStoreAmount_;

	public const int UnlockSectLevelFieldNumber = 7;

	private int UnlockSectLevel_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouResourcePointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouResourcePointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardInfoList => RewardInfoList_;

	[DebuggerNonUserCode]
	public int MaxStoreAmount
	{
		get
		{
			return MaxStoreAmount_;
		}
		set
		{
			MaxStoreAmount_ = value;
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

	public static List<ConfigDataSBSectHuanShouResourcePointInfo> GetSeasonAllHuanShouResourcePoint(int p1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo();
		}
		if (s_SeasonHuanShouResourcePointList.ContainsKey(p1))
		{
			return s_SeasonHuanShouResourcePointList.get_Item(p1);
		}
		return null;
	}

	public ConfigDataSBSectHuanShouResourcePointRewardInfo GetRewardInfoBySectLevel(int p1)
	{
		ConfigDataSBSectHuanShouResourcePointRewardInfo result = null;
		for (int i = 0; i < m_rewardInfoList.Count && p1 >= m_rewardInfoList.get_Item(i).SectLevel; i++)
		{
			result = m_rewardInfoList.get_Item(i);
		}
		return result;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointInfo(ConfigDataSBSectHuanShouResourcePointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SeasonId_ = p1.SeasonId_;
		Image_ = p1.Image_;
		RewardInfoList_ = p1.RewardInfoList_.Clone();
		MaxStoreAmount_ = p1.MaxStoreAmount_;
		UnlockSectLevel_ = p1.UnlockSectLevel_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointInfo Clone()
	{
		return new ConfigDataSBSectHuanShouResourcePointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouResourcePointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouResourcePointInfo p1)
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
		if (Image != p1.Image)
		{
			return false;
		}
		if (!RewardInfoList_.Equals(p1.RewardInfoList_))
		{
			return false;
		}
		if (MaxStoreAmount != p1.MaxStoreAmount)
		{
			return false;
		}
		if (UnlockSectLevel != p1.UnlockSectLevel)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		num ^= RewardInfoList_.GetHashCode();
		if (MaxStoreAmount != 0)
		{
			num ^= MaxStoreAmount.GetHashCode();
		}
		if (UnlockSectLevel != 0)
		{
			num ^= UnlockSectLevel.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (Image.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Image);
		}
		RewardInfoList_.WriteTo(p1, _repeated_RewardInfoList_codec);
		if (MaxStoreAmount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MaxStoreAmount);
		}
		if (UnlockSectLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(UnlockSectLevel);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NameStrKey);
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
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		num += RewardInfoList_.CalculateSize(_repeated_RewardInfoList_codec);
		if (MaxStoreAmount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxStoreAmount);
		}
		if (UnlockSectLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockSectLevel);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouResourcePointInfo p1)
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
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (RewardInfoList_ == CommonFields.DefaultInts)
		{
			RewardInfoList_ = CommonFields.TempInts;
			RewardInfoList_.Add(p1.RewardInfoList_);
			if (RewardInfoList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RewardInfoList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RewardInfoList_.Add(p1.RewardInfoList_);
		}
		if (p1.MaxStoreAmount != 0)
		{
			MaxStoreAmount = p1.MaxStoreAmount;
		}
		if (p1.UnlockSectLevel != 0)
		{
			UnlockSectLevel = p1.UnlockSectLevel;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
			case 34u:
				Image = string.Intern(p1.ReadString());
				break;
			case 40u:
			case 42u:
				if (RewardInfoList_ == CommonFields.DefaultInts)
				{
					RewardInfoList_ = CommonFields.TempInts;
					RewardInfoList_.AddEntriesFrom(p1, _repeated_RewardInfoList_codec);
					if (RewardInfoList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RewardInfoList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RewardInfoList_.AddEntriesFrom(p1, _repeated_RewardInfoList_codec);
				}
				break;
			case 48u:
				MaxStoreAmount = p1.ReadInt32();
				break;
			case 56u:
				UnlockSectLevel = p1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
