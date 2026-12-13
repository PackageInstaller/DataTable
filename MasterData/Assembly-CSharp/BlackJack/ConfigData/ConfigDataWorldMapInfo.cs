using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWorldMapInfo : IMessage<ConfigDataWorldMapInfo>, IMessage, IEquatable<ConfigDataWorldMapInfo>, IDeepCloneable<ConfigDataWorldMapInfo>
{
	public Dictionary<int, ConfigDataWayPointChapterInfo> ChapterId2Info = new Dictionary<int, ConfigDataWayPointChapterInfo>();

	private static readonly MessageParser<ConfigDataWorldMapInfo> _parser = new MessageParser<ConfigDataWorldMapInfo>(() => new ConfigDataWorldMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private WorldMapType Type_;

	public const int GroupIdFieldNumber = 4;

	private int GroupId_;

	public const int StartWayPointFieldNumber = 5;

	private int StartWayPoint_;

	public const int ReturnWorldMapIdFieldNumber = 6;

	private int ReturnWorldMapId_;

	public const int UnlockCondFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int WorldMapFieldNumber = 8;

	private string WorldMap_ = "";

	public const int BackgroundWidthFieldNumber = 9;

	private int BackgroundWidth_;

	public const int BackgroundHeightFieldNumber = 10;

	private int BackgroundHeight_;

	public const int BackgroundOffsetXFieldNumber = 11;

	private int BackgroundOffsetX_;

	public const int BackgroundOffsetYFieldNumber = 12;

	private int BackgroundOffsetY_;

	public const int BackgroundMusicFieldNumber = 13;

	private string BackgroundMusic_ = "";

	public const int ShowStageEventIdFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_ShowStageEventId_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> ShowStageEventId_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 15;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 16;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWorldMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWorldMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public WorldMapType Type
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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartWayPoint
	{
		get
		{
			return StartWayPoint_;
		}
		set
		{
			StartWayPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReturnWorldMapId
	{
		get
		{
			return ReturnWorldMapId_;
		}
		set
		{
			ReturnWorldMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public string WorldMap
	{
		get
		{
			return WorldMap_;
		}
		set
		{
			WorldMap_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BackgroundWidth
	{
		get
		{
			return BackgroundWidth_;
		}
		set
		{
			BackgroundWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BackgroundHeight
	{
		get
		{
			return BackgroundHeight_;
		}
		set
		{
			BackgroundHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BackgroundOffsetX
	{
		get
		{
			return BackgroundOffsetX_;
		}
		set
		{
			BackgroundOffsetX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BackgroundOffsetY
	{
		get
		{
			return BackgroundOffsetY_;
		}
		set
		{
			BackgroundOffsetY_ = value;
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
	public RepeatedField<int> ShowStageEventId => ShowStageEventId_;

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

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataWorldMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWorldMapInfo(ConfigDataWorldMapInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		GroupId_ = _1.GroupId_;
		StartWayPoint_ = _1.StartWayPoint_;
		ReturnWorldMapId_ = _1.ReturnWorldMapId_;
		UnlockCond_ = _1.UnlockCond_.Clone();
		WorldMap_ = _1.WorldMap_;
		BackgroundWidth_ = _1.BackgroundWidth_;
		BackgroundHeight_ = _1.BackgroundHeight_;
		BackgroundOffsetX_ = _1.BackgroundOffsetX_;
		BackgroundOffsetY_ = _1.BackgroundOffsetY_;
		BackgroundMusic_ = _1.BackgroundMusic_;
		ShowStageEventId_ = _1.ShowStageEventId_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWorldMapInfo Clone()
	{
		return new ConfigDataWorldMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWorldMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWorldMapInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (StartWayPoint != _1.StartWayPoint)
		{
			return false;
		}
		if (ReturnWorldMapId != _1.ReturnWorldMapId)
		{
			return false;
		}
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (WorldMap != _1.WorldMap)
		{
			return false;
		}
		if (BackgroundWidth != _1.BackgroundWidth)
		{
			return false;
		}
		if (BackgroundHeight != _1.BackgroundHeight)
		{
			return false;
		}
		if (BackgroundOffsetX != _1.BackgroundOffsetX)
		{
			return false;
		}
		if (BackgroundOffsetY != _1.BackgroundOffsetY)
		{
			return false;
		}
		if (BackgroundMusic != _1.BackgroundMusic)
		{
			return false;
		}
		if (!ShowStageEventId_.Equals(_1.ShowStageEventId_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (Type != WorldMapType.WorldMapType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (StartWayPoint != 0)
		{
			num ^= StartWayPoint.GetHashCode();
		}
		if (ReturnWorldMapId != 0)
		{
			num ^= ReturnWorldMapId.GetHashCode();
		}
		num ^= UnlockCond_.GetHashCode();
		if (WorldMap.Length != 0)
		{
			num ^= WorldMap.GetHashCode();
		}
		if (BackgroundWidth != 0)
		{
			num ^= BackgroundWidth.GetHashCode();
		}
		if (BackgroundHeight != 0)
		{
			num ^= BackgroundHeight.GetHashCode();
		}
		if (BackgroundOffsetX != 0)
		{
			num ^= BackgroundOffsetX.GetHashCode();
		}
		if (BackgroundOffsetY != 0)
		{
			num ^= BackgroundOffsetY.GetHashCode();
		}
		if (BackgroundMusic.Length != 0)
		{
			num ^= BackgroundMusic.GetHashCode();
		}
		num ^= ShowStageEventId_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (Type != WorldMapType.WorldMapType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GroupId);
		}
		if (StartWayPoint != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StartWayPoint);
		}
		if (ReturnWorldMapId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ReturnWorldMapId);
		}
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (WorldMap.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(WorldMap);
		}
		if (BackgroundWidth != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BackgroundWidth);
		}
		if (BackgroundHeight != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(BackgroundHeight);
		}
		if (BackgroundOffsetX != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BackgroundOffsetX);
		}
		if (BackgroundOffsetY != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(BackgroundOffsetY);
		}
		if (BackgroundMusic.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(BackgroundMusic);
		}
		ShowStageEventId_.WriteTo(_1, _repeated_ShowStageEventId_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(DescStrKey);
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
		if (Type != WorldMapType.WorldMapType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (StartWayPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartWayPoint);
		}
		if (ReturnWorldMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReturnWorldMapId);
		}
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (WorldMap.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WorldMap);
		}
		if (BackgroundWidth != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackgroundWidth);
		}
		if (BackgroundHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackgroundHeight);
		}
		if (BackgroundOffsetX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackgroundOffsetX);
		}
		if (BackgroundOffsetY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackgroundOffsetY);
		}
		if (BackgroundMusic.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BackgroundMusic);
		}
		num += ShowStageEventId_.CalculateSize(_repeated_ShowStageEventId_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWorldMapInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != WorldMapType.WorldMapType_Unknow)
		{
			Type = _1.Type;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.StartWayPoint != 0)
		{
			StartWayPoint = _1.StartWayPoint;
		}
		if (_1.ReturnWorldMapId != 0)
		{
			ReturnWorldMapId = _1.ReturnWorldMapId;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(_1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(_1.UnlockCond_);
		}
		if (_1.WorldMap.Length != 0)
		{
			WorldMap = _1.WorldMap;
		}
		if (_1.BackgroundWidth != 0)
		{
			BackgroundWidth = _1.BackgroundWidth;
		}
		if (_1.BackgroundHeight != 0)
		{
			BackgroundHeight = _1.BackgroundHeight;
		}
		if (_1.BackgroundOffsetX != 0)
		{
			BackgroundOffsetX = _1.BackgroundOffsetX;
		}
		if (_1.BackgroundOffsetY != 0)
		{
			BackgroundOffsetY = _1.BackgroundOffsetY;
		}
		if (_1.BackgroundMusic.Length != 0)
		{
			BackgroundMusic = _1.BackgroundMusic;
		}
		if (ShowStageEventId_ == CommonFields.DefaultInts)
		{
			ShowStageEventId_ = CommonFields.TempInts;
			ShowStageEventId_.Add(_1.ShowStageEventId_);
			if (ShowStageEventId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowStageEventId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowStageEventId_.Add(_1.ShowStageEventId_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				Type_ = (WorldMapType)_1.ReadEnum();
				break;
			case 32u:
				GroupId = _1.ReadInt32();
				break;
			case 40u:
				StartWayPoint = _1.ReadInt32();
				break;
			case 48u:
				ReturnWorldMapId = _1.ReadInt32();
				break;
			case 58u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			case 66u:
				WorldMap = string.Intern(_1.ReadString());
				break;
			case 72u:
				BackgroundWidth = _1.ReadInt32();
				break;
			case 80u:
				BackgroundHeight = _1.ReadInt32();
				break;
			case 88u:
				BackgroundOffsetX = _1.ReadInt32();
				break;
			case 96u:
				BackgroundOffsetY = _1.ReadInt32();
				break;
			case 106u:
				BackgroundMusic = string.Intern(_1.ReadString());
				break;
			case 112u:
			case 114u:
				if (ShowStageEventId_ == CommonFields.DefaultInts)
				{
					ShowStageEventId_ = CommonFields.TempInts;
					ShowStageEventId_.AddEntriesFrom(_1, _repeated_ShowStageEventId_codec);
					if (ShowStageEventId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowStageEventId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowStageEventId_.AddEntriesFrom(_1, _repeated_ShowStageEventId_codec);
				}
				break;
			case 122u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
