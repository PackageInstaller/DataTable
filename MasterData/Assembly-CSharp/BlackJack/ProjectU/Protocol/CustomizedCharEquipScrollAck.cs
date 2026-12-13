using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharEquipScrollAck : IMessage<CustomizedCharEquipScrollAck>, IMessage, IEquatable<CustomizedCharEquipScrollAck>, IDeepCloneable<CustomizedCharEquipScrollAck>
{
	private static readonly MessageParser<CustomizedCharEquipScrollAck> _parser = new MessageParser<CustomizedCharEquipScrollAck>(() => new CustomizedCharEquipScrollAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int ScrollInstanceIdFieldNumber = 3;

	private long ScrollInstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharEquipScrollAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(13);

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
	public long ScrollInstanceId
	{
		get
		{
			return ScrollInstanceId_;
		}
		set
		{
			ScrollInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CustomizedCharEquipScrollAck()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharEquipScrollAck(CustomizedCharEquipScrollAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharId_ = _1.CharId_;
		ScrollInstanceId_ = _1.ScrollInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharEquipScrollAck Clone()
	{
		return new CustomizedCharEquipScrollAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CustomizedCharEquipScrollAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharEquipScrollAck _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (ScrollInstanceId != _1.ScrollInstanceId)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (ScrollInstanceId != 0L)
		{
			num ^= ScrollInstanceId.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharId);
		}
		if (ScrollInstanceId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(ScrollInstanceId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (ScrollInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ScrollInstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharEquipScrollAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.ScrollInstanceId != 0L)
			{
				ScrollInstanceId = _1.ScrollInstanceId;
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
				CharId = _1.ReadInt32();
				break;
			case 24u:
				ScrollInstanceId = _1.ReadInt64();
				break;
			}
		}
	}
}
