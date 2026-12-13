using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoSoulSlotLevelUpAck : IMessage<FaBaoSoulSlotLevelUpAck>, IMessage, IEquatable<FaBaoSoulSlotLevelUpAck>, IDeepCloneable<FaBaoSoulSlotLevelUpAck>
{
	private static readonly MessageParser<FaBaoSoulSlotLevelUpAck> _parser = new MessageParser<FaBaoSoulSlotLevelUpAck>(() => new FaBaoSoulSlotLevelUpAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FaBaoIdFieldNumber = 2;

	private int FaBaoId_;

	public const int SlotIdFieldNumber = 3;

	private int SlotId_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoSoulSlotLevelUpAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(13);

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
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FaBaoSoulSlotLevelUpAck()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoSoulSlotLevelUpAck(FaBaoSoulSlotLevelUpAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FaBaoId_ = _1.FaBaoId_;
		SlotId_ = _1.SlotId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoSoulSlotLevelUpAck Clone()
	{
		return new FaBaoSoulSlotLevelUpAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FaBaoSoulSlotLevelUpAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoSoulSlotLevelUpAck _1)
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
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		if (SlotId != _1.SlotId)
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
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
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
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FaBaoId);
		}
		if (SlotId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotId);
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
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoSoulSlotLevelUpAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FaBaoId != 0)
			{
				FaBaoId = _1.FaBaoId;
			}
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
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
				FaBaoId = _1.ReadInt32();
				break;
			case 24u:
				SlotId = _1.ReadInt32();
				break;
			}
		}
	}
}
