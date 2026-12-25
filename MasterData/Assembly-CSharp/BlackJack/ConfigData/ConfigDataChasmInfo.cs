using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataChasmInfo : IMessage<ConfigDataChasmInfo>, IMessage, IEquatable<ConfigDataChasmInfo>, IDeepCloneable<ConfigDataChasmInfo>
{
	private static readonly MessageParser<ConfigDataChasmInfo> _parser = new MessageParser<ConfigDataChasmInfo>(() => new ConfigDataChasmInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaxPointFieldNumber = 3;

	private int MaxPoint_;

	public const int PlayerMaxPointFieldNumber = 4;

	private int PlayerMaxPoint_;

	public const int ItemIdFieldNumber = 5;

	private int ItemId_;

	public const int ExchangePointFieldNumber = 6;

	private int ExchangePoint_;

	public const int DropFieldNumber = 7;

	private int Drop_;

	public const int ProgressInfoFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ProgressInfo_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> ProgressInfo_ = CommonFields.DefaultInts;

	public const int ShowDoublePointFieldNumber = 9;

	private int ShowDoublePoint_;

	public const int NodesFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_Nodes_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> Nodes_ = CommonFields.DefaultInts;

	public const int SubmitItemMaxFieldNumber = 11;

	private int SubmitItemMax_;

	public const int OldRegionBroadcastMinFieldNumber = 12;

	private int OldRegionBroadcastMin_;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 14;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataChasmInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataChasmInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MaxPoint
	{
		get
		{
			return MaxPoint_;
		}
		set
		{
			MaxPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerMaxPoint
	{
		get
		{
			return PlayerMaxPoint_;
		}
		set
		{
			PlayerMaxPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExchangePoint
	{
		get
		{
			return ExchangePoint_;
		}
		set
		{
			ExchangePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Drop
	{
		get
		{
			return Drop_;
		}
		set
		{
			Drop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ProgressInfo => ProgressInfo_;

	[DebuggerNonUserCode]
	public int ShowDoublePoint
	{
		get
		{
			return ShowDoublePoint_;
		}
		set
		{
			ShowDoublePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Nodes => Nodes_;

	[DebuggerNonUserCode]
	public int SubmitItemMax
	{
		get
		{
			return SubmitItemMax_;
		}
		set
		{
			SubmitItemMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OldRegionBroadcastMin
	{
		get
		{
			return OldRegionBroadcastMin_;
		}
		set
		{
			OldRegionBroadcastMin_ = value;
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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataChasmInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmInfo(ConfigDataChasmInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MaxPoint_ = p1.MaxPoint_;
		PlayerMaxPoint_ = p1.PlayerMaxPoint_;
		ItemId_ = p1.ItemId_;
		ExchangePoint_ = p1.ExchangePoint_;
		Drop_ = p1.Drop_;
		ProgressInfo_ = p1.ProgressInfo_.Clone();
		ShowDoublePoint_ = p1.ShowDoublePoint_;
		Nodes_ = p1.Nodes_.Clone();
		SubmitItemMax_ = p1.SubmitItemMax_;
		OldRegionBroadcastMin_ = p1.OldRegionBroadcastMin_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmInfo Clone()
	{
		return new ConfigDataChasmInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataChasmInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataChasmInfo p1)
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
		if (MaxPoint != p1.MaxPoint)
		{
			return false;
		}
		if (PlayerMaxPoint != p1.PlayerMaxPoint)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (ExchangePoint != p1.ExchangePoint)
		{
			return false;
		}
		if (Drop != p1.Drop)
		{
			return false;
		}
		if (!ProgressInfo_.Equals(p1.ProgressInfo_))
		{
			return false;
		}
		if (ShowDoublePoint != p1.ShowDoublePoint)
		{
			return false;
		}
		if (!Nodes_.Equals(p1.Nodes_))
		{
			return false;
		}
		if (SubmitItemMax != p1.SubmitItemMax)
		{
			return false;
		}
		if (OldRegionBroadcastMin != p1.OldRegionBroadcastMin)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (MaxPoint != 0)
		{
			num ^= MaxPoint.GetHashCode();
		}
		if (PlayerMaxPoint != 0)
		{
			num ^= PlayerMaxPoint.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ExchangePoint != 0)
		{
			num ^= ExchangePoint.GetHashCode();
		}
		if (Drop != 0)
		{
			num ^= Drop.GetHashCode();
		}
		num ^= ProgressInfo_.GetHashCode();
		if (ShowDoublePoint != 0)
		{
			num ^= ShowDoublePoint.GetHashCode();
		}
		num ^= Nodes_.GetHashCode();
		if (SubmitItemMax != 0)
		{
			num ^= SubmitItemMax.GetHashCode();
		}
		if (OldRegionBroadcastMin != 0)
		{
			num ^= OldRegionBroadcastMin.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MaxPoint != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MaxPoint);
		}
		if (PlayerMaxPoint != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PlayerMaxPoint);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ItemId);
		}
		if (ExchangePoint != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ExchangePoint);
		}
		if (Drop != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Drop);
		}
		ProgressInfo_.WriteTo(p1, _repeated_ProgressInfo_codec);
		if (ShowDoublePoint != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ShowDoublePoint);
		}
		Nodes_.WriteTo(p1, _repeated_Nodes_codec);
		if (SubmitItemMax != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SubmitItemMax);
		}
		if (OldRegionBroadcastMin != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(OldRegionBroadcastMin);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(DescStrKey);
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
		if (MaxPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxPoint);
		}
		if (PlayerMaxPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerMaxPoint);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ExchangePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExchangePoint);
		}
		if (Drop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Drop);
		}
		num += ProgressInfo_.CalculateSize(_repeated_ProgressInfo_codec);
		if (ShowDoublePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowDoublePoint);
		}
		num += Nodes_.CalculateSize(_repeated_Nodes_codec);
		if (SubmitItemMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubmitItemMax);
		}
		if (OldRegionBroadcastMin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldRegionBroadcastMin);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataChasmInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MaxPoint != 0)
		{
			MaxPoint = p1.MaxPoint;
		}
		if (p1.PlayerMaxPoint != 0)
		{
			PlayerMaxPoint = p1.PlayerMaxPoint;
		}
		if (p1.ItemId != 0)
		{
			ItemId = p1.ItemId;
		}
		if (p1.ExchangePoint != 0)
		{
			ExchangePoint = p1.ExchangePoint;
		}
		if (p1.Drop != 0)
		{
			Drop = p1.Drop;
		}
		if (ProgressInfo_ == CommonFields.DefaultInts)
		{
			ProgressInfo_ = CommonFields.TempInts;
			ProgressInfo_.Add(p1.ProgressInfo_);
			if (ProgressInfo_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ProgressInfo_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ProgressInfo_.Add(p1.ProgressInfo_);
		}
		if (p1.ShowDoublePoint != 0)
		{
			ShowDoublePoint = p1.ShowDoublePoint;
		}
		if (Nodes_ == CommonFields.DefaultInts)
		{
			Nodes_ = CommonFields.TempInts;
			Nodes_.Add(p1.Nodes_);
			if (Nodes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Nodes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Nodes_.Add(p1.Nodes_);
		}
		if (p1.SubmitItemMax != 0)
		{
			SubmitItemMax = p1.SubmitItemMax;
		}
		if (p1.OldRegionBroadcastMin != 0)
		{
			OldRegionBroadcastMin = p1.OldRegionBroadcastMin;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				MaxPoint = p1.ReadInt32();
				break;
			case 32u:
				PlayerMaxPoint = p1.ReadInt32();
				break;
			case 40u:
				ItemId = p1.ReadInt32();
				break;
			case 48u:
				ExchangePoint = p1.ReadInt32();
				break;
			case 56u:
				Drop = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (ProgressInfo_ == CommonFields.DefaultInts)
				{
					ProgressInfo_ = CommonFields.TempInts;
					ProgressInfo_.AddEntriesFrom(p1, _repeated_ProgressInfo_codec);
					if (ProgressInfo_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ProgressInfo_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ProgressInfo_.AddEntriesFrom(p1, _repeated_ProgressInfo_codec);
				}
				break;
			case 72u:
				ShowDoublePoint = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (Nodes_ == CommonFields.DefaultInts)
				{
					Nodes_ = CommonFields.TempInts;
					Nodes_.AddEntriesFrom(p1, _repeated_Nodes_codec);
					if (Nodes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Nodes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Nodes_.AddEntriesFrom(p1, _repeated_Nodes_codec);
				}
				break;
			case 88u:
				SubmitItemMax = p1.ReadInt32();
				break;
			case 96u:
				OldRegionBroadcastMin = p1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
