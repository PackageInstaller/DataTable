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
	public ChangeWorldGroupAck(ChangeWorldGroupAck p1)
		: this()
	{
		Result_ = p1.Result_;
		WorldGroupId_ = p1.WorldGroupId_;
		WorldId_ = p1.WorldId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeWorldGroupAck Clone()
	{
		return new ChangeWorldGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChangeWorldGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeWorldGroupAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (WorldGroupId != p1.WorldGroupId)
		{
			return false;
		}
		if (WorldId != p1.WorldId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (WorldGroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(WorldGroupId);
		}
		if (WorldId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(WorldId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ChangeWorldGroupAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.WorldGroupId != 0)
			{
				WorldGroupId = p1.WorldGroupId;
			}
			if (p1.WorldId != 0)
			{
				WorldId = p1.WorldId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				WorldGroupId = p1.ReadInt32();
				break;
			case 24u:
				WorldId = p1.ReadInt32();
				break;
			}
		}
	}
}
