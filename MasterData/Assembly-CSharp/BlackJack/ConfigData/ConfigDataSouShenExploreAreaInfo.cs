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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string TimeTip => ConfigDataUtils._0024MGb(TimeTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreAreaInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreAreaInfo(ConfigDataSouShenExploreAreaInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockEventId_ = _1.UnlockEventId_;
		ScenePath_ = _1.ScenePath_;
		MiniMapPath_ = _1.MiniMapPath_;
		CutInVideoID_ = _1.CutInVideoID_;
		FirstEventId_ = _1.FirstEventId_;
		PlayerPrefabPath_ = _1.PlayerPrefabPath_;
		HideLuanKongBtn_ = _1.HideLuanKongBtn_;
		HideTimeChange_ = _1.HideTimeChange_;
		NameStrKey_ = _1.NameStrKey_;
		TimeTipStrKey_ = _1.TimeTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenExploreAreaInfo Clone()
	{
		return new ConfigDataSouShenExploreAreaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenExploreAreaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenExploreAreaInfo _1)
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
		if (UnlockEventId != _1.UnlockEventId)
		{
			return false;
		}
		if (ScenePath != _1.ScenePath)
		{
			return false;
		}
		if (MiniMapPath != _1.MiniMapPath)
		{
			return false;
		}
		if (CutInVideoID != _1.CutInVideoID)
		{
			return false;
		}
		if (FirstEventId != _1.FirstEventId)
		{
			return false;
		}
		if (PlayerPrefabPath != _1.PlayerPrefabPath)
		{
			return false;
		}
		if (HideLuanKongBtn != _1.HideLuanKongBtn)
		{
			return false;
		}
		if (HideTimeChange != _1.HideTimeChange)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (TimeTipStrKey != _1.TimeTipStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UnlockEventId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockEventId);
		}
		if (ScenePath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ScenePath);
		}
		if (MiniMapPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(MiniMapPath);
		}
		if (CutInVideoID != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CutInVideoID);
		}
		if (FirstEventId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FirstEventId);
		}
		if (PlayerPrefabPath.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(PlayerPrefabPath);
		}
		if (HideLuanKongBtn)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(HideLuanKongBtn);
		}
		if (HideTimeChange)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(HideTimeChange);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
		}
		if (TimeTipStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(TimeTipStrKey);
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
	public void MergeFrom(ConfigDataSouShenExploreAreaInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UnlockEventId != 0)
			{
				UnlockEventId = _1.UnlockEventId;
			}
			if (_1.ScenePath.Length != 0)
			{
				ScenePath = _1.ScenePath;
			}
			if (_1.MiniMapPath.Length != 0)
			{
				MiniMapPath = _1.MiniMapPath;
			}
			if (_1.CutInVideoID != 0)
			{
				CutInVideoID = _1.CutInVideoID;
			}
			if (_1.FirstEventId != 0)
			{
				FirstEventId = _1.FirstEventId;
			}
			if (_1.PlayerPrefabPath.Length != 0)
			{
				PlayerPrefabPath = _1.PlayerPrefabPath;
			}
			if (_1.HideLuanKongBtn)
			{
				HideLuanKongBtn = _1.HideLuanKongBtn;
			}
			if (_1.HideTimeChange)
			{
				HideTimeChange = _1.HideTimeChange;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.TimeTipStrKey.Length != 0)
			{
				TimeTipStrKey = _1.TimeTipStrKey;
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
				UnlockEventId = _1.ReadInt32();
				break;
			case 34u:
				ScenePath = string.Intern(_1.ReadString());
				break;
			case 42u:
				MiniMapPath = string.Intern(_1.ReadString());
				break;
			case 48u:
				CutInVideoID = _1.ReadInt32();
				break;
			case 56u:
				FirstEventId = _1.ReadInt32();
				break;
			case 66u:
				PlayerPrefabPath = string.Intern(_1.ReadString());
				break;
			case 72u:
				HideLuanKongBtn = _1.ReadBool();
				break;
			case 80u:
				HideTimeChange = _1.ReadBool();
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				TimeTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
