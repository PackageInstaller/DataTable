using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWuDaoCupProsperityInfo : IMessage<ConfigDataWuDaoCupProsperityInfo>, IMessage, IEquatable<ConfigDataWuDaoCupProsperityInfo>, IDeepCloneable<ConfigDataWuDaoCupProsperityInfo>
{
	private Dictionary<int, int> m_dropByDifficulty;

	private static readonly MessageParser<ConfigDataWuDaoCupProsperityInfo> _parser = new MessageParser<ConfigDataWuDaoCupProsperityInfo>(() => new ConfigDataWuDaoCupProsperityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int AssistIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AssistIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AssistIds_ = CommonFields.DefaultInts;

	public const int RewardsFieldNumber = 5;

	private static readonly FieldCodec<WDCPropRewardInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(42u, WDCPropRewardInfo.Parser);

	private RepeatedField<WDCPropRewardInfo> Rewards_ = CommonFields.DefaultWDCPropRewardInfos;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWuDaoCupProsperityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWuDaoCupProsperityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AssistIds => AssistIds_;

	[DebuggerNonUserCode]
	public RepeatedField<WDCPropRewardInfo> Rewards => Rewards_;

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

	public void BuildIndexes()
	{
		m_dropByDifficulty = new Dictionary<int, int>();
		if (Rewards == null)
		{
			return;
		}
		foreach (WDCPropRewardInfo reward in Rewards)
		{
			m_dropByDifficulty.set_Item(reward.DifficultyId, reward.DropId);
		}
	}

	public int GetDropIdByDifficulty(int p1)
	{
		if (m_dropByDifficulty == null)
		{
			return 0;
		}
		m_dropByDifficulty.TryGetValue(p1, out var value);
		return value;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupProsperityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupProsperityInfo(ConfigDataWuDaoCupProsperityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		AssistIds_ = p1.AssistIds_.Clone();
		Rewards_ = p1.Rewards_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWuDaoCupProsperityInfo Clone()
	{
		return new ConfigDataWuDaoCupProsperityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWuDaoCupProsperityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWuDaoCupProsperityInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (!AssistIds_.Equals(p1.AssistIds_))
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= AssistIds_.GetHashCode();
		num ^= Rewards_.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		AssistIds_.WriteTo(p1, _repeated_AssistIds_codec);
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += AssistIds_.CalculateSize(_repeated_AssistIds_codec);
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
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
	public void MergeFrom(ConfigDataWuDaoCupProsperityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (AssistIds_ == CommonFields.DefaultInts)
		{
			AssistIds_ = CommonFields.TempInts;
			AssistIds_.Add(p1.AssistIds_);
			if (AssistIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AssistIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AssistIds_.Add(p1.AssistIds_);
		}
		if (Rewards_ == CommonFields.DefaultWDCPropRewardInfos)
		{
			Rewards_ = CommonFields.TempWDCPropRewardInfos;
			Rewards_.Add(p1.Rewards_);
			if (Rewards_.Count != 0)
			{
				CommonFields.TempWDCPropRewardInfos = new RepeatedField<WDCPropRewardInfo>();
			}
			else
			{
				Rewards_ = CommonFields.DefaultWDCPropRewardInfos;
			}
		}
		else
		{
			Rewards_.Add(p1.Rewards_);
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
				Level = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (AssistIds_ == CommonFields.DefaultInts)
				{
					AssistIds_ = CommonFields.TempInts;
					AssistIds_.AddEntriesFrom(p1, _repeated_AssistIds_codec);
					if (AssistIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AssistIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AssistIds_.AddEntriesFrom(p1, _repeated_AssistIds_codec);
				}
				break;
			case 42u:
				if (Rewards_ == CommonFields.DefaultWDCPropRewardInfos)
				{
					Rewards_ = CommonFields.TempWDCPropRewardInfos;
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
					if (Rewards_.Count != 0)
					{
						CommonFields.TempWDCPropRewardInfos = new RepeatedField<WDCPropRewardInfo>();
					}
					else
					{
						Rewards_ = CommonFields.DefaultWDCPropRewardInfos;
					}
				}
				else
				{
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				}
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
