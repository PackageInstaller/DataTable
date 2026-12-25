using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChangeWorldMapAck : IMessage<ChangeWorldMapAck>, IMessage, IEquatable<ChangeWorldMapAck>, IDeepCloneable<ChangeWorldMapAck>
{
	private static readonly MessageParser<ChangeWorldMapAck> _parser = new MessageParser<ChangeWorldMapAck>(() => new ChangeWorldMapAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TargetWorldIdFieldNumber = 2;

	private int TargetWorldId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChangeWorldMapAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int TargetWorldId
	{
		get
		{
			return TargetWorldId_;
		}
		set
		{
			TargetWorldId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChangeWorldMapAck()
	{
	}

	[DebuggerNonUserCode]
	public ChangeWorldMapAck(ChangeWorldMapAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TargetWorldId_ = p1.TargetWorldId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeWorldMapAck Clone()
	{
		return new ChangeWorldMapAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChangeWorldMapAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeWorldMapAck p1)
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
		if (TargetWorldId != p1.TargetWorldId)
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
		if (TargetWorldId != 0)
		{
			num ^= TargetWorldId.GetHashCode();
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
		if (TargetWorldId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TargetWorldId);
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
		if (TargetWorldId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetWorldId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChangeWorldMapAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.TargetWorldId != 0)
			{
				TargetWorldId = p1.TargetWorldId;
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
				TargetWorldId = p1.ReadInt32();
				break;
			}
		}
	}
}
