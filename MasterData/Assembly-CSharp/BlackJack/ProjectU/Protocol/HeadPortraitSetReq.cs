using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HeadPortraitSetReq : IMessage<HeadPortraitSetReq>, IMessage, IEquatable<HeadPortraitSetReq>, IDeepCloneable<HeadPortraitSetReq>
{
	private static readonly MessageParser<HeadPortraitSetReq> _parser = new MessageParser<HeadPortraitSetReq>(() => new HeadPortraitSetReq());

	private UnknownFieldSet _unknownFields;

	public const int HeadPortraitIdFieldNumber = 1;

	private int HeadPortraitId_;

	[DebuggerNonUserCode]
	public static MessageParser<HeadPortraitSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HeadPortraitId
	{
		get
		{
			return HeadPortraitId_;
		}
		set
		{
			HeadPortraitId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HeadPortraitSetReq()
	{
	}

	[DebuggerNonUserCode]
	public HeadPortraitSetReq(HeadPortraitSetReq p1)
		: this()
	{
		HeadPortraitId_ = p1.HeadPortraitId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HeadPortraitSetReq Clone()
	{
		return new HeadPortraitSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HeadPortraitSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HeadPortraitSetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (HeadPortraitId != p1.HeadPortraitId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HeadPortraitId != 0)
		{
			num ^= HeadPortraitId.GetHashCode();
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
		if (HeadPortraitId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(HeadPortraitId);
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
		if (HeadPortraitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadPortraitId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HeadPortraitSetReq p1)
	{
		if (p1 != null)
		{
			if (p1.HeadPortraitId != 0)
			{
				HeadPortraitId = p1.HeadPortraitId;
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
				HeadPortraitId = p1.ReadInt32();
			}
		}
	}
}
