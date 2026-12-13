using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationSPCharEquipTreasureReq : IMessage<GDTribulationSPCharEquipTreasureReq>, IMessage, IEquatable<GDTribulationSPCharEquipTreasureReq>, IDeepCloneable<GDTribulationSPCharEquipTreasureReq>
{
	private static readonly MessageParser<GDTribulationSPCharEquipTreasureReq> _parser = new MessageParser<GDTribulationSPCharEquipTreasureReq>(() => new GDTribulationSPCharEquipTreasureReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SPCharIdFieldNumber = 3;

	private int SPCharId_;

	public const int TreasureIdFieldNumber = 4;

	private int TreasureId_;

	public const int EquipFieldNumber = 5;

	private bool Equip_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationSPCharEquipTreasureReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(27);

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
	public GDTribulationSPCharEquipTreasureReq()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharEquipTreasureReq(GDTribulationSPCharEquipTreasureReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		SPCharId_ = _1.SPCharId_;
		TreasureId_ = _1.TreasureId_;
		Equip_ = _1.Equip_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharEquipTreasureReq Clone()
	{
		return new GDTribulationSPCharEquipTreasureReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTribulationSPCharEquipTreasureReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationSPCharEquipTreasureReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationSPCharEquipTreasureReq _1)
	{
		if (_1 != null)
		{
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
			}
		}
	}
}
