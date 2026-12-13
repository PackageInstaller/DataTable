using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenSelectCardPoolInfo : IMessage<ConfigDataSouShenSelectCardPoolInfo>, IMessage, IEquatable<ConfigDataSouShenSelectCardPoolInfo>, IDeepCloneable<ConfigDataSouShenSelectCardPoolInfo>
{
	public static List<ConfigDataSouShenSelectCardPoolInfo> s_normalCardPools = new List<ConfigDataSouShenSelectCardPoolInfo>();

	private static readonly MessageParser<ConfigDataSouShenSelectCardPoolInfo> _parser = new MessageParser<ConfigDataSouShenSelectCardPoolInfo>(() => new ConfigDataSouShenSelectCardPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PoolTypeFieldNumber = 3;

	private SouShenSelectCardPoolType PoolType_;

	public const int MinimumGuaranteeFieldNumber = 4;

	private int MinimumGuarantee_;

	public const int TicketFieldNumber = 5;

	private int Ticket_;

	public const int TicketNumFieldNumber = 6;

	private int TicketNum_;

	public const int GroupsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Groups_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> Groups_ = CommonFields.DefaultInts;

	public const int SortIdFieldNumber = 8;

	private int SortId_;

	public const int CardPoolDescFieldNumber = 9;

	private int CardPoolDesc_;

	public const int CardPoolIconFieldNumber = 10;

	private string CardPoolIcon_ = "";

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public ConfigDataSouShenSelectCardPoolGroupInfo RareGroupInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenSelectCardPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenSelectCardPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenSelectCardPoolType PoolType
	{
		get
		{
			return PoolType_;
		}
		set
		{
			PoolType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinimumGuarantee
	{
		get
		{
			return MinimumGuarantee_;
		}
		set
		{
			MinimumGuarantee_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Ticket
	{
		get
		{
			return Ticket_;
		}
		set
		{
			Ticket_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TicketNum
	{
		get
		{
			return TicketNum_;
		}
		set
		{
			TicketNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Groups => Groups_;

	[DebuggerNonUserCode]
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardPoolDesc
	{
		get
		{
			return CardPoolDesc_;
		}
		set
		{
			CardPoolDesc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CardPoolIcon
	{
		get
		{
			return CardPoolIcon_;
		}
		set
		{
			CardPoolIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public static void ClearConfigDataCacheForGM()
	{
		s_normalCardPools.Clear();
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolInfo(ConfigDataSouShenSelectCardPoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PoolType_ = _1.PoolType_;
		MinimumGuarantee_ = _1.MinimumGuarantee_;
		Ticket_ = _1.Ticket_;
		TicketNum_ = _1.TicketNum_;
		Groups_ = _1.Groups_.Clone();
		SortId_ = _1.SortId_;
		CardPoolDesc_ = _1.CardPoolDesc_;
		CardPoolIcon_ = _1.CardPoolIcon_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolInfo Clone()
	{
		return new ConfigDataSouShenSelectCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenSelectCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenSelectCardPoolInfo _1)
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
		if (PoolType != _1.PoolType)
		{
			return false;
		}
		if (MinimumGuarantee != _1.MinimumGuarantee)
		{
			return false;
		}
		if (Ticket != _1.Ticket)
		{
			return false;
		}
		if (TicketNum != _1.TicketNum)
		{
			return false;
		}
		if (!Groups_.Equals(_1.Groups_))
		{
			return false;
		}
		if (SortId != _1.SortId)
		{
			return false;
		}
		if (CardPoolDesc != _1.CardPoolDesc)
		{
			return false;
		}
		if (CardPoolIcon != _1.CardPoolIcon)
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
		if (PoolType != SouShenSelectCardPoolType.SouShenSelectCardPoolType_Unknow)
		{
			num ^= PoolType.GetHashCode();
		}
		if (MinimumGuarantee != 0)
		{
			num ^= MinimumGuarantee.GetHashCode();
		}
		if (Ticket != 0)
		{
			num ^= Ticket.GetHashCode();
		}
		if (TicketNum != 0)
		{
			num ^= TicketNum.GetHashCode();
		}
		num ^= Groups_.GetHashCode();
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (CardPoolDesc != 0)
		{
			num ^= CardPoolDesc.GetHashCode();
		}
		if (CardPoolIcon.Length != 0)
		{
			num ^= CardPoolIcon.GetHashCode();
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
		if (PoolType != SouShenSelectCardPoolType.SouShenSelectCardPoolType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)PoolType);
		}
		if (MinimumGuarantee != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MinimumGuarantee);
		}
		if (Ticket != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Ticket);
		}
		if (TicketNum != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TicketNum);
		}
		Groups_.WriteTo(_1, _repeated_Groups_codec);
		if (SortId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SortId);
		}
		if (CardPoolDesc != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CardPoolDesc);
		}
		if (CardPoolIcon.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(CardPoolIcon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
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
		if (PoolType != SouShenSelectCardPoolType.SouShenSelectCardPoolType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PoolType);
		}
		if (MinimumGuarantee != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinimumGuarantee);
		}
		if (Ticket != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ticket);
		}
		if (TicketNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TicketNum);
		}
		num += Groups_.CalculateSize(_repeated_Groups_codec);
		if (SortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (CardPoolDesc != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolDesc);
		}
		if (CardPoolIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CardPoolIcon);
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
	public void MergeFrom(ConfigDataSouShenSelectCardPoolInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PoolType != SouShenSelectCardPoolType.SouShenSelectCardPoolType_Unknow)
		{
			PoolType = _1.PoolType;
		}
		if (_1.MinimumGuarantee != 0)
		{
			MinimumGuarantee = _1.MinimumGuarantee;
		}
		if (_1.Ticket != 0)
		{
			Ticket = _1.Ticket;
		}
		if (_1.TicketNum != 0)
		{
			TicketNum = _1.TicketNum;
		}
		if (Groups_ == CommonFields.DefaultInts)
		{
			Groups_ = CommonFields.TempInts;
			Groups_.Add(_1.Groups_);
			if (Groups_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Groups_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Groups_.Add(_1.Groups_);
		}
		if (_1.SortId != 0)
		{
			SortId = _1.SortId;
		}
		if (_1.CardPoolDesc != 0)
		{
			CardPoolDesc = _1.CardPoolDesc;
		}
		if (_1.CardPoolIcon.Length != 0)
		{
			CardPoolIcon = _1.CardPoolIcon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				PoolType_ = (SouShenSelectCardPoolType)_1.ReadEnum();
				break;
			case 32u:
				MinimumGuarantee = _1.ReadInt32();
				break;
			case 40u:
				Ticket = _1.ReadInt32();
				break;
			case 48u:
				TicketNum = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (Groups_ == CommonFields.DefaultInts)
				{
					Groups_ = CommonFields.TempInts;
					Groups_.AddEntriesFrom(_1, _repeated_Groups_codec);
					if (Groups_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Groups_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Groups_.AddEntriesFrom(_1, _repeated_Groups_codec);
				}
				break;
			case 64u:
				SortId = _1.ReadInt32();
				break;
			case 72u:
				CardPoolDesc = _1.ReadInt32();
				break;
			case 82u:
				CardPoolIcon = string.Intern(_1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
