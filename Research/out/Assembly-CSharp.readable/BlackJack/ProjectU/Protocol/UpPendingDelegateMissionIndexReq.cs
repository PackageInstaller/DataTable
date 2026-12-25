using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UpPendingDelegateMissionIndexReq : IMessage<UpPendingDelegateMissionIndexReq>, IMessage, IEquatable<UpPendingDelegateMissionIndexReq>, IDeepCloneable<UpPendingDelegateMissionIndexReq>
{
	private static readonly MessageParser<UpPendingDelegateMissionIndexReq> _parser = new MessageParser<UpPendingDelegateMissionIndexReq>(() => new UpPendingDelegateMissionIndexReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	[DebuggerNonUserCode]
	public static MessageParser<UpPendingDelegateMissionIndexReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UpPendingDelegateMissionIndexReq()
	{
	}

	[DebuggerNonUserCode]
	public UpPendingDelegateMissionIndexReq(UpPendingDelegateMissionIndexReq p1)
		: this()
	{
		Index_ = p1.Index_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UpPendingDelegateMissionIndexReq Clone()
	{
		return new UpPendingDelegateMissionIndexReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UpPendingDelegateMissionIndexReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UpPendingDelegateMissionIndexReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UpPendingDelegateMissionIndexReq p1)
	{
		if (p1 != null)
		{
			if (p1.Index != 0)
			{
				Index = p1.Index;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Index = p1.ReadInt32();
			}
		}
	}
}
