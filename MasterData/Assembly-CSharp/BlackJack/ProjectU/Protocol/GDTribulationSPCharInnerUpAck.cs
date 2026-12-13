using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationSPCharInnerUpAck : IMessage<GDTribulationSPCharInnerUpAck>, IMessage, IEquatable<GDTribulationSPCharInnerUpAck>, IDeepCloneable<GDTribulationSPCharInnerUpAck>
{
	private static readonly MessageParser<GDTribulationSPCharInnerUpAck> _parser = new MessageParser<GDTribulationSPCharInnerUpAck>(() => new GDTribulationSPCharInnerUpAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SPCharIdFieldNumber = 3;

	private int SPCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationSPCharInnerUpAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(24);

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
	public GDTribulationSPCharInnerUpAck()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharInnerUpAck(GDTribulationSPCharInnerUpAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		SPCharId_ = _1.SPCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationSPCharInnerUpAck Clone()
	{
		return new GDTribulationSPCharInnerUpAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTribulationSPCharInnerUpAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationSPCharInnerUpAck _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationSPCharInnerUpAck _1)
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
			}
		}
	}
}
