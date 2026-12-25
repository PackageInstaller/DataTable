using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordMajorBattleFieldExtraInfo : IMessage<ProBattleRecordMajorBattleFieldExtraInfo>, IMessage, IEquatable<ProBattleRecordMajorBattleFieldExtraInfo>, IDeepCloneable<ProBattleRecordMajorBattleFieldExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordMajorBattleFieldExtraInfo> _parser = new MessageParser<ProBattleRecordMajorBattleFieldExtraInfo>(() => new ProBattleRecordMajorBattleFieldExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int InitialSupplyFieldNumber = 2;

	private int InitialSupply_;

	public const int DeputyCountFieldNumber = 3;

	private int DeputyCount_;

	public const int DefendNpcInfosFieldNumber = 4;

	private static readonly FieldCodec<ProBattleNpcInitInfo> _repeated_DefendNpcInfos_codec = FieldCodec.ForMessage(34u, ProBattleNpcInitInfo.Parser);

	private readonly RepeatedField<ProBattleNpcInitInfo> DefendNpcInfos_ = new RepeatedField<ProBattleNpcInitInfo>();

	public const int BattleTurnSupplyCostDeltaFieldNumber = 5;

	private int BattleTurnSupplyCostDelta_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordMajorBattleFieldExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(390);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitialSupply
	{
		get
		{
			return InitialSupply_;
		}
		set
		{
			InitialSupply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeputyCount
	{
		get
		{
			return DeputyCount_;
		}
		set
		{
			DeputyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleNpcInitInfo> DefendNpcInfos => DefendNpcInfos_;

	[DebuggerNonUserCode]
	public int BattleTurnSupplyCostDelta
	{
		get
		{
			return BattleTurnSupplyCostDelta_;
		}
		set
		{
			BattleTurnSupplyCostDelta_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecordMajorBattleFieldExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordMajorBattleFieldExtraInfo(ProBattleRecordMajorBattleFieldExtraInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		InitialSupply_ = p1.InitialSupply_;
		DeputyCount_ = p1.DeputyCount_;
		DefendNpcInfos_ = p1.DefendNpcInfos_.Clone();
		BattleTurnSupplyCostDelta_ = p1.BattleTurnSupplyCostDelta_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordMajorBattleFieldExtraInfo Clone()
	{
		return new ProBattleRecordMajorBattleFieldExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleRecordMajorBattleFieldExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordMajorBattleFieldExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (InitialSupply != p1.InitialSupply)
		{
			return false;
		}
		if (DeputyCount != p1.DeputyCount)
		{
			return false;
		}
		if (!DefendNpcInfos_.Equals(p1.DefendNpcInfos_))
		{
			return false;
		}
		if (BattleTurnSupplyCostDelta != p1.BattleTurnSupplyCostDelta)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (InitialSupply != 0)
		{
			num ^= InitialSupply.GetHashCode();
		}
		if (DeputyCount != 0)
		{
			num ^= DeputyCount.GetHashCode();
		}
		num ^= DefendNpcInfos_.GetHashCode();
		if (BattleTurnSupplyCostDelta != 0)
		{
			num ^= BattleTurnSupplyCostDelta.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (InitialSupply != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(InitialSupply);
		}
		if (DeputyCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DeputyCount);
		}
		DefendNpcInfos_.WriteTo(p1, _repeated_DefendNpcInfos_codec);
		if (BattleTurnSupplyCostDelta != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleTurnSupplyCostDelta);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (InitialSupply != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitialSupply);
		}
		if (DeputyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeputyCount);
		}
		num += DefendNpcInfos_.CalculateSize(_repeated_DefendNpcInfos_codec);
		if (BattleTurnSupplyCostDelta != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTurnSupplyCostDelta);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordMajorBattleFieldExtraInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.InitialSupply != 0)
			{
				InitialSupply = p1.InitialSupply;
			}
			if (p1.DeputyCount != 0)
			{
				DeputyCount = p1.DeputyCount;
			}
			DefendNpcInfos_.Add(p1.DefendNpcInfos_);
			if (p1.BattleTurnSupplyCostDelta != 0)
			{
				BattleTurnSupplyCostDelta = p1.BattleTurnSupplyCostDelta;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				InitialSupply = p1.ReadInt32();
				break;
			case 24u:
				DeputyCount = p1.ReadInt32();
				break;
			case 34u:
				DefendNpcInfos_.AddEntriesFrom(p1, _repeated_DefendNpcInfos_codec);
				break;
			case 40u:
				BattleTurnSupplyCostDelta = p1.ReadInt32();
				break;
			}
		}
	}
}
