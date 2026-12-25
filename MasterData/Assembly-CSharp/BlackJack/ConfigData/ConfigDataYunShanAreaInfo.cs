using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanAreaInfo : IMessage<ConfigDataYunShanAreaInfo>, IMessage, IEquatable<ConfigDataYunShanAreaInfo>, IDeepCloneable<ConfigDataYunShanAreaInfo>
{
	private List<int> m_eventInProgress;

	private static readonly MessageParser<ConfigDataYunShanAreaInfo> _parser = new MessageParser<ConfigDataYunShanAreaInfo>(() => new ConfigDataYunShanAreaInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int TypeFieldNumber = 4;

	private YunShanAreaType Type_;

	public const int UnlockEventIdFieldNumber = 5;

	private int UnlockEventId_;

	public const int DelayDaysFieldNumber = 6;

	private int DelayDays_;

	public const int RewardFieldNumber = 7;

	private int Reward_;

	public const int ScenePathFieldNumber = 8;

	private string ScenePath_ = "";

	public const int CutInVideoIDFieldNumber = 9;

	private int CutInVideoID_;

	public const int OutVideoIDFieldNumber = 10;

	private int OutVideoID_;

	public const int LastEventIdFieldNumber = 11;

	private int LastEventId_;

	public const int BackgroundMusicFieldNumber = 12;

	private string BackgroundMusic_ = "";

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanAreaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanAreaInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanAreaType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockEventId
	{
		get
		{
			return UnlockEventId_;
		}
		set
		{
			UnlockEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DelayDays
	{
		get
		{
			return DelayDays_;
		}
		set
		{
			DelayDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ScenePath
	{
		get
		{
			return ScenePath_;
		}
		set
		{
			ScenePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OutVideoID
	{
		get
		{
			return OutVideoID_;
		}
		set
		{
			OutVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastEventId
	{
		get
		{
			return LastEventId_;
		}
		set
		{
			LastEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BackgroundMusic
	{
		get
		{
			return BackgroundMusic_;
		}
		set
		{
			BackgroundMusic_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public void AddEventInProgress(int p1)
	{
		if (m_eventInProgress == null)
		{
			m_eventInProgress = new List<int>();
		}
		m_eventInProgress.Add(p1);
	}

	public IEnumerable<int> GetEventInProgress()
	{
		ConfigDataLoader.Instance.GetAllConfigDataYunShanAreaInfo();
		if (m_eventInProgress == null)
		{
			yield break;
		}
		foreach (int item in m_eventInProgress)
		{
			yield return item;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanAreaInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanAreaInfo(ConfigDataYunShanAreaInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		Type_ = p1.Type_;
		UnlockEventId_ = p1.UnlockEventId_;
		DelayDays_ = p1.DelayDays_;
		Reward_ = p1.Reward_;
		ScenePath_ = p1.ScenePath_;
		CutInVideoID_ = p1.CutInVideoID_;
		OutVideoID_ = p1.OutVideoID_;
		LastEventId_ = p1.LastEventId_;
		BackgroundMusic_ = p1.BackgroundMusic_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanAreaInfo Clone()
	{
		return new ConfigDataYunShanAreaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataYunShanAreaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanAreaInfo p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (UnlockEventId != p1.UnlockEventId)
		{
			return false;
		}
		if (DelayDays != p1.DelayDays)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (ScenePath != p1.ScenePath)
		{
			return false;
		}
		if (CutInVideoID != p1.CutInVideoID)
		{
			return false;
		}
		if (OutVideoID != p1.OutVideoID)
		{
			return false;
		}
		if (LastEventId != p1.LastEventId)
		{
			return false;
		}
		if (BackgroundMusic != p1.BackgroundMusic)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (Type != YunShanAreaType.YunShanAreaType_Explore)
		{
			num ^= Type.GetHashCode();
		}
		if (UnlockEventId != 0)
		{
			num ^= UnlockEventId.GetHashCode();
		}
		if (DelayDays != 0)
		{
			num ^= DelayDays.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (ScenePath.Length != 0)
		{
			num ^= ScenePath.GetHashCode();
		}
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
		}
		if (OutVideoID != 0)
		{
			num ^= OutVideoID.GetHashCode();
		}
		if (LastEventId != 0)
		{
			num ^= LastEventId.GetHashCode();
		}
		if (BackgroundMusic.Length != 0)
		{
			num ^= BackgroundMusic.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (Type != YunShanAreaType.YunShanAreaType_Explore)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Type);
		}
		if (UnlockEventId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UnlockEventId);
		}
		if (DelayDays != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DelayDays);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Reward);
		}
		if (ScenePath.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ScenePath);
		}
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CutInVideoID);
		}
		if (OutVideoID != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(OutVideoID);
		}
		if (LastEventId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(LastEventId);
		}
		if (BackgroundMusic.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(BackgroundMusic);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (Type != YunShanAreaType.YunShanAreaType_Explore)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (UnlockEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockEventId);
		}
		if (DelayDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelayDays);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (ScenePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScenePath);
		}
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (OutVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutVideoID);
		}
		if (LastEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastEventId);
		}
		if (BackgroundMusic.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BackgroundMusic);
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
	public void MergeFrom(ConfigDataYunShanAreaInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.Type != YunShanAreaType.YunShanAreaType_Explore)
			{
				Type = p1.Type;
			}
			if (p1.UnlockEventId != 0)
			{
				UnlockEventId = p1.UnlockEventId;
			}
			if (p1.DelayDays != 0)
			{
				DelayDays = p1.DelayDays;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.ScenePath.Length != 0)
			{
				ScenePath = p1.ScenePath;
			}
			if (p1.CutInVideoID != 0)
			{
				CutInVideoID = p1.CutInVideoID;
			}
			if (p1.OutVideoID != 0)
			{
				OutVideoID = p1.OutVideoID;
			}
			if (p1.LastEventId != 0)
			{
				LastEventId = p1.LastEventId;
			}
			if (p1.BackgroundMusic.Length != 0)
			{
				BackgroundMusic = p1.BackgroundMusic;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				Type_ = (YunShanAreaType)p1.ReadEnum();
				break;
			case 40u:
				UnlockEventId = p1.ReadInt32();
				break;
			case 48u:
				DelayDays = p1.ReadInt32();
				break;
			case 56u:
				Reward = p1.ReadInt32();
				break;
			case 66u:
				ScenePath = string.Intern(p1.ReadString());
				break;
			case 72u:
				CutInVideoID = p1.ReadInt32();
				break;
			case 80u:
				OutVideoID = p1.ReadInt32();
				break;
			case 88u:
				LastEventId = p1.ReadInt32();
				break;
			case 98u:
				BackgroundMusic = string.Intern(p1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
