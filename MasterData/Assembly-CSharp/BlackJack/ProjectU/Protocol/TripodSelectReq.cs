using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TripodSelectReq : IMessage<TripodSelectReq>, IMessage, IEquatable<TripodSelectReq>, IDeepCloneable<TripodSelectReq>
{
	private static readonly MessageParser<TripodSelectReq> _parser = new MessageParser<TripodSelectReq>(() => new TripodSelectReq());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int SingleFieldNumber = 2;

	private bool Single_;

	[DebuggerNonUserCode]
	public static MessageParser<TripodSelectReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Single
	{
		get
		{
			return Single_;
		}
		set
		{
			Single_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TripodSelectReq()
	{
	}

	[DebuggerNonUserCode]
	public TripodSelectReq(TripodSelectReq _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		Single_ = _1.Single_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TripodSelectReq Clone()
	{
		return new TripodSelectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TripodSelectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TripodSelectReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (Single != _1.Single)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (Single)
		{
			num ^= Single.GetHashCode();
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
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PoolId);
		}
		if (Single)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Single);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (Single)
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
	public void MergeFrom(TripodSelectReq _1)
	{
		if (_1 != null)
		{
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.Single)
			{
				Single = _1.Single;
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
				PoolId = _1.ReadInt32();
				break;
			case 16u:
				Single = _1.ReadBool();
				break;
			}
		}
	}
}
