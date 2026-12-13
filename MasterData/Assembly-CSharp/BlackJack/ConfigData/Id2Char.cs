using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class Id2Char : IMessage<Id2Char>, IMessage, IEquatable<Id2Char>, IDeepCloneable<Id2Char>
{
	private static readonly MessageParser<Id2Char> _parser = new MessageParser<Id2Char>(() => new Id2Char());

	private UnknownFieldSet _unknownFields;

	public const int WayPointIdFieldNumber = 1;

	private int WayPointId_;

	public const int PoolIdFieldNumber = 2;

	private int PoolId_;

	[DebuggerNonUserCode]
	public static MessageParser<Id2Char> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(120);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int WayPointId
	{
		get
		{
			return WayPointId_;
		}
		set
		{
			WayPointId_ = value;
		}
	}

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
	public Id2Char()
	{
	}

	[DebuggerNonUserCode]
	public Id2Char(Id2Char _1)
		: this()
	{
		WayPointId_ = _1.WayPointId_;
		PoolId_ = _1.PoolId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public Id2Char Clone()
	{
		return new Id2Char(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as Id2Char);
	}

	[DebuggerNonUserCode]
	public bool Equals(Id2Char _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WayPointId != _1.WayPointId)
		{
			return false;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WayPointId != 0)
		{
			num ^= WayPointId.GetHashCode();
		}
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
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
		if (WayPointId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WayPointId);
		}
		if (PoolId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PoolId);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Id2Char _1)
	{
		if (_1 != null)
		{
			if (_1.WayPointId != 0)
			{
				WayPointId = _1.WayPointId;
			}
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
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
				WayPointId = _1.ReadInt32();
				break;
			case 16u:
				PoolId = _1.ReadInt32();
				break;
			}
		}
	}
}
