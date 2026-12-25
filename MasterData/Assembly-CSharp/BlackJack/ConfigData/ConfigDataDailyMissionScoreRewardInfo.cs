using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDailyMissionScoreRewardInfo : IMessage<ConfigDataDailyMissionScoreRewardInfo>, IMessage, IEquatable<ConfigDataDailyMissionScoreRewardInfo>, IDeepCloneable<ConfigDataDailyMissionScoreRewardInfo>
{
	private static List<ConfigDataDailyMissionScoreRewardInfo> m_sortedRewardInfos;

	private static readonly MessageParser<ConfigDataDailyMissionScoreRewardInfo> _parser = new MessageParser<ConfigDataDailyMissionScoreRewardInfo>(() => new ConfigDataDailyMissionScoreRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ScoreListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ScoreList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ScoreList_ = CommonFields.DefaultInts;

	public const int DropListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DropList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DropList_ = CommonFields.DefaultInts;

	public const int NoviceSpeedDropListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_NoviceSpeedDropList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> NoviceSpeedDropList_ = CommonFields.DefaultInts;

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDailyMissionScoreRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDailyMissionScoreRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ScoreList => ScoreList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DropList => DropList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NoviceSpeedDropList => NoviceSpeedDropList_;

	public static void AddScoreRewardInfo(ConfigDataDailyMissionScoreRewardInfo p1)
	{
		if (p1.ID > 0)
		{
			if (m_sortedRewardInfos == null)
			{
				m_sortedRewardInfos = new List<ConfigDataDailyMissionScoreRewardInfo>();
			}
			m_sortedRewardInfos.Add(p1);
			m_sortedRewardInfos.Sort((ConfigDataDailyMissionScoreRewardInfo configDataDailyMissionScoreRewardInfo, ConfigDataDailyMissionScoreRewardInfo configDataDailyMissionScoreRewardInfo2) => configDataDailyMissionScoreRewardInfo.ID - configDataDailyMissionScoreRewardInfo2.ID);
		}
	}

	public static ConfigDataDailyMissionScoreRewardInfo GetRewardInfo(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataDailyMissionScoreRewardInfo();
		if (m_sortedRewardInfos == null)
		{
			return null;
		}
		return m_sortedRewardInfos.Find((ConfigDataDailyMissionScoreRewardInfo configDataDailyMissionScoreRewardInfo) => p1 <= configDataDailyMissionScoreRewardInfo.ID);
	}

	[DebuggerNonUserCode]
	public ConfigDataDailyMissionScoreRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDailyMissionScoreRewardInfo(ConfigDataDailyMissionScoreRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ScoreList_ = p1.ScoreList_.Clone();
		DropList_ = p1.DropList_.Clone();
		NoviceSpeedDropList_ = p1.NoviceSpeedDropList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDailyMissionScoreRewardInfo Clone()
	{
		return new ConfigDataDailyMissionScoreRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDailyMissionScoreRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDailyMissionScoreRewardInfo p1)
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
		if (!ScoreList_.Equals(p1.ScoreList_))
		{
			return false;
		}
		if (!DropList_.Equals(p1.DropList_))
		{
			return false;
		}
		if (!NoviceSpeedDropList_.Equals(p1.NoviceSpeedDropList_))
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
		num ^= ScoreList_.GetHashCode();
		num ^= DropList_.GetHashCode();
		num ^= NoviceSpeedDropList_.GetHashCode();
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
		ScoreList_.WriteTo(p1, _repeated_ScoreList_codec);
		DropList_.WriteTo(p1, _repeated_DropList_codec);
		NoviceSpeedDropList_.WriteTo(p1, _repeated_NoviceSpeedDropList_codec);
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
		num += ScoreList_.CalculateSize(_repeated_ScoreList_codec);
		num += DropList_.CalculateSize(_repeated_DropList_codec);
		num += NoviceSpeedDropList_.CalculateSize(_repeated_NoviceSpeedDropList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDailyMissionScoreRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ScoreList_ == CommonFields.DefaultInts)
		{
			ScoreList_ = CommonFields.TempInts;
			ScoreList_.Add(p1.ScoreList_);
			if (ScoreList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ScoreList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ScoreList_.Add(p1.ScoreList_);
		}
		if (DropList_ == CommonFields.DefaultInts)
		{
			DropList_ = CommonFields.TempInts;
			DropList_.Add(p1.DropList_);
			if (DropList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DropList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DropList_.Add(p1.DropList_);
		}
		if (NoviceSpeedDropList_ == CommonFields.DefaultInts)
		{
			NoviceSpeedDropList_ = CommonFields.TempInts;
			NoviceSpeedDropList_.Add(p1.NoviceSpeedDropList_);
			if (NoviceSpeedDropList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NoviceSpeedDropList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NoviceSpeedDropList_.Add(p1.NoviceSpeedDropList_);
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
			case 26u:
				if (ScoreList_ == CommonFields.DefaultInts)
				{
					ScoreList_ = CommonFields.TempInts;
					ScoreList_.AddEntriesFrom(p1, _repeated_ScoreList_codec);
					if (ScoreList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ScoreList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ScoreList_.AddEntriesFrom(p1, _repeated_ScoreList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DropList_ == CommonFields.DefaultInts)
				{
					DropList_ = CommonFields.TempInts;
					DropList_.AddEntriesFrom(p1, _repeated_DropList_codec);
					if (DropList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DropList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DropList_.AddEntriesFrom(p1, _repeated_DropList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (NoviceSpeedDropList_ == CommonFields.DefaultInts)
				{
					NoviceSpeedDropList_ = CommonFields.TempInts;
					NoviceSpeedDropList_.AddEntriesFrom(p1, _repeated_NoviceSpeedDropList_codec);
					if (NoviceSpeedDropList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NoviceSpeedDropList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NoviceSpeedDropList_.AddEntriesFrom(p1, _repeated_NoviceSpeedDropList_codec);
				}
				break;
			}
		}
	}
}
