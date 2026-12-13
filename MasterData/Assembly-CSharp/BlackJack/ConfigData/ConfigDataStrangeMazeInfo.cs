using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStrangeMazeInfo : IMessage<ConfigDataStrangeMazeInfo>, IMessage, IEquatable<ConfigDataStrangeMazeInfo>, IDeepCloneable<ConfigDataStrangeMazeInfo>
{
	public static Dictionary<int, ConfigDataStrangeMazeInfo> Activity2Info = new Dictionary<int, ConfigDataStrangeMazeInfo>();

	private static readonly MessageParser<ConfigDataStrangeMazeInfo> _parser = new MessageParser<ConfigDataStrangeMazeInfo>(() => new ConfigDataStrangeMazeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int KeyItemIdFieldNumber = 4;

	private int KeyItemId_;

	public const int KeyEventsFieldNumber = 5;

	private static readonly FieldCodec<IntPair> _repeated_KeyEvents_codec = FieldCodec.ForMessage(42u, IntPair.Parser);

	private RepeatedField<IntPair> KeyEvents_ = CommonFields.DefaultIntPairs;

	public const int BossEventGroupIdFieldNumber = 6;

	private int BossEventGroupId_;

	public const int WorldMapIdFieldNumber = 7;

	private int WorldMapId_;

	public const int BossNormalEventInfoFieldNumber = 8;

	private static readonly FieldCodec<WayAndEventId> _repeated_BossNormalEventInfo_codec = FieldCodec.ForMessage(66u, WayAndEventId.Parser);

	private RepeatedField<WayAndEventId> BossNormalEventInfo_ = CommonFields.DefaultWayAndEventIds;

	public const int UnLockedEventsFieldNumber = 9;

	private static readonly FieldCodec<IntPair> _repeated_UnLockedEvents_codec = FieldCodec.ForMessage(74u, IntPair.Parser);

	private RepeatedField<IntPair> UnLockedEvents_ = CommonFields.DefaultIntPairs;

	public const int ShowItemsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_ShowItems_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> ShowItems_ = CommonFields.DefaultInts;

	public const int TitleStrKeyFieldNumber = 11;

	private string TitleStrKey_ = "";

	public const int ContentStrKeyFieldNumber = 12;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStrangeMazeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStrangeMazeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KeyItemId
	{
		get
		{
			return KeyItemId_;
		}
		set
		{
			KeyItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> KeyEvents => KeyEvents_;

	[DebuggerNonUserCode]
	public int BossEventGroupId
	{
		get
		{
			return BossEventGroupId_;
		}
		set
		{
			BossEventGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WorldMapId
	{
		get
		{
			return WorldMapId_;
		}
		set
		{
			WorldMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<WayAndEventId> BossNormalEventInfo => BossNormalEventInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> UnLockedEvents => UnLockedEvents_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowItems => ShowItems_;

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(TitleStrKey);

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024kGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataStrangeMazeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStrangeMazeInfo(ConfigDataStrangeMazeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		KeyItemId_ = _1.KeyItemId_;
		KeyEvents_ = _1.KeyEvents_.Clone();
		BossEventGroupId_ = _1.BossEventGroupId_;
		WorldMapId_ = _1.WorldMapId_;
		BossNormalEventInfo_ = _1.BossNormalEventInfo_.Clone();
		UnLockedEvents_ = _1.UnLockedEvents_.Clone();
		ShowItems_ = _1.ShowItems_.Clone();
		TitleStrKey_ = _1.TitleStrKey_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStrangeMazeInfo Clone()
	{
		return new ConfigDataStrangeMazeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStrangeMazeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStrangeMazeInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (KeyItemId != _1.KeyItemId)
		{
			return false;
		}
		if (!KeyEvents_.Equals(_1.KeyEvents_))
		{
			return false;
		}
		if (BossEventGroupId != _1.BossEventGroupId)
		{
			return false;
		}
		if (WorldMapId != _1.WorldMapId)
		{
			return false;
		}
		if (!BossNormalEventInfo_.Equals(_1.BossNormalEventInfo_))
		{
			return false;
		}
		if (!UnLockedEvents_.Equals(_1.UnLockedEvents_))
		{
			return false;
		}
		if (!ShowItems_.Equals(_1.ShowItems_))
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != _1.ContentStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (KeyItemId != 0)
		{
			num ^= KeyItemId.GetHashCode();
		}
		num ^= KeyEvents_.GetHashCode();
		if (BossEventGroupId != 0)
		{
			num ^= BossEventGroupId.GetHashCode();
		}
		if (WorldMapId != 0)
		{
			num ^= WorldMapId.GetHashCode();
		}
		num ^= BossNormalEventInfo_.GetHashCode();
		num ^= UnLockedEvents_.GetHashCode();
		num ^= ShowItems_.GetHashCode();
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		if (KeyItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(KeyItemId);
		}
		KeyEvents_.WriteTo(_1, _repeated_KeyEvents_codec);
		if (BossEventGroupId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BossEventGroupId);
		}
		if (WorldMapId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WorldMapId);
		}
		BossNormalEventInfo_.WriteTo(_1, _repeated_BossNormalEventInfo_codec);
		UnLockedEvents_.WriteTo(_1, _repeated_UnLockedEvents_codec);
		ShowItems_.WriteTo(_1, _repeated_ShowItems_codec);
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(ContentStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (KeyItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeyItemId);
		}
		num += KeyEvents_.CalculateSize(_repeated_KeyEvents_codec);
		if (BossEventGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossEventGroupId);
		}
		if (WorldMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldMapId);
		}
		num += BossNormalEventInfo_.CalculateSize(_repeated_BossNormalEventInfo_codec);
		num += UnLockedEvents_.CalculateSize(_repeated_UnLockedEvents_codec);
		num += ShowItems_.CalculateSize(_repeated_ShowItems_codec);
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStrangeMazeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (_1.KeyItemId != 0)
		{
			KeyItemId = _1.KeyItemId;
		}
		if (KeyEvents_ == CommonFields.DefaultIntPairs)
		{
			KeyEvents_ = CommonFields.TempIntPairs;
			KeyEvents_.Add(_1.KeyEvents_);
			if (KeyEvents_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				KeyEvents_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			KeyEvents_.Add(_1.KeyEvents_);
		}
		if (_1.BossEventGroupId != 0)
		{
			BossEventGroupId = _1.BossEventGroupId;
		}
		if (_1.WorldMapId != 0)
		{
			WorldMapId = _1.WorldMapId;
		}
		if (BossNormalEventInfo_ == CommonFields.DefaultWayAndEventIds)
		{
			BossNormalEventInfo_ = CommonFields.TempWayAndEventIds;
			BossNormalEventInfo_.Add(_1.BossNormalEventInfo_);
			if (BossNormalEventInfo_.Count != 0)
			{
				CommonFields.TempWayAndEventIds = new RepeatedField<WayAndEventId>();
			}
			else
			{
				BossNormalEventInfo_ = CommonFields.DefaultWayAndEventIds;
			}
		}
		else
		{
			BossNormalEventInfo_.Add(_1.BossNormalEventInfo_);
		}
		if (UnLockedEvents_ == CommonFields.DefaultIntPairs)
		{
			UnLockedEvents_ = CommonFields.TempIntPairs;
			UnLockedEvents_.Add(_1.UnLockedEvents_);
			if (UnLockedEvents_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				UnLockedEvents_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			UnLockedEvents_.Add(_1.UnLockedEvents_);
		}
		if (ShowItems_ == CommonFields.DefaultInts)
		{
			ShowItems_ = CommonFields.TempInts;
			ShowItems_.Add(_1.ShowItems_);
			if (ShowItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowItems_.Add(_1.ShowItems_);
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.ContentStrKey.Length != 0)
		{
			ContentStrKey = _1.ContentStrKey;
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
				ActivityId = _1.ReadInt32();
				break;
			case 32u:
				KeyItemId = _1.ReadInt32();
				break;
			case 42u:
				if (KeyEvents_ == CommonFields.DefaultIntPairs)
				{
					KeyEvents_ = CommonFields.TempIntPairs;
					KeyEvents_.AddEntriesFrom(_1, _repeated_KeyEvents_codec);
					if (KeyEvents_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						KeyEvents_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					KeyEvents_.AddEntriesFrom(_1, _repeated_KeyEvents_codec);
				}
				break;
			case 48u:
				BossEventGroupId = _1.ReadInt32();
				break;
			case 56u:
				WorldMapId = _1.ReadInt32();
				break;
			case 66u:
				if (BossNormalEventInfo_ == CommonFields.DefaultWayAndEventIds)
				{
					BossNormalEventInfo_ = CommonFields.TempWayAndEventIds;
					BossNormalEventInfo_.AddEntriesFrom(_1, _repeated_BossNormalEventInfo_codec);
					if (BossNormalEventInfo_.Count != 0)
					{
						CommonFields.TempWayAndEventIds = new RepeatedField<WayAndEventId>();
					}
					else
					{
						BossNormalEventInfo_ = CommonFields.DefaultWayAndEventIds;
					}
				}
				else
				{
					BossNormalEventInfo_.AddEntriesFrom(_1, _repeated_BossNormalEventInfo_codec);
				}
				break;
			case 74u:
				if (UnLockedEvents_ == CommonFields.DefaultIntPairs)
				{
					UnLockedEvents_ = CommonFields.TempIntPairs;
					UnLockedEvents_.AddEntriesFrom(_1, _repeated_UnLockedEvents_codec);
					if (UnLockedEvents_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						UnLockedEvents_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					UnLockedEvents_.AddEntriesFrom(_1, _repeated_UnLockedEvents_codec);
				}
				break;
			case 80u:
			case 82u:
				if (ShowItems_ == CommonFields.DefaultInts)
				{
					ShowItems_ = CommonFields.TempInts;
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
					if (ShowItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
				}
				break;
			case 90u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
