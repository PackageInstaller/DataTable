using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationSPCharEquipTreasureAck : IMessage<GDTribulationSPCharEquipTreasureAck>, IMessage, IEquatable<GDTribulationSPCharEquipTreasureAck>, IDeepCloneable<GDTribulationSPCharEquipTreasureAck>
{
	private static readonly MessageParser<GDTribulationSPCharEquipTreasureAck> _parser = new MessageParser<GDTribulationSPCharEquipTreasureAck>(() => new GDTribulationSPCharEquipTreasureAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SPCharIdFieldNumber = 3;

	private int SPCharId_;

	public const int TreasureIdFieldNumber = 4;

	private int TreasureId_;

	public const int EquipFieldNumber = 5;

	private bool Equip_;

	public const int EffectedBossLevelIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_EffectedBossLevelIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> EffectedBossLevelIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationSPCharEquipTreasureAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public int SPCharId
	{
		get
		{
			return SPCharId_;
		}
		set
		{
			SPCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TreasureId
	{
		get
		{
			return TreasureId_;
		}
		set
		{
			TreasureId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Equip
	{
		get
		{
			return Equip_;
		}
		set
		{
			Equip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectedBossLevelIds => EffectedBossLevelIds_;

	[DebuggerNonUserCode]
	public GDTribulationSPCharEquipTreasureAck()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharEquipTreasureAck(GDTribulationSPCharEquipTreasureAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		SPCharId_ = p1.SPCharId_;
		TreasureId_ = p1.TreasureId_;
		Equip_ = p1.Equip_;
		EffectedBossLevelIds_ = p1.EffectedBossLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharEquipTreasureAck Clone()
	{
		return new GDTribulationSPCharEquipTreasureAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationSPCharEquipTreasureAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationSPCharEquipTreasureAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (SPCharId != p1.SPCharId)
		{
			return false;
		}
		if (TreasureId != p1.TreasureId)
		{
			return false;
		}
		if (Equip != p1.Equip)
		{
			return false;
		}
		if (!EffectedBossLevelIds_.Equals(p1.EffectedBossLevelIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (SPCharId != 0)
		{
			num ^= SPCharId.GetHashCode();
		}
		if (TreasureId != 0)
		{
			num ^= TreasureId.GetHashCode();
		}
		if (Equip)
		{
			num ^= Equip.GetHashCode();
		}
		num ^= EffectedBossLevelIds_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (SPCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SPCharId);
		}
		if (TreasureId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TreasureId);
		}
		if (Equip)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(Equip);
		}
		EffectedBossLevelIds_.WriteTo(p1, _repeated_EffectedBossLevelIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (SPCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SPCharId);
		}
		if (TreasureId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureId);
		}
		if (Equip)
		{
			num += 2;
		}
		num += EffectedBossLevelIds_.CalculateSize(_repeated_EffectedBossLevelIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationSPCharEquipTreasureAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.SPCharId != 0)
			{
				SPCharId = p1.SPCharId;
			}
			if (p1.TreasureId != 0)
			{
				TreasureId = p1.TreasureId;
			}
			if (p1.Equip)
			{
				Equip = p1.Equip;
			}
			EffectedBossLevelIds_.Add(p1.EffectedBossLevelIds_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				SPCharId = p1.ReadInt32();
				break;
			case 32u:
				TreasureId = p1.ReadInt32();
				break;
			case 40u:
				Equip = p1.ReadBool();
				break;
			case 48u:
			case 50u:
				EffectedBossLevelIds_.AddEntriesFrom(p1, _repeated_EffectedBossLevelIds_codec);
				break;
			}
		}
	}
}
