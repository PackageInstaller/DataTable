using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HeadIconSetAck : IMessage<HeadIconSetAck>, IMessage, IEquatable<HeadIconSetAck>, IDeepCloneable<HeadIconSetAck>
{
	private static readonly MessageParser<HeadIconSetAck> _parser = new MessageParser<HeadIconSetAck>(() => new HeadIconSetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int HeadPortraitIdFieldNumber = 2;

	private int HeadPortraitId_;

	public const int HeadFrameIdFieldNumber = 3;

	private int HeadFrameId_;

	[DebuggerNonUserCode]
	public static MessageParser<HeadIconSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(8);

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
	public HeadIconSetAck()
	{
	}

	[DebuggerNonUserCode]
	public HeadIconSetAck(HeadIconSetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		HeadPortraitId_ = p1.HeadPortraitId_;
		HeadFrameId_ = p1.HeadFrameId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HeadIconSetAck Clone()
	{
		return new HeadIconSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HeadIconSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HeadIconSetAck p1)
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
		if (HeadPortraitId != p1.HeadPortraitId)
		{
			return false;
		}
		if (HeadFrameId != p1.HeadFrameId)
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
		if (HeadPortraitId != 0)
		{
			num ^= HeadPortraitId.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (HeadPortraitId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HeadPortraitId);
		}
		if (HeadFrameId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HeadFrameId);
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
		if (HeadPortraitId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadPortraitId);
		}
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
	public void MergeFrom(HeadIconSetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.HeadPortraitId != 0)
			{
				HeadPortraitId = p1.HeadPortraitId;
			}
			if (p1.HeadFrameId != 0)
			{
				HeadFrameId = p1.HeadFrameId;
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
				HeadPortraitId = p1.ReadInt32();
				break;
			case 24u:
				HeadFrameId = p1.ReadInt32();
				break;
			}
		}
	}
}
