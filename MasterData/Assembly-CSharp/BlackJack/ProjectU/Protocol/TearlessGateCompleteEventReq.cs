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
	public TearlessGateCompleteEventReq(TearlessGateCompleteEventReq _1)
		: this()
	{
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		EventId_ = _1.EventId_;
		IntParam_ = _1.IntParam_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateCompleteEventReq Clone()
	{
		return new TearlessGateCompleteEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateCompleteEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateCompleteEventReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Pos, _1.Pos))
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (IntParam != _1.IntParam)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Pos_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Pos);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
		}
		if (IntParam != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(IntParam);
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
	public void MergeFrom(TearlessGateCompleteEventReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(_1.Pos);
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
		}
		if (_1.IntParam != 0)
		{
			IntParam = _1.IntParam;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 10u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				_1.ReadMessage(Pos_);
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			case 24u:
				IntParam = _1.ReadInt32();
				break;
			}
		}
	}
}
