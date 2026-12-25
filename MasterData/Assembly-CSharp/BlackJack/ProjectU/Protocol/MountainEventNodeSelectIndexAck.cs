using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainEventNodeSelectIndexAck : IMessage<MountainEventNodeSelectIndexAck>, IMessage, IEquatable<MountainEventNodeSelectIndexAck>, IDeepCloneable<MountainEventNodeSelectIndexAck>
{
	private static readonly MessageParser<MountainEventNodeSelectIndexAck> _parser = new MessageParser<MountainEventNodeSelectIndexAck>(() => new MountainEventNodeSelectIndexAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SelectIndexFieldNumber = 2;

	private int SelectIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainEventNodeSelectIndexAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(19);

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
	public MountainEventNodeSelectIndexAck()
	{
	}

	[DebuggerNonUserCode]
	public MountainEventNodeSelectIndexAck(MountainEventNodeSelectIndexAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SelectIndex_ = p1.SelectIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainEventNodeSelectIndexAck Clone()
	{
		return new MountainEventNodeSelectIndexAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MountainEventNodeSelectIndexAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainEventNodeSelectIndexAck p1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SelectIndex != 0)
		{
			p1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(MountainEventNodeSelectIndexAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				SelectIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
