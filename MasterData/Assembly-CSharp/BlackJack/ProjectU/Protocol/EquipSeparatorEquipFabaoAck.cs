using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorEquipFabaoAck : IMessage<EquipSeparatorEquipFabaoAck>, IMessage, IEquatable<EquipSeparatorEquipFabaoAck>, IDeepCloneable<EquipSeparatorEquipFabaoAck>
{
	private static readonly MessageParser<EquipSeparatorEquipFabaoAck> _parser = new MessageParser<EquipSeparatorEquipFabaoAck>(() => new EquipSeparatorEquipFabaoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ESTypeFieldNumber = 2;

	private int ESType_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int FabaoIdFieldNumber = 4;

	private int FabaoId_;

	public const int EnhanceSlotFieldNumber = 5;

	private int EnhanceSlot_;

	public const int EquipFieldNumber = 6;

	private bool Equip_;

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorEquipFabaoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(12);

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
	public int ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FabaoId
	{
		get
		{
			return FabaoId_;
		}
		set
		{
			FabaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnhanceSlot
	{
		get
		{
			return EnhanceSlot_;
		}
		set
		{
			EnhanceSlot_ = value;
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
	public EquipSeparatorEquipFabaoAck()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipFabaoAck(EquipSeparatorEquipFabaoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ESType_ = _1.ESType_;
		CharId_ = _1.CharId_;
		FabaoId_ = _1.FabaoId_;
		EnhanceSlot_ = _1.EnhanceSlot_;
		Equip_ = _1.Equip_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorEquipFabaoAck Clone()
	{
		return new EquipSeparatorEquipFabaoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EquipSeparatorEquipFabaoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorEquipFabaoAck _1)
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
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (FabaoId != _1.FabaoId)
		{
			return false;
		}
		if (EnhanceSlot != _1.EnhanceSlot)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ESType != 0)
		{
			num ^= ESType.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (FabaoId != 0)
		{
			num ^= FabaoId.GetHashCode();
		}
		if (EnhanceSlot != 0)
		{
			num ^= EnhanceSlot.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ESType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ESType);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (FabaoId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(FabaoId);
		}
		if (EnhanceSlot != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EnhanceSlot);
		}
		if (Equip)
		{
			_1.WriteRawTag(48);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ESType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ESType);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (FabaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FabaoId);
		}
		if (EnhanceSlot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnhanceSlot);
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
	public void MergeFrom(EquipSeparatorEquipFabaoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ESType != 0)
			{
				ESType = _1.ESType;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.FabaoId != 0)
			{
				FabaoId = _1.FabaoId;
			}
			if (_1.EnhanceSlot != 0)
			{
				EnhanceSlot = _1.EnhanceSlot;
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				ESType = _1.ReadInt32();
				break;
			case 24u:
				CharId = _1.ReadInt32();
				break;
			case 32u:
				FabaoId = _1.ReadInt32();
				break;
			case 40u:
				EnhanceSlot = _1.ReadInt32();
				break;
			case 48u:
				Equip = _1.ReadBool();
				break;
			}
		}
	}
}
