using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChangeWorldGroupReq : IMessage<ChangeWorldGroupReq>, IMessage, IEquatable<ChangeWorldGroupReq>, IDeepCloneable<ChangeWorldGroupReq>
{
	private static readonly MessageParser<ChangeWorldGroupReq> _parser = new MessageParser<ChangeWorldGroupReq>(() => new ChangeWorldGroupReq());

	private UnknownFieldSet _unknownFields;

	public const int WorldGroupIdFieldNumber = 1;

	private int WorldGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChangeWorldGroupReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ChangeWorldGroupReq()
	{
	}

	[DebuggerNonUserCode]
	public ChangeWorldGroupReq(ChangeWorldGroupReq _1)
		: this()
	{
		WorldGroupId_ = _1.WorldGroupId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeWorldGroupReq Clone()
	{
		return new ChangeWorldGroupReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChangeWorldGroupReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeWorldGroupReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WorldGroupId != _1.WorldGroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WorldGroupId != 0)
		{
			num ^= WorldGroupId.GetHashCode();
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
		if (WorldGroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WorldGroupId);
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
		if (WorldGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChangeWorldGroupReq _1)
	{
		if (_1 != null)
		{
			if (_1.WorldGroupId != 0)
			{
				WorldGroupId = _1.WorldGroupId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				WorldGroupId = _1.ReadInt32();
			}
		}
	}
}
