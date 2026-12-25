using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaSetting : IMessage<ConfigDataUnrealSeaSetting>, IMessage, IEquatable<ConfigDataUnrealSeaSetting>, IDeepCloneable<ConfigDataUnrealSeaSetting>
{
	public static Dictionary<int, ConfigDataUnrealSeaSetting> Activity2Setting = new Dictionary<int, ConfigDataUnrealSeaSetting>();

	private static readonly MessageParser<ConfigDataUnrealSeaSetting> _parser = new MessageParser<ConfigDataUnrealSeaSetting>(() => new ConfigDataUnrealSeaSetting());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VideoFieldNumber = 3;

	private int Video_;

	public const int VideoEndFieldNumber = 4;

	private int VideoEnd_;

	public const int StartTimelineFieldNumber = 5;

	private string StartTimeline_ = "";

	public const int ActivityTypeFieldNumber = 6;

	private OperationalActivityType ActivityType_;

	public const int SceneFieldNumber = 7;

	private string Scene_ = "";

	public const int BGMFieldNumber = 8;

	private string BGM_ = "";

	public const int ActivityIDFieldNumber = 9;

	private int ActivityID_;

	public const int QuitFieldNumber = 10;

	private int Quit_;

	public const int StartIDFieldNumber = 11;

	private int StartID_;

	public const int EndIDFieldNumber = 12;

	private int EndID_;

	public const int RewardStartIDFieldNumber = 13;

	private int RewardStartID_;

	public const int RewardEndIDFieldNumber = 14;

	private int RewardEndID_;

	public const int StoreIDFieldNumber = 15;

	private int StoreID_;

	public const int UIFieldNumber = 16;

	private UnrealSeaUI UI_;

	public const int SweepItemFieldNumber = 17;

	private int SweepItem_;

	public const int PrefabResPathFieldNumber = 18;

	private string PrefabResPath_ = "";

	public const int BossChallengeIDFieldNumber = 19;

	private int BossChallengeID_;

	public const int NameStrKeyFieldNumber = 20;

	private string NameStrKey_ = "";

	public ConfigDataUnrealSeaAnniversaryExtInfo AnniversaryExt { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaSetting> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaSettingReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Video
	{
		get
		{
			return Video_;
		}
		set
		{
			Video_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VideoEnd
	{
		get
		{
			return VideoEnd_;
		}
		set
		{
			VideoEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StartTimeline
	{
		get
		{
			return StartTimeline_;
		}
		set
		{
			StartTimeline_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public OperationalActivityType ActivityType
	{
		get
		{
			return ActivityType_;
		}
		set
		{
			ActivityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Scene
	{
		get
		{
			return Scene_;
		}
		set
		{
			Scene_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BGM
	{
		get
		{
			return BGM_;
		}
		set
		{
			BGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Quit
	{
		get
		{
			return Quit_;
		}
		set
		{
			Quit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartID
	{
		get
		{
			return StartID_;
		}
		set
		{
			StartID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndID
	{
		get
		{
			return EndID_;
		}
		set
		{
			EndID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardStartID
	{
		get
		{
			return RewardStartID_;
		}
		set
		{
			RewardStartID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardEndID
	{
		get
		{
			return RewardEndID_;
		}
		set
		{
			RewardEndID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StoreID
	{
		get
		{
			return StoreID_;
		}
		set
		{
			StoreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaUI UI
	{
		get
		{
			return UI_;
		}
		set
		{
			UI_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepItem
	{
		get
		{
			return SweepItem_;
		}
		set
		{
			SweepItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PrefabResPath
	{
		get
		{
			return PrefabResPath_;
		}
		set
		{
			PrefabResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BossChallengeID
	{
		get
		{
			return BossChallengeID_;
		}
		set
		{
			BossChallengeID_ = value;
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

	public bool IsAnniversarySupport()
	{
		return AnniversaryExt != null;
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaSetting()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaSetting(ConfigDataUnrealSeaSetting p1)
		: this()
	{
		ID_ = p1.ID_;
		Video_ = p1.Video_;
		VideoEnd_ = p1.VideoEnd_;
		StartTimeline_ = p1.StartTimeline_;
		ActivityType_ = p1.ActivityType_;
		Scene_ = p1.Scene_;
		BGM_ = p1.BGM_;
		ActivityID_ = p1.ActivityID_;
		Quit_ = p1.Quit_;
		StartID_ = p1.StartID_;
		EndID_ = p1.EndID_;
		RewardStartID_ = p1.RewardStartID_;
		RewardEndID_ = p1.RewardEndID_;
		StoreID_ = p1.StoreID_;
		UI_ = p1.UI_;
		SweepItem_ = p1.SweepItem_;
		PrefabResPath_ = p1.PrefabResPath_;
		BossChallengeID_ = p1.BossChallengeID_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaSetting Clone()
	{
		return new ConfigDataUnrealSeaSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaSetting p1)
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
		if (Video != p1.Video)
		{
			return false;
		}
		if (VideoEnd != p1.VideoEnd)
		{
			return false;
		}
		if (StartTimeline != p1.StartTimeline)
		{
			return false;
		}
		if (ActivityType != p1.ActivityType)
		{
			return false;
		}
		if (Scene != p1.Scene)
		{
			return false;
		}
		if (BGM != p1.BGM)
		{
			return false;
		}
		if (ActivityID != p1.ActivityID)
		{
			return false;
		}
		if (Quit != p1.Quit)
		{
			return false;
		}
		if (StartID != p1.StartID)
		{
			return false;
		}
		if (EndID != p1.EndID)
		{
			return false;
		}
		if (RewardStartID != p1.RewardStartID)
		{
			return false;
		}
		if (RewardEndID != p1.RewardEndID)
		{
			return false;
		}
		if (StoreID != p1.StoreID)
		{
			return false;
		}
		if (UI != p1.UI)
		{
			return false;
		}
		if (SweepItem != p1.SweepItem)
		{
			return false;
		}
		if (PrefabResPath != p1.PrefabResPath)
		{
			return false;
		}
		if (BossChallengeID != p1.BossChallengeID)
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
		if (Video != 0)
		{
			num ^= Video.GetHashCode();
		}
		if (VideoEnd != 0)
		{
			num ^= VideoEnd.GetHashCode();
		}
		if (StartTimeline.Length != 0)
		{
			num ^= StartTimeline.GetHashCode();
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num ^= ActivityType.GetHashCode();
		}
		if (Scene.Length != 0)
		{
			num ^= Scene.GetHashCode();
		}
		if (BGM.Length != 0)
		{
			num ^= BGM.GetHashCode();
		}
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		if (Quit != 0)
		{
			num ^= Quit.GetHashCode();
		}
		if (StartID != 0)
		{
			num ^= StartID.GetHashCode();
		}
		if (EndID != 0)
		{
			num ^= EndID.GetHashCode();
		}
		if (RewardStartID != 0)
		{
			num ^= RewardStartID.GetHashCode();
		}
		if (RewardEndID != 0)
		{
			num ^= RewardEndID.GetHashCode();
		}
		if (StoreID != 0)
		{
			num ^= StoreID.GetHashCode();
		}
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			num ^= UI.GetHashCode();
		}
		if (SweepItem != 0)
		{
			num ^= SweepItem.GetHashCode();
		}
		if (PrefabResPath.Length != 0)
		{
			num ^= PrefabResPath.GetHashCode();
		}
		if (BossChallengeID != 0)
		{
			num ^= BossChallengeID.GetHashCode();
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
		if (Video != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Video);
		}
		if (VideoEnd != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(VideoEnd);
		}
		if (StartTimeline.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(StartTimeline);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)ActivityType);
		}
		if (Scene.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Scene);
		}
		if (BGM.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(BGM);
		}
		if (ActivityID != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ActivityID);
		}
		if (Quit != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Quit);
		}
		if (StartID != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(StartID);
		}
		if (EndID != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(EndID);
		}
		if (RewardStartID != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(RewardStartID);
		}
		if (RewardEndID != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(RewardEndID);
		}
		if (StoreID != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(StoreID);
		}
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteEnum((int)UI);
		}
		if (SweepItem != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(SweepItem);
		}
		if (PrefabResPath.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(PrefabResPath);
		}
		if (BossChallengeID != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(BossChallengeID);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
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
		if (Video != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Video);
		}
		if (VideoEnd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VideoEnd);
		}
		if (StartTimeline.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTimeline);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityType);
		}
		if (Scene.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Scene);
		}
		if (BGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGM);
		}
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		if (Quit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Quit);
		}
		if (StartID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartID);
		}
		if (EndID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndID);
		}
		if (RewardStartID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardStartID);
		}
		if (RewardEndID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardEndID);
		}
		if (StoreID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreID);
		}
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)UI);
		}
		if (SweepItem != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweepItem);
		}
		if (PrefabResPath.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PrefabResPath);
		}
		if (BossChallengeID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BossChallengeID);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaSetting p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Video != 0)
			{
				Video = p1.Video;
			}
			if (p1.VideoEnd != 0)
			{
				VideoEnd = p1.VideoEnd;
			}
			if (p1.StartTimeline.Length != 0)
			{
				StartTimeline = p1.StartTimeline;
			}
			if (p1.ActivityType != OperationalActivityType.OperationalActivityType_None)
			{
				ActivityType = p1.ActivityType;
			}
			if (p1.Scene.Length != 0)
			{
				Scene = p1.Scene;
			}
			if (p1.BGM.Length != 0)
			{
				BGM = p1.BGM;
			}
			if (p1.ActivityID != 0)
			{
				ActivityID = p1.ActivityID;
			}
			if (p1.Quit != 0)
			{
				Quit = p1.Quit;
			}
			if (p1.StartID != 0)
			{
				StartID = p1.StartID;
			}
			if (p1.EndID != 0)
			{
				EndID = p1.EndID;
			}
			if (p1.RewardStartID != 0)
			{
				RewardStartID = p1.RewardStartID;
			}
			if (p1.RewardEndID != 0)
			{
				RewardEndID = p1.RewardEndID;
			}
			if (p1.StoreID != 0)
			{
				StoreID = p1.StoreID;
			}
			if (p1.UI != UnrealSeaUI.UnrealSeaUI_Default)
			{
				UI = p1.UI;
			}
			if (p1.SweepItem != 0)
			{
				SweepItem = p1.SweepItem;
			}
			if (p1.PrefabResPath.Length != 0)
			{
				PrefabResPath = p1.PrefabResPath;
			}
			if (p1.BossChallengeID != 0)
			{
				BossChallengeID = p1.BossChallengeID;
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
				Video = p1.ReadInt32();
				break;
			case 32u:
				VideoEnd = p1.ReadInt32();
				break;
			case 42u:
				StartTimeline = string.Intern(p1.ReadString());
				break;
			case 48u:
				ActivityType_ = (OperationalActivityType)p1.ReadEnum();
				break;
			case 58u:
				Scene = string.Intern(p1.ReadString());
				break;
			case 66u:
				BGM = string.Intern(p1.ReadString());
				break;
			case 72u:
				ActivityID = p1.ReadInt32();
				break;
			case 80u:
				Quit = p1.ReadInt32();
				break;
			case 88u:
				StartID = p1.ReadInt32();
				break;
			case 96u:
				EndID = p1.ReadInt32();
				break;
			case 104u:
				RewardStartID = p1.ReadInt32();
				break;
			case 112u:
				RewardEndID = p1.ReadInt32();
				break;
			case 120u:
				StoreID = p1.ReadInt32();
				break;
			case 128u:
				UI_ = (UnrealSeaUI)p1.ReadEnum();
				break;
			case 136u:
				SweepItem = p1.ReadInt32();
				break;
			case 146u:
				PrefabResPath = string.Intern(p1.ReadString());
				break;
			case 152u:
				BossChallengeID = p1.ReadInt32();
				break;
			case 162u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
