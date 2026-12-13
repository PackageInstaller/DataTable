using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPVPLobbyRoomTagInfo : IMessage<ConfigDataPVPLobbyRoomTagInfo>, IMessage, IEquatable<ConfigDataPVPLobbyRoomTagInfo>, IDeepCloneable<ConfigDataPVPLobbyRoomTagInfo>
{
	private static readonly MessageParser<ConfigDataPVPLobbyRoomTagInfo> _parser = new MessageParser<ConfigDataPVPLobbyRoomTagInfo>(() => new ConfigDataPVPLobbyRoomTagInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RoomTagConditionFieldNumber = 3;

	private static readonly FieldCodec<TagCondition> _repeated_RoomTagCondition_codec = FieldCodec.ForMessage(26u, TagCondition.Parser);

	private RepeatedField<TagCondition> RoomTagCondition_ = CommonFields.DefaultTagConditions;

	public const int BattleModesFieldNumber = 4;

	private static readonly FieldCodec<PVPLobbyBattleModeType> _repeated_BattleModes_codec = FieldCodec.ForEnum(34u, (PVPLobbyBattleModeType result) => (int)result, (int result) => (PVPLobbyBattleModeType)result);

	private RepeatedField<PVPLobbyBattleModeType> BattleModes_ = CommonFields.DefaultPVPLobbyBattleModeTypes;

	public const int TagColorIdFieldNumber = 5;

	private int TagColorId_;

	public const int GroupIdFieldNumber = 6;

	private int GroupId_;

	public const int TagNameStrKeyFieldNumber = 7;

	private string TagNameStrKey_ = "";

	public const int TagDescStrKeyFieldNumber = 8;

	private string TagDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPVPLobbyRoomTagInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPVPLobbyRoomTagInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<TagCondition> RoomTagCondition => RoomTagCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<PVPLobbyBattleModeType> BattleModes => BattleModes_;

	[DebuggerNonUserCode]
	public int TagColorId
	{
		get
		{
			return TagColorId_;
		}
		set
		{
			TagColorId_ = value;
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
	public string TagNameStrKey
	{
		get
		{
			return TagNameStrKey_;
		}
		set
		{
			TagNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TagName => ConfigDataUtils._0024MGb(TagNameStrKey);

	[DebuggerNonUserCode]
	public string TagDescStrKey
	{
		get
		{
			return TagDescStrKey_;
		}
		set
		{
			TagDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TagDesc => ConfigDataUtils._0024MGb(TagDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyRoomTagInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyRoomTagInfo(ConfigDataPVPLobbyRoomTagInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RoomTagCondition_ = _1.RoomTagCondition_.Clone();
		BattleModes_ = _1.BattleModes_.Clone();
		TagColorId_ = _1.TagColorId_;
		GroupId_ = _1.GroupId_;
		TagNameStrKey_ = _1.TagNameStrKey_;
		TagDescStrKey_ = _1.TagDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyRoomTagInfo Clone()
	{
		return new ConfigDataPVPLobbyRoomTagInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPVPLobbyRoomTagInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPVPLobbyRoomTagInfo _1)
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
		if (!RoomTagCondition_.Equals(_1.RoomTagCondition_))
		{
			return false;
		}
		if (!BattleModes_.Equals(_1.BattleModes_))
		{
			return false;
		}
		if (TagColorId != _1.TagColorId)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (TagNameStrKey != _1.TagNameStrKey)
		{
			return false;
		}
		if (TagDescStrKey != _1.TagDescStrKey)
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
		num ^= RoomTagCondition_.GetHashCode();
		num ^= BattleModes_.GetHashCode();
		if (TagColorId != 0)
		{
			num ^= TagColorId.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (TagNameStrKey.Length != 0)
		{
			num ^= TagNameStrKey.GetHashCode();
		}
		if (TagDescStrKey.Length != 0)
		{
			num ^= TagDescStrKey.GetHashCode();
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
		RoomTagCondition_.WriteTo(_1, _repeated_RoomTagCondition_codec);
		BattleModes_.WriteTo(_1, _repeated_BattleModes_codec);
		if (TagColorId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TagColorId);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GroupId);
		}
		if (TagNameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(TagNameStrKey);
		}
		if (TagDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(TagDescStrKey);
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
		num += RoomTagCondition_.CalculateSize(_repeated_RoomTagCondition_codec);
		num += BattleModes_.CalculateSize(_repeated_BattleModes_codec);
		if (TagColorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagColorId);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (TagNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TagNameStrKey);
		}
		if (TagDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TagDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPVPLobbyRoomTagInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RoomTagCondition_ == CommonFields.DefaultTagConditions)
		{
			RoomTagCondition_ = CommonFields.TempTagConditions;
			RoomTagCondition_.Add(_1.RoomTagCondition_);
			if (RoomTagCondition_.Count != 0)
			{
				CommonFields.TempTagConditions = new RepeatedField<TagCondition>();
			}
			else
			{
				RoomTagCondition_ = CommonFields.DefaultTagConditions;
			}
		}
		else
		{
			RoomTagCondition_.Add(_1.RoomTagCondition_);
		}
		if (BattleModes_ == CommonFields.DefaultPVPLobbyBattleModeTypes)
		{
			BattleModes_ = CommonFields.TempPVPLobbyBattleModeTypes;
			BattleModes_.Add(_1.BattleModes_);
			if (BattleModes_.Count != 0)
			{
				CommonFields.TempPVPLobbyBattleModeTypes = new RepeatedField<PVPLobbyBattleModeType>();
			}
			else
			{
				BattleModes_ = CommonFields.DefaultPVPLobbyBattleModeTypes;
			}
		}
		else
		{
			BattleModes_.Add(_1.BattleModes_);
		}
		if (_1.TagColorId != 0)
		{
			TagColorId = _1.TagColorId;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.TagNameStrKey.Length != 0)
		{
			TagNameStrKey = _1.TagNameStrKey;
		}
		if (_1.TagDescStrKey.Length != 0)
		{
			TagDescStrKey = _1.TagDescStrKey;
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
			case 26u:
				if (RoomTagCondition_ == CommonFields.DefaultTagConditions)
				{
					RoomTagCondition_ = CommonFields.TempTagConditions;
					RoomTagCondition_.AddEntriesFrom(_1, _repeated_RoomTagCondition_codec);
					if (RoomTagCondition_.Count != 0)
					{
						CommonFields.TempTagConditions = new RepeatedField<TagCondition>();
					}
					else
					{
						RoomTagCondition_ = CommonFields.DefaultTagConditions;
					}
				}
				else
				{
					RoomTagCondition_.AddEntriesFrom(_1, _repeated_RoomTagCondition_codec);
				}
				break;
			case 32u:
			case 34u:
				if (BattleModes_ == CommonFields.DefaultPVPLobbyBattleModeTypes)
				{
					BattleModes_ = CommonFields.TempPVPLobbyBattleModeTypes;
					BattleModes_.AddEntriesFrom(_1, _repeated_BattleModes_codec);
					if (BattleModes_.Count != 0)
					{
						CommonFields.TempPVPLobbyBattleModeTypes = new RepeatedField<PVPLobbyBattleModeType>();
					}
					else
					{
						BattleModes_ = CommonFields.DefaultPVPLobbyBattleModeTypes;
					}
				}
				else
				{
					BattleModes_.AddEntriesFrom(_1, _repeated_BattleModes_codec);
				}
				break;
			case 40u:
				TagColorId = _1.ReadInt32();
				break;
			case 48u:
				GroupId = _1.ReadInt32();
				break;
			case 58u:
				TagNameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				TagDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
