using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPinballSlotMachineInfo : IMessage<ConfigDataPinballSlotMachineInfo>, IMessage, IEquatable<ConfigDataPinballSlotMachineInfo>, IDeepCloneable<ConfigDataPinballSlotMachineInfo>
{
	private static readonly MessageParser<ConfigDataPinballSlotMachineInfo> _parser = new MessageParser<ConfigDataPinballSlotMachineInfo>(() => new ConfigDataPinballSlotMachineInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PrizePoolGroupIdFieldNumber = 3;

	private int PrizePoolGroupId_;

	public const int StartPrizePoolIdFieldNumber = 4;

	private int StartPrizePoolId_;

	public const int MaterialsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_Materials_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Materials_ = CommonFields.DefaultItemInfos;

	public const int SignalRaffleMaxCoutFieldNumber = 6;

	private int SignalRaffleMaxCout_;

	public const int RecycleMaterialsFieldNumber = 7;

	private static readonly FieldCodec<RecycleInfo> _repeated_RecycleMaterials_codec = FieldCodec.ForMessage(58u, RecycleInfo.Parser);

	private RepeatedField<RecycleInfo> RecycleMaterials_ = CommonFields.DefaultRecycleInfos;

	public const int IsContainUnlimitPoolFieldNumber = 8;

	private bool IsContainUnlimitPool_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPinballSlotMachineInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPinballSlotMachineInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PrizePoolGroupId
	{
		get
		{
			return PrizePoolGroupId_;
		}
		set
		{
			PrizePoolGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartPrizePoolId
	{
		get
		{
			return StartPrizePoolId_;
		}
		set
		{
			StartPrizePoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Materials => Materials_;

	[DebuggerNonUserCode]
	public int SignalRaffleMaxCout
	{
		get
		{
			return SignalRaffleMaxCout_;
		}
		set
		{
			SignalRaffleMaxCout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RecycleInfo> RecycleMaterials => RecycleMaterials_;

	[DebuggerNonUserCode]
	public bool IsContainUnlimitPool
	{
		get
		{
			return IsContainUnlimitPool_;
		}
		set
		{
			IsContainUnlimitPool_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPinballSlotMachineInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPinballSlotMachineInfo(ConfigDataPinballSlotMachineInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PrizePoolGroupId_ = p1.PrizePoolGroupId_;
		StartPrizePoolId_ = p1.StartPrizePoolId_;
		Materials_ = p1.Materials_.Clone();
		SignalRaffleMaxCout_ = p1.SignalRaffleMaxCout_;
		RecycleMaterials_ = p1.RecycleMaterials_.Clone();
		IsContainUnlimitPool_ = p1.IsContainUnlimitPool_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPinballSlotMachineInfo Clone()
	{
		return new ConfigDataPinballSlotMachineInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPinballSlotMachineInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPinballSlotMachineInfo p1)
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
		if (PrizePoolGroupId != p1.PrizePoolGroupId)
		{
			return false;
		}
		if (StartPrizePoolId != p1.StartPrizePoolId)
		{
			return false;
		}
		if (!Materials_.Equals(p1.Materials_))
		{
			return false;
		}
		if (SignalRaffleMaxCout != p1.SignalRaffleMaxCout)
		{
			return false;
		}
		if (!RecycleMaterials_.Equals(p1.RecycleMaterials_))
		{
			return false;
		}
		if (IsContainUnlimitPool != p1.IsContainUnlimitPool)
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
		if (PrizePoolGroupId != 0)
		{
			num ^= PrizePoolGroupId.GetHashCode();
		}
		if (StartPrizePoolId != 0)
		{
			num ^= StartPrizePoolId.GetHashCode();
		}
		num ^= Materials_.GetHashCode();
		if (SignalRaffleMaxCout != 0)
		{
			num ^= SignalRaffleMaxCout.GetHashCode();
		}
		num ^= RecycleMaterials_.GetHashCode();
		if (IsContainUnlimitPool)
		{
			num ^= IsContainUnlimitPool.GetHashCode();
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
		if (PrizePoolGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PrizePoolGroupId);
		}
		if (StartPrizePoolId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StartPrizePoolId);
		}
		Materials_.WriteTo(p1, _repeated_Materials_codec);
		if (SignalRaffleMaxCout != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SignalRaffleMaxCout);
		}
		RecycleMaterials_.WriteTo(p1, _repeated_RecycleMaterials_codec);
		if (IsContainUnlimitPool)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsContainUnlimitPool);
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
		if (PrizePoolGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrizePoolGroupId);
		}
		if (StartPrizePoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartPrizePoolId);
		}
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		if (SignalRaffleMaxCout != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignalRaffleMaxCout);
		}
		num += RecycleMaterials_.CalculateSize(_repeated_RecycleMaterials_codec);
		if (IsContainUnlimitPool)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPinballSlotMachineInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PrizePoolGroupId != 0)
		{
			PrizePoolGroupId = p1.PrizePoolGroupId;
		}
		if (p1.StartPrizePoolId != 0)
		{
			StartPrizePoolId = p1.StartPrizePoolId;
		}
		if (Materials_ == CommonFields.DefaultItemInfos)
		{
			Materials_ = CommonFields.TempItemInfos;
			Materials_.Add(p1.Materials_);
			if (Materials_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Materials_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Materials_.Add(p1.Materials_);
		}
		if (p1.SignalRaffleMaxCout != 0)
		{
			SignalRaffleMaxCout = p1.SignalRaffleMaxCout;
		}
		if (RecycleMaterials_ == CommonFields.DefaultRecycleInfos)
		{
			RecycleMaterials_ = CommonFields.TempRecycleInfos;
			RecycleMaterials_.Add(p1.RecycleMaterials_);
			if (RecycleMaterials_.Count != 0)
			{
				CommonFields.TempRecycleInfos = new RepeatedField<RecycleInfo>();
			}
			else
			{
				RecycleMaterials_ = CommonFields.DefaultRecycleInfos;
			}
		}
		else
		{
			RecycleMaterials_.Add(p1.RecycleMaterials_);
		}
		if (p1.IsContainUnlimitPool)
		{
			IsContainUnlimitPool = p1.IsContainUnlimitPool;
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
				PrizePoolGroupId = p1.ReadInt32();
				break;
			case 32u:
				StartPrizePoolId = p1.ReadInt32();
				break;
			case 42u:
				if (Materials_ == CommonFields.DefaultItemInfos)
				{
					Materials_ = CommonFields.TempItemInfos;
					Materials_.AddEntriesFrom(p1, _repeated_Materials_codec);
					if (Materials_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Materials_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Materials_.AddEntriesFrom(p1, _repeated_Materials_codec);
				}
				break;
			case 48u:
				SignalRaffleMaxCout = p1.ReadInt32();
				break;
			case 58u:
				if (RecycleMaterials_ == CommonFields.DefaultRecycleInfos)
				{
					RecycleMaterials_ = CommonFields.TempRecycleInfos;
					RecycleMaterials_.AddEntriesFrom(p1, _repeated_RecycleMaterials_codec);
					if (RecycleMaterials_.Count != 0)
					{
						CommonFields.TempRecycleInfos = new RepeatedField<RecycleInfo>();
					}
					else
					{
						RecycleMaterials_ = CommonFields.DefaultRecycleInfos;
					}
				}
				else
				{
					RecycleMaterials_.AddEntriesFrom(p1, _repeated_RecycleMaterials_codec);
				}
				break;
			case 64u:
				IsContainUnlimitPool = p1.ReadBool();
				break;
			}
		}
	}
}
