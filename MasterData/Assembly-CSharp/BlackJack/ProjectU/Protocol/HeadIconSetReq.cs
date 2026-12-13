using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HeadIconSetReq : IMessage<HeadIconSetReq>, IMessage, IEquatable<HeadIconSetReq>, IDeepCloneable<HeadIconSetReq>
{
	private static readonly MessageParser<HeadIconSetReq> _parser = new MessageParser<HeadIconSetReq>(() => new HeadIconSetReq());

	private UnknownFieldSet _unknownFields;

	public const int HeadPortraitIdFieldNumber = 1;

	private int HeadPortraitId_;

	public const int HeadFrameIdFieldNumber = 2;

	private int HeadFrameId_;

	[DebuggerNonUserCode]
	public static MessageParser<HeadIconSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(7);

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
	public HeadIconSetReq()
	{
	}

	[DebuggerNonUserCode]
	public HeadIconSetReq(HeadIconSetReq _1)
		: this()
	{
		HeadPortraitId_ = _1.HeadPortraitId_;
		HeadFrameId_ = _1.HeadFrameId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HeadIconSetReq Clone()
	{
		return new HeadIconSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HeadIconSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HeadIconSetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HeadPortraitId != _1.HeadPortraitId)
		{
			return false;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (HeadPortraitId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HeadPortraitId);
		}
		if (HeadFrameId != 0)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(HeadIconSetReq _1)
	{
		if (_1 != null)
		{
			if (_1.HeadPortraitId != 0)
			{
				HeadPortraitId = _1.HeadPortraitId;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				HeadPortraitId = _1.ReadInt32();
				break;
			case 16u:
				HeadFrameId = _1.ReadInt32();
				break;
			}
		}
	}
}
