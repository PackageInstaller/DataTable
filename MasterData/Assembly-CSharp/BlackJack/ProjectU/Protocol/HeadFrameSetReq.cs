using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HeadFrameSetReq : IMessage<HeadFrameSetReq>, IMessage, IEquatable<HeadFrameSetReq>, IDeepCloneable<HeadFrameSetReq>
{
	private static readonly MessageParser<HeadFrameSetReq> _parser = new MessageParser<HeadFrameSetReq>(() => new HeadFrameSetReq());

	private UnknownFieldSet _unknownFields;

	public const int HeadFrameIdFieldNumber = 1;

	private int HeadFrameId_;

	[DebuggerNonUserCode]
	public static MessageParser<HeadFrameSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HeadFrameId
	{
		get
		{
			return HeadFrameId_;
		}
		set
		{
			HeadFrameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HeadFrameSetReq()
	{
	}

	[DebuggerNonUserCode]
	public HeadFrameSetReq(HeadFrameSetReq _1)
		: this()
	{
		HeadFrameId_ = _1.HeadFrameId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HeadFrameSetReq Clone()
	{
		return new HeadFrameSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HeadFrameSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HeadFrameSetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HeadFrameId != _1.HeadFrameId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HeadFrameId != 0)
		{
			num ^= HeadFrameId.GetHashCode();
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
		if (HeadFrameId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HeadFrameId);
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
		if (HeadFrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadFrameId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HeadFrameSetReq _1)
	{
		if (_1 != null)
		{
			if (_1.HeadFrameId != 0)
			{
				HeadFrameId = _1.HeadFrameId;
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
				HeadFrameId = _1.ReadInt32();
			}
		}
	}
}
