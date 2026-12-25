using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainEventNodeSelectIndexReq : IMessage<MountainEventNodeSelectIndexReq>, IMessage, IEquatable<MountainEventNodeSelectIndexReq>, IDeepCloneable<MountainEventNodeSelectIndexReq>
{
	private static readonly MessageParser<MountainEventNodeSelectIndexReq> _parser = new MessageParser<MountainEventNodeSelectIndexReq>(() => new MountainEventNodeSelectIndexReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectIndexFieldNumber = 1;

	private int SelectIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainEventNodeSelectIndexReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainEventNodeSelectIndexReq()
	{
	}

	[DebuggerNonUserCode]
	public MountainEventNodeSelectIndexReq(MountainEventNodeSelectIndexReq p1)
		: this()
	{
		SelectIndex_ = p1.SelectIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainEventNodeSelectIndexReq Clone()
	{
		return new MountainEventNodeSelectIndexReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MountainEventNodeSelectIndexReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainEventNodeSelectIndexReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SelectIndex != p1.SelectIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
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
		if (SelectIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SelectIndex);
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
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainEventNodeSelectIndexReq p1)
	{
		if (p1 != null)
		{
			if (p1.SelectIndex != 0)
			{
				SelectIndex = p1.SelectIndex;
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
				SelectIndex = p1.ReadInt32();
			}
		}
	}
}
