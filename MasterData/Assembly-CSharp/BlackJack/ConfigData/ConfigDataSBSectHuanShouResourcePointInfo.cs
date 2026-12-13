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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	public static List<ConfigDataSBSectHuanShouResourcePointInfo> GetSeasonAllHuanShouResourcePoint(int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo();
		}
		if (s_SeasonHuanShouResourcePointList.ContainsKey(_1))
		{
			return s_SeasonHuanShouResourcePointList.get_Item(_1);
		}
		return null;
	}

	public ConfigDataSBSectHuanShouResourcePointRewardInfo GetRewardInfoBySectLevel(int _1)
	{
		ConfigDataSBSectHuanShouResourcePointRewardInfo result = null;
		for (int i = 0; i < m_rewardInfoList.Count && _1 >= m_rewardInfoList.get_Item(i).SectLevel; i++)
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
	public ConfigDataSBSectHuanShouResourcePointInfo(ConfigDataSBSectHuanShouResourcePointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SeasonId_ = _1.SeasonId_;
		Image_ = _1.Image_;
		RewardInfoList_ = _1.RewardInfoList_.Clone();
		MaxStoreAmount_ = _1.MaxStoreAmount_;
		UnlockSectLevel_ = _1.UnlockSectLevel_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouResourcePointInfo Clone()
	{
		return new ConfigDataSBSectHuanShouResourcePointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouResourcePointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouResourcePointInfo _1)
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
		if (Image != _1.Image)
		{
			return false;
		}
		if (!RewardInfoList_.Equals(_1.RewardInfoList_))
		{
			return false;
		}
		if (MaxStoreAmount != _1.MaxStoreAmount)
		{
			return false;
		}
		if (UnlockSectLevel != _1.UnlockSectLevel)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (Image.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Image);
		}
		RewardInfoList_.WriteTo(_1, _repeated_RewardInfoList_codec);
		if (MaxStoreAmount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MaxStoreAmount);
		}
		if (UnlockSectLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(UnlockSectLevel);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataSBSectHuanShouResourcePointInfo _1)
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
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (RewardInfoList_ == CommonFields.DefaultInts)
		{
			RewardInfoList_ = CommonFields.TempInts;
			RewardInfoList_.Add(_1.RewardInfoList_);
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
			RewardInfoList_.Add(_1.RewardInfoList_);
		}
		if (_1.MaxStoreAmount != 0)
		{
			MaxStoreAmount = _1.MaxStoreAmount;
		}
		if (_1.UnlockSectLevel != 0)
		{
			UnlockSectLevel = _1.UnlockSectLevel;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 34u:
				Image = string.Intern(_1.ReadString());
				break;
			case 40u:
			case 42u:
				if (RewardInfoList_ == CommonFields.DefaultInts)
				{
					RewardInfoList_ = CommonFields.TempInts;
					RewardInfoList_.AddEntriesFrom(_1, _repeated_RewardInfoList_codec);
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
					RewardInfoList_.AddEntriesFrom(_1, _repeated_RewardInfoList_codec);
				}
				break;
			case 48u:
				MaxStoreAmount = _1.ReadInt32();
				break;
			case 56u:
				UnlockSectLevel = _1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
