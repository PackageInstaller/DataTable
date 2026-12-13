using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DelegateMissionBuyDecreaseTimeAck : IMessage<DelegateMissionBuyDecreaseTimeAck>, IMessage, IEquatable<DelegateMissionBuyDecreaseTimeAck>, IDeepCloneable<DelegateMissionBuyDecreaseTimeAck>
{
	private static readonly MessageParser<DelegateMissionBuyDecreaseTimeAck> _parser = new MessageParser<DelegateMissionBuyDecreaseTimeAck>(() => new DelegateMissionBuyDecreaseTimeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DelegateMissionIdFieldNumber = 2;

	private int DelegateMissionId_;

	[DebuggerNonUserCode]
	public static MessageParser<DelegateMissionBuyDecreaseTimeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(13);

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
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DelegateMissionBuyDecreaseTimeAck()
	{
	}

	[DebuggerNonUserCode]
	public DelegateMissionBuyDecreaseTimeAck(DelegateMissionBuyDecreaseTimeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		DelegateMissionId_ = _1.DelegateMissionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DelegateMissionBuyDecreaseTimeAck Clone()
	{
		return new DelegateMissionBuyDecreaseTimeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DelegateMissionBuyDecreaseTimeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DelegateMissionBuyDecreaseTimeAck _1)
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
		if (DelegateMissionId != _1.DelegateMissionId)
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
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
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
		if (DelegateMissionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DelegateMissionId);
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
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DelegateMissionBuyDecreaseTimeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.DelegateMissionId != 0)
			{
				DelegateMissionId = _1.DelegateMissionId;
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
				DelegateMissionId = _1.ReadInt32();
				break;
			}
		}
	}
}
