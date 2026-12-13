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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	public bool IsAnniversarySupport()
	{
		return AnniversaryExt != null;
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaSetting()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaSetting(ConfigDataUnrealSeaSetting _1)
		: this()
	{
		ID_ = _1.ID_;
		Video_ = _1.Video_;
		VideoEnd_ = _1.VideoEnd_;
		StartTimeline_ = _1.StartTimeline_;
		ActivityType_ = _1.ActivityType_;
		Scene_ = _1.Scene_;
		BGM_ = _1.BGM_;
		ActivityID_ = _1.ActivityID_;
		Quit_ = _1.Quit_;
		StartID_ = _1.StartID_;
		EndID_ = _1.EndID_;
		RewardStartID_ = _1.RewardStartID_;
		RewardEndID_ = _1.RewardEndID_;
		StoreID_ = _1.StoreID_;
		UI_ = _1.UI_;
		SweepItem_ = _1.SweepItem_;
		PrefabResPath_ = _1.PrefabResPath_;
		BossChallengeID_ = _1.BossChallengeID_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaSetting Clone()
	{
		return new ConfigDataUnrealSeaSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaSetting _1)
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
		if (Video != _1.Video)
		{
			return false;
		}
		if (VideoEnd != _1.VideoEnd)
		{
			return false;
		}
		if (StartTimeline != _1.StartTimeline)
		{
			return false;
		}
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (Scene != _1.Scene)
		{
			return false;
		}
		if (BGM != _1.BGM)
		{
			return false;
		}
		if (ActivityID != _1.ActivityID)
		{
			return false;
		}
		if (Quit != _1.Quit)
		{
			return false;
		}
		if (StartID != _1.StartID)
		{
			return false;
		}
		if (EndID != _1.EndID)
		{
			return false;
		}
		if (RewardStartID != _1.RewardStartID)
		{
			return false;
		}
		if (RewardEndID != _1.RewardEndID)
		{
			return false;
		}
		if (StoreID != _1.StoreID)
		{
			return false;
		}
		if (UI != _1.UI)
		{
			return false;
		}
		if (SweepItem != _1.SweepItem)
		{
			return false;
		}
		if (PrefabResPath != _1.PrefabResPath)
		{
			return false;
		}
		if (BossChallengeID != _1.BossChallengeID)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Video != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Video);
		}
		if (VideoEnd != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(VideoEnd);
		}
		if (StartTimeline.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(StartTimeline);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)ActivityType);
		}
		if (Scene.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Scene);
		}
		if (BGM.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(BGM);
		}
		if (ActivityID != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ActivityID);
		}
		if (Quit != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Quit);
		}
		if (StartID != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(StartID);
		}
		if (EndID != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(EndID);
		}
		if (RewardStartID != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(RewardStartID);
		}
		if (RewardEndID != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(RewardEndID);
		}
		if (StoreID != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(StoreID);
		}
		if (UI != UnrealSeaUI.UnrealSeaUI_Default)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteEnum((int)UI);
		}
		if (SweepItem != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(SweepItem);
		}
		if (PrefabResPath.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(PrefabResPath);
		}
		if (BossChallengeID != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(BossChallengeID);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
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
	public void MergeFrom(ConfigDataUnrealSeaSetting _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Video != 0)
			{
				Video = _1.Video;
			}
			if (_1.VideoEnd != 0)
			{
				VideoEnd = _1.VideoEnd;
			}
			if (_1.StartTimeline.Length != 0)
			{
				StartTimeline = _1.StartTimeline;
			}
			if (_1.ActivityType != OperationalActivityType.OperationalActivityType_None)
			{
				ActivityType = _1.ActivityType;
			}
			if (_1.Scene.Length != 0)
			{
				Scene = _1.Scene;
			}
			if (_1.BGM.Length != 0)
			{
				BGM = _1.BGM;
			}
			if (_1.ActivityID != 0)
			{
				ActivityID = _1.ActivityID;
			}
			if (_1.Quit != 0)
			{
				Quit = _1.Quit;
			}
			if (_1.StartID != 0)
			{
				StartID = _1.StartID;
			}
			if (_1.EndID != 0)
			{
				EndID = _1.EndID;
			}
			if (_1.RewardStartID != 0)
			{
				RewardStartID = _1.RewardStartID;
			}
			if (_1.RewardEndID != 0)
			{
				RewardEndID = _1.RewardEndID;
			}
			if (_1.StoreID != 0)
			{
				StoreID = _1.StoreID;
			}
			if (_1.UI != UnrealSeaUI.UnrealSeaUI_Default)
			{
				UI = _1.UI;
			}
			if (_1.SweepItem != 0)
			{
				SweepItem = _1.SweepItem;
			}
			if (_1.PrefabResPath.Length != 0)
			{
				PrefabResPath = _1.PrefabResPath;
			}
			if (_1.BossChallengeID != 0)
			{
				BossChallengeID = _1.BossChallengeID;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Video = _1.ReadInt32();
				break;
			case 32u:
				VideoEnd = _1.ReadInt32();
				break;
			case 42u:
				StartTimeline = string.Intern(_1.ReadString());
				break;
			case 48u:
				ActivityType_ = (OperationalActivityType)_1.ReadEnum();
				break;
			case 58u:
				Scene = string.Intern(_1.ReadString());
				break;
			case 66u:
				BGM = string.Intern(_1.ReadString());
				break;
			case 72u:
				ActivityID = _1.ReadInt32();
				break;
			case 80u:
				Quit = _1.ReadInt32();
				break;
			case 88u:
				StartID = _1.ReadInt32();
				break;
			case 96u:
				EndID = _1.ReadInt32();
				break;
			case 104u:
				RewardStartID = _1.ReadInt32();
				break;
			case 112u:
				RewardEndID = _1.ReadInt32();
				break;
			case 120u:
				StoreID = _1.ReadInt32();
				break;
			case 128u:
				UI_ = (UnrealSeaUI)_1.ReadEnum();
				break;
			case 136u:
				SweepItem = _1.ReadInt32();
				break;
			case 146u:
				PrefabResPath = string.Intern(_1.ReadString());
				break;
			case 152u:
				BossChallengeID = _1.ReadInt32();
				break;
			case 162u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
