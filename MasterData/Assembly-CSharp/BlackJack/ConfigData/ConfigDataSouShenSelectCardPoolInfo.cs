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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public static void ClearConfigDataCacheForGM()
	{
		s_normalCardPools.Clear();
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolInfo(ConfigDataSouShenSelectCardPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PoolType_ = p1.PoolType_;
		MinimumGuarantee_ = p1.MinimumGuarantee_;
		Ticket_ = p1.Ticket_;
		TicketNum_ = p1.TicketNum_;
		Groups_ = p1.Groups_.Clone();
		SortId_ = p1.SortId_;
		CardPoolDesc_ = p1.CardPoolDesc_;
		CardPoolIcon_ = p1.CardPoolIcon_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolInfo Clone()
	{
		return new ConfigDataSouShenSelectCardPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenSelectCardPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenSelectCardPoolInfo p1)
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
		if (PoolType != p1.PoolType)
		{
			return false;
		}
		if (MinimumGuarantee != p1.MinimumGuarantee)
		{
			return false;
		}
		if (Ticket != p1.Ticket)
		{
			return false;
		}
		if (TicketNum != p1.TicketNum)
		{
			return false;
		}
		if (!Groups_.Equals(p1.Groups_))
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (CardPoolDesc != p1.CardPoolDesc)
		{
			return false;
		}
		if (CardPoolIcon != p1.CardPoolIcon)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PoolType != SouShenSelectCardPoolType.SouShenSelectCardPoolType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)PoolType);
		}
		if (MinimumGuarantee != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MinimumGuarantee);
		}
		if (Ticket != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Ticket);
		}
		if (TicketNum != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TicketNum);
		}
		Groups_.WriteTo(p1, _repeated_Groups_codec);
		if (SortId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SortId);
		}
		if (CardPoolDesc != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CardPoolDesc);
		}
		if (CardPoolIcon.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(CardPoolIcon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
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
	public void MergeFrom(ConfigDataSouShenSelectCardPoolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PoolType != SouShenSelectCardPoolType.SouShenSelectCardPoolType_Unknow)
		{
			PoolType = p1.PoolType;
		}
		if (p1.MinimumGuarantee != 0)
		{
			MinimumGuarantee = p1.MinimumGuarantee;
		}
		if (p1.Ticket != 0)
		{
			Ticket = p1.Ticket;
		}
		if (p1.TicketNum != 0)
		{
			TicketNum = p1.TicketNum;
		}
		if (Groups_ == CommonFields.DefaultInts)
		{
			Groups_ = CommonFields.TempInts;
			Groups_.Add(p1.Groups_);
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
			Groups_.Add(p1.Groups_);
		}
		if (p1.SortId != 0)
		{
			SortId = p1.SortId;
		}
		if (p1.CardPoolDesc != 0)
		{
			CardPoolDesc = p1.CardPoolDesc;
		}
		if (p1.CardPoolIcon.Length != 0)
		{
			CardPoolIcon = p1.CardPoolIcon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				PoolType_ = (SouShenSelectCardPoolType)p1.ReadEnum();
				break;
			case 32u:
				MinimumGuarantee = p1.ReadInt32();
				break;
			case 40u:
				Ticket = p1.ReadInt32();
				break;
			case 48u:
				TicketNum = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (Groups_ == CommonFields.DefaultInts)
				{
					Groups_ = CommonFields.TempInts;
					Groups_.AddEntriesFrom(p1, _repeated_Groups_codec);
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
					Groups_.AddEntriesFrom(p1, _repeated_Groups_codec);
				}
				break;
			case 64u:
				SortId = p1.ReadInt32();
				break;
			case 72u:
				CardPoolDesc = p1.ReadInt32();
				break;
			case 82u:
				CardPoolIcon = string.Intern(p1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
