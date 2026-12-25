using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenExploreAreaInfo : IMessage<ConfigDataSouShenExploreAreaInfo>, IMessage, IEquatable<ConfigDataSouShenExploreAreaInfo>, IDeepCloneable<ConfigDataSouShenExploreAreaInfo>
{
	private static readonly MessageParser<ConfigDataSouShenExploreAreaInfo> _parser = new MessageParser<ConfigDataSouShenExploreAreaInfo>(() => new ConfigDataSouShenExploreAreaInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockEventIdFieldNumber = 3;

	private int UnlockEventId_;

	public const int ScenePathFieldNumber = 4;

	private string ScenePath_ = "";

	public const int MiniMapPathFieldNumber = 5;

	private string MiniMapPath_ = "";

	public const int CutInVideoIDFieldNumber = 6;

	private int CutInVideoID_;

	public const int FirstEventIdFieldNumber = 7;

	private int FirstEventId_;

	public const int PlayerPrefabPathFieldNumber = 8;

	private string PlayerPrefabPath_ = "";

	public const int HideLuanKongBtnFieldNumber = 9;

	private bool HideLuanKongBtn_;

	public const int HideTimeChangeFieldNumber = 10;

	private bool HideTimeChange_;

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public const int TimeTipStrKeyFieldNumber = 12;

	private string TimeTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenExploreAreaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenExploreAreaInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MiniMapPath
	{
		get
		{
			return MiniMapPath_;
		}
		set
		{
			MiniMapPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int FirstEventId
	{
		get
		{
			return FirstEventId_;
		}
		set
		{
			FirstEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PlayerPrefabPath
	{
		get
		{
			return PlayerPrefabPath_;
		}
		set
		{
			PlayerPrefabPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HideLuanKongBtn
	{
		get
		{
			return HideLuanKongBtn_;
		}
		set
		{
			HideLuanKongBtn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HideTimeChange
	{
		get
		{
			return HideTimeChange_;
		}
		set
		{
			HideTimeChange_ = value;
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
	public string TimeTipStrKey
	{
		get
		{
			return TimeTipStrKey_;
		}
		set
		{
			TimeTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TimeTip => ConfigDataUtils._0024Shb(TimeTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreAreaInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreAreaInfo(ConfigDataSouShenExploreAreaInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockEventId_ = p1.UnlockEventId_;
		ScenePath_ = p1.ScenePath_;
		MiniMapPath_ = p1.MiniMapPath_;
		CutInVideoID_ = p1.CutInVideoID_;
		FirstEventId_ = p1.FirstEventId_;
		PlayerPrefabPath_ = p1.PlayerPrefabPath_;
		HideLuanKongBtn_ = p1.HideLuanKongBtn_;
		HideTimeChange_ = p1.HideTimeChange_;
		NameStrKey_ = p1.NameStrKey_;
		TimeTipStrKey_ = p1.TimeTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreAreaInfo Clone()
	{
		return new ConfigDataSouShenExploreAreaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenExploreAreaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenExploreAreaInfo p1)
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
		if (UnlockEventId != p1.UnlockEventId)
		{
			return false;
		}
		if (ScenePath != p1.ScenePath)
		{
			return false;
		}
		if (MiniMapPath != p1.MiniMapPath)
		{
			return false;
		}
		if (CutInVideoID != p1.CutInVideoID)
		{
			return false;
		}
		if (FirstEventId != p1.FirstEventId)
		{
			return false;
		}
		if (PlayerPrefabPath != p1.PlayerPrefabPath)
		{
			return false;
		}
		if (HideLuanKongBtn != p1.HideLuanKongBtn)
		{
			return false;
		}
		if (HideTimeChange != p1.HideTimeChange)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (TimeTipStrKey != p1.TimeTipStrKey)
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
		if (UnlockEventId != 0)
		{
			num ^= UnlockEventId.GetHashCode();
		}
		if (ScenePath.Length != 0)
		{
			num ^= ScenePath.GetHashCode();
		}
		if (MiniMapPath.Length != 0)
		{
			num ^= MiniMapPath.GetHashCode();
		}
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
		}
		if (FirstEventId != 0)
		{
			num ^= FirstEventId.GetHashCode();
		}
		if (PlayerPrefabPath.Length != 0)
		{
			num ^= PlayerPrefabPath.GetHashCode();
		}
		if (HideLuanKongBtn)
		{
			num ^= HideLuanKongBtn.GetHashCode();
		}
		if (HideTimeChange)
		{
			num ^= HideTimeChange.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (TimeTipStrKey.Length != 0)
		{
			num ^= TimeTipStrKey.GetHashCode();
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
		if (UnlockEventId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockEventId);
		}
		if (ScenePath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ScenePath);
		}
		if (MiniMapPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(MiniMapPath);
		}
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CutInVideoID);
		}
		if (FirstEventId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FirstEventId);
		}
		if (PlayerPrefabPath.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(PlayerPrefabPath);
		}
		if (HideLuanKongBtn)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(HideLuanKongBtn);
		}
		if (HideTimeChange)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(HideTimeChange);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
		}
		if (TimeTipStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(TimeTipStrKey);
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
		if (UnlockEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockEventId);
		}
		if (ScenePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScenePath);
		}
		if (MiniMapPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MiniMapPath);
		}
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (FirstEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEventId);
		}
		if (PlayerPrefabPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerPrefabPath);
		}
		if (HideLuanKongBtn)
		{
			num += 2;
		}
		if (HideTimeChange)
		{
			num += 2;
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (TimeTipStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TimeTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenExploreAreaInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UnlockEventId != 0)
			{
				UnlockEventId = p1.UnlockEventId;
			}
			if (p1.ScenePath.Length != 0)
			{
				ScenePath = p1.ScenePath;
			}
			if (p1.MiniMapPath.Length != 0)
			{
				MiniMapPath = p1.MiniMapPath;
			}
			if (p1.CutInVideoID != 0)
			{
				CutInVideoID = p1.CutInVideoID;
			}
			if (p1.FirstEventId != 0)
			{
				FirstEventId = p1.FirstEventId;
			}
			if (p1.PlayerPrefabPath.Length != 0)
			{
				PlayerPrefabPath = p1.PlayerPrefabPath;
			}
			if (p1.HideLuanKongBtn)
			{
				HideLuanKongBtn = p1.HideLuanKongBtn;
			}
			if (p1.HideTimeChange)
			{
				HideTimeChange = p1.HideTimeChange;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.TimeTipStrKey.Length != 0)
			{
				TimeTipStrKey = p1.TimeTipStrKey;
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
				UnlockEventId = p1.ReadInt32();
				break;
			case 34u:
				ScenePath = string.Intern(p1.ReadString());
				break;
			case 42u:
				MiniMapPath = string.Intern(p1.ReadString());
				break;
			case 48u:
				CutInVideoID = p1.ReadInt32();
				break;
			case 56u:
				FirstEventId = p1.ReadInt32();
				break;
			case 66u:
				PlayerPrefabPath = string.Intern(p1.ReadString());
				break;
			case 72u:
				HideLuanKongBtn = p1.ReadBool();
				break;
			case 80u:
				HideTimeChange = p1.ReadBool();
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				TimeTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
