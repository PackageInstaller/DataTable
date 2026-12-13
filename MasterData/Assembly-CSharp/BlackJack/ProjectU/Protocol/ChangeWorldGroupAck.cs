using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChangeWorldGroupAck : IMessage<ChangeWorldGroupAck>, IMessage, IEquatable<ChangeWorldGroupAck>, IDeepCloneable<ChangeWorldGroupAck>
{
	private static readonly MessageParser<ChangeWorldGroupAck> _parser = new MessageParser<ChangeWorldGroupAck>(() => new ChangeWorldGroupAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WorldGroupIdFieldNumber = 2;

	private int WorldGroupId_;

	public const int WorldIdFieldNumber = 3;

	private int WorldId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChangeWorldGroupAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(17);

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
	public int WorldGroupId
	{
		get
		{
			return WorldGroupId_;
		}
		set
		{
			WorldGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WorldId
	{
		get
		{
			return WorldId_;
		}
		set
		{
			WorldId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChangeWorldGroupAck()
	{
	}

	[DebuggerNonUserCode]
	public ChangeWorldGroupAck(ChangeWorldGroupAck _1)
		: this()
	{
		Result_ = _1.Result_;
		WorldGroupId_ = _1.WorldGroupId_;
		WorldId_ = _1.WorldId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeWorldGroupAck Clone()
	{
		return new ChangeWorldGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChangeWorldGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeWorldGroupAck _1)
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
		if (WorldGroupId != _1.WorldGroupId)
		{
			return false;
		}
		if (WorldId != _1.WorldId)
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
		if (WorldGroupId != 0)
		{
			num ^= WorldGroupId.GetHashCode();
		}
		if (WorldId != 0)
		{
			num ^= WorldId.GetHashCode();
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
		if (WorldGroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(WorldGroupId);
		}
		if (WorldId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WorldId);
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
		if (WorldGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldGroupId);
		}
		if (WorldId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChangeWorldGroupAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.WorldGroupId != 0)
			{
				WorldGroupId = _1.WorldGroupId;
			}
			if (_1.WorldId != 0)
			{
				WorldId = _1.WorldId;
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
				WorldGroupId = _1.ReadInt32();
				break;
			case 24u:
				WorldId = _1.ReadInt32();
				break;
			}
		}
	}
}
