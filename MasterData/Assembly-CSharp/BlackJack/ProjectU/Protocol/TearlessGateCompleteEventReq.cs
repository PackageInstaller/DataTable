using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateCompleteEventReq : IMessage<TearlessGateCompleteEventReq>, IMessage, IEquatable<TearlessGateCompleteEventReq>, IDeepCloneable<TearlessGateCompleteEventReq>
{
	private static readonly MessageParser<TearlessGateCompleteEventReq> _parser = new MessageParser<TearlessGateCompleteEventReq>(() => new TearlessGateCompleteEventReq());

	private UnknownFieldSet _unknownFields;

	public const int PosFieldNumber = 1;

	private ProGrid2D Pos_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int IntParamFieldNumber = 3;

	private int IntParam_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateCompleteEventReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGrid2D Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IntParam
	{
		get
		{
			return IntParam_;
		}
		set
		{
			IntParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateCompleteEventReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateCompleteEventReq(TearlessGateCompleteEventReq p1)
		: this()
	{
		Pos_ = ((p1.Pos_ != null) ? p1.Pos_.Clone() : null);
		EventId_ = p1.EventId_;
		IntParam_ = p1.IntParam_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateCompleteEventReq Clone()
	{
		return new TearlessGateCompleteEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateCompleteEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateCompleteEventReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Pos, p1.Pos))
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (IntParam != p1.IntParam)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (IntParam != 0)
		{
			num ^= IntParam.GetHashCode();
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
		if (Pos_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Pos);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EventId);
		}
		if (IntParam != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(IntParam);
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
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (IntParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IntParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateCompleteEventReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(p1.Pos);
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		if (p1.IntParam != 0)
		{
			IntParam = p1.IntParam;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				p1.ReadMessage(Pos_);
				break;
			case 16u:
				EventId = p1.ReadInt32();
				break;
			case 24u:
				IntParam = p1.ReadInt32();
				break;
			}
		}
	}
}
