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
	public ConfigDataInitInfo(ConfigDataInitInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterIds_ = p1.CharacterIds_.Clone();
		Gold_ = p1.Gold_;
		Crystal_ = p1.Crystal_;
		StartWorld_ = p1.StartWorld_;
		StartWayPointEventId_ = p1.StartWayPointEventId_;
		StartXiJianWayPointEventId_ = p1.StartXiJianWayPointEventId_;
		Items_ = p1.Items_.Clone();
		ArenaTicket_ = p1.ArenaTicket_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInitInfo Clone()
	{
		return new ConfigDataInitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataInitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInitInfo p1)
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
		if (!CharacterIds_.Equals(p1.CharacterIds_))
		{
			return false;
		}
		if (Gold != p1.Gold)
		{
			return false;
		}
		if (Crystal != p1.Crystal)
		{
			return false;
		}
		if (StartWorld != p1.StartWorld)
		{
			return false;
		}
		if (StartWayPointEventId != p1.StartWayPointEventId)
		{
			return false;
		}
		if (StartXiJianWayPointEventId != p1.StartXiJianWayPointEventId)
		{
			return false;
		}
		if (!Items_.Equals(p1.Items_))
		{
			return false;
		}
		if (ArenaTicket != p1.ArenaTicket)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		CharacterIds_.WriteTo(p1, _repeated_CharacterIds_codec);
		if (Gold != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Gold);
		}
		if (Crystal != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Crystal);
		}
		if (StartWorld != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(StartWorld);
		}
		if (StartWayPointEventId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(StartWayPointEventId);
		}
		if (StartXiJianWayPointEventId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(StartXiJianWayPointEventId);
		}
		Items_.WriteTo(p1, _repeated_Items_codec);
		if (ArenaTicket != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ArenaTicket);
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
	public void MergeFrom(ConfigDataInitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CharacterIds_ == CommonFields.DefaultInts)
		{
			CharacterIds_ = CommonFields.TempInts;
			CharacterIds_.Add(p1.CharacterIds_);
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
			CharacterIds_.Add(p1.CharacterIds_);
		}
		if (p1.Gold != 0)
		{
			Gold = p1.Gold;
		}
		if (p1.Crystal != 0)
		{
			Crystal = p1.Crystal;
		}
		if (p1.StartWorld != 0)
		{
			StartWorld = p1.StartWorld;
		}
		if (p1.StartWayPointEventId != 0)
		{
			StartWayPointEventId = p1.StartWayPointEventId;
		}
		if (p1.StartXiJianWayPointEventId != 0)
		{
			StartXiJianWayPointEventId = p1.StartXiJianWayPointEventId;
		}
		if (Items_ == CommonFields.DefaultItemInfos)
		{
			Items_ = CommonFields.TempItemInfos;
			Items_.Add(p1.Items_);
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
			Items_.Add(p1.Items_);
		}
		if (p1.ArenaTicket != 0)
		{
			ArenaTicket = p1.ArenaTicket;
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
			case 26u:
				if (CharacterIds_ == CommonFields.DefaultInts)
				{
					CharacterIds_ = CommonFields.TempInts;
					CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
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
					CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
				}
				break;
			case 32u:
				Gold = p1.ReadInt32();
				break;
			case 40u:
				Crystal = p1.ReadInt32();
				break;
			case 48u:
				StartWorld = p1.ReadInt32();
				break;
			case 56u:
				StartWayPointEventId = p1.ReadInt32();
				break;
			case 64u:
				StartXiJianWayPointEventId = p1.ReadInt32();
				break;
			case 74u:
				if (Items_ == CommonFields.DefaultItemInfos)
				{
					Items_ = CommonFields.TempItemInfos;
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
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
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
				}
				break;
			case 80u:
				ArenaTicket = p1.ReadInt32();
				break;
			}
		}
	}
}
