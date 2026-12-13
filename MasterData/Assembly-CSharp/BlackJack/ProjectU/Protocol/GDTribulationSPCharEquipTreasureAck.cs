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
	public GDTribulationSPCharEquipTreasureAck(GDTribulationSPCharEquipTreasureAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		SPCharId_ = _1.SPCharId_;
		TreasureId_ = _1.TreasureId_;
		Equip_ = _1.Equip_;
		EffectedBossLevelIds_ = _1.EffectedBossLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharEquipTreasureAck Clone()
	{
		return new GDTribulationSPCharEquipTreasureAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTribulationSPCharEquipTreasureAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationSPCharEquipTreasureAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (SPCharId != _1.SPCharId)
		{
			return false;
		}
		if (TreasureId != _1.TreasureId)
		{
			return false;
		}
		if (Equip != _1.Equip)
		{
			return false;
		}
		if (!EffectedBossLevelIds_.Equals(_1.EffectedBossLevelIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (SPCharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SPCharId);
		}
		if (TreasureId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TreasureId);
		}
		if (Equip)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(Equip);
		}
		EffectedBossLevelIds_.WriteTo(_1, _repeated_EffectedBossLevelIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GDTribulationSPCharEquipTreasureAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.SPCharId != 0)
			{
				SPCharId = _1.SPCharId;
			}
			if (_1.TreasureId != 0)
			{
				TreasureId = _1.TreasureId;
			}
			if (_1.Equip)
			{
				Equip = _1.Equip;
			}
			EffectedBossLevelIds_.Add(_1.EffectedBossLevelIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				SPCharId = _1.ReadInt32();
				break;
			case 32u:
				TreasureId = _1.ReadInt32();
				break;
			case 40u:
				Equip = _1.ReadBool();
				break;
			case 48u:
			case 50u:
				EffectedBossLevelIds_.AddEntriesFrom(_1, _repeated_EffectedBossLevelIds_codec);
				break;
			}
		}
	}
}
