using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInitInfo : IMessage<ConfigDataInitInfo>, IMessage, IEquatable<ConfigDataInitInfo>, IDeepCloneable<ConfigDataInitInfo>
{
	private static readonly MessageParser<ConfigDataInitInfo> _parser = new MessageParser<ConfigDataInitInfo>(() => new ConfigDataInitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharacterIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CharacterIds_ = CommonFields.DefaultInts;

	public const int GoldFieldNumber = 4;

	private int Gold_;

	public const int CrystalFieldNumber = 5;

	private int Crystal_;

	public const int StartWorldFieldNumber = 6;

	private int StartWorld_;

	public const int StartWayPointEventIdFieldNumber = 7;

	private int StartWayPointEventId_;

	public const int StartXiJianWayPointEventIdFieldNumber = 8;

	private int StartXiJianWayPointEventId_;

	public const int ItemsFieldNumber = 9;

	private static readonly FieldCodec<ItemInfo> _repeated_Items_codec = FieldCodec.ForMessage(74u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Items_ = CommonFields.DefaultItemInfos;

	public const int ArenaTicketFieldNumber = 10;

	private int ArenaTicket_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public int Gold
	{
		get
		{
			return Gold_;
		}
		set
		{
			Gold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Crystal
	{
		get
		{
			return Crystal_;
		}
		set
		{
			Crystal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartWorld
	{
		get
		{
			return StartWorld_;
		}
		set
		{
			StartWorld_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartWayPointEventId
	{
		get
		{
			return StartWayPointEventId_;
		}
		set
		{
			StartWayPointEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartXiJianWayPointEventId
	{
		get
		{
			return StartXiJianWayPointEventId_;
		}
		set
		{
			StartXiJianWayPointEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Items => Items_;

	[DebuggerNonUserCode]
	public int ArenaTicket
	{
		get
		{
			return ArenaTicket_;
		}
		set
		{
			ArenaTicket_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataInitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInitInfo(ConfigDataInitInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterIds_ = _1.CharacterIds_.Clone();
		Gold_ = _1.Gold_;
		Crystal_ = _1.Crystal_;
		StartWorld_ = _1.StartWorld_;
		StartWayPointEventId_ = _1.StartWayPointEventId_;
		StartXiJianWayPointEventId_ = _1.StartXiJianWayPointEventId_;
		Items_ = _1.Items_.Clone();
		ArenaTicket_ = _1.ArenaTicket_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInitInfo Clone()
	{
		return new ConfigDataInitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataInitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInitInfo _1)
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
		if (!CharacterIds_.Equals(_1.CharacterIds_))
		{
			return false;
		}
		if (Gold != _1.Gold)
		{
			return false;
		}
		if (Crystal != _1.Crystal)
		{
			return false;
		}
		if (StartWorld != _1.StartWorld)
		{
			return false;
		}
		if (StartWayPointEventId != _1.StartWayPointEventId)
		{
			return false;
		}
		if (StartXiJianWayPointEventId != _1.StartXiJianWayPointEventId)
		{
			return false;
		}
		if (!Items_.Equals(_1.Items_))
		{
			return false;
		}
		if (ArenaTicket != _1.ArenaTicket)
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
		num ^= CharacterIds_.GetHashCode();
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (Crystal != 0)
		{
			num ^= Crystal.GetHashCode();
		}
		if (StartWorld != 0)
		{
			num ^= StartWorld.GetHashCode();
		}
		if (StartWayPointEventId != 0)
		{
			num ^= StartWayPointEventId.GetHashCode();
		}
		if (StartXiJianWayPointEventId != 0)
		{
			num ^= StartXiJianWayPointEventId.GetHashCode();
		}
		num ^= Items_.GetHashCode();
		if (ArenaTicket != 0)
		{
			num ^= ArenaTicket.GetHashCode();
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
		CharacterIds_.WriteTo(_1, _repeated_CharacterIds_codec);
		if (Gold != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Gold);
		}
		if (Crystal != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Crystal);
		}
		if (StartWorld != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StartWorld);
		}
		if (StartWayPointEventId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(StartWayPointEventId);
		}
		if (StartXiJianWayPointEventId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(StartXiJianWayPointEventId);
		}
		Items_.WriteTo(_1, _repeated_Items_codec);
		if (ArenaTicket != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ArenaTicket);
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
		num += CharacterIds_.CalculateSize(_repeated_CharacterIds_codec);
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (Crystal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Crystal);
		}
		if (StartWorld != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartWorld);
		}
		if (StartWayPointEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartWayPointEventId);
		}
		if (StartXiJianWayPointEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartXiJianWayPointEventId);
		}
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (ArenaTicket != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaTicket);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInitInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CharacterIds_ == CommonFields.DefaultInts)
		{
			CharacterIds_ = CommonFields.TempInts;
			CharacterIds_.Add(_1.CharacterIds_);
			if (CharacterIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterIds_.Add(_1.CharacterIds_);
		}
		if (_1.Gold != 0)
		{
			Gold = _1.Gold;
		}
		if (_1.Crystal != 0)
		{
			Crystal = _1.Crystal;
		}
		if (_1.StartWorld != 0)
		{
			StartWorld = _1.StartWorld;
		}
		if (_1.StartWayPointEventId != 0)
		{
			StartWayPointEventId = _1.StartWayPointEventId;
		}
		if (_1.StartXiJianWayPointEventId != 0)
		{
			StartXiJianWayPointEventId = _1.StartXiJianWayPointEventId;
		}
		if (Items_ == CommonFields.DefaultItemInfos)
		{
			Items_ = CommonFields.TempItemInfos;
			Items_.Add(_1.Items_);
			if (Items_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Items_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Items_.Add(_1.Items_);
		}
		if (_1.ArenaTicket != 0)
		{
			ArenaTicket = _1.ArenaTicket;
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
			case 26u:
				if (CharacterIds_ == CommonFields.DefaultInts)
				{
					CharacterIds_ = CommonFields.TempInts;
					CharacterIds_.AddEntriesFrom(_1, _repeated_CharacterIds_codec);
					if (CharacterIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterIds_.AddEntriesFrom(_1, _repeated_CharacterIds_codec);
				}
				break;
			case 32u:
				Gold = _1.ReadInt32();
				break;
			case 40u:
				Crystal = _1.ReadInt32();
				break;
			case 48u:
				StartWorld = _1.ReadInt32();
				break;
			case 56u:
				StartWayPointEventId = _1.ReadInt32();
				break;
			case 64u:
				StartXiJianWayPointEventId = _1.ReadInt32();
				break;
			case 74u:
				if (Items_ == CommonFields.DefaultItemInfos)
				{
					Items_ = CommonFields.TempItemInfos;
					Items_.AddEntriesFrom(_1, _repeated_Items_codec);
					if (Items_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Items_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Items_.AddEntriesFrom(_1, _repeated_Items_codec);
				}
				break;
			case 80u:
				ArenaTicket = _1.ReadInt32();
				break;
			}
		}
	}
}
