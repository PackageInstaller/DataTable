using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateEventResultInfo : IMessage<ProTearlessGateEventResultInfo>, IMessage, IEquatable<ProTearlessGateEventResultInfo>, IDeepCloneable<ProTearlessGateEventResultInfo>
{
	private static readonly MessageParser<ProTearlessGateEventResultInfo> _parser = new MessageParser<ProTearlessGateEventResultInfo>(() => new ProTearlessGateEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo BasicResultInfo_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo BasicResultInfo
	{
		get
		{
			return BasicResultInfo_;
		}
		set
		{
			BasicResultInfo_ = value;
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
	public ProTearlessGateEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEventResultInfo(ProTearlessGateEventResultInfo _1)
		: this()
	{
		BasicResultInfo_ = ((_1.BasicResultInfo_ != null) ? _1.BasicResultInfo_.Clone() : null);
		EventId_ = _1.EventId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateEventResultInfo Clone()
	{
		return new ProTearlessGateEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateEventResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicResultInfo, _1.BasicResultInfo))
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicResultInfo_ != null)
		{
			num ^= BasicResultInfo.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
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
		if (BasicResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicResultInfo);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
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
		if (BasicResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicResultInfo);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateEventResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicResultInfo_ != null)
		{
			if (BasicResultInfo_ == null)
			{
				BasicResultInfo_ = new ProTearlessGateResultInfo();
			}
			BasicResultInfo.MergeFrom(_1.BasicResultInfo);
		}
		if (_1.EventId != 0)
		{
			EventId = _1.EventId;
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
				if (BasicResultInfo_ == null)
				{
					BasicResultInfo_ = new ProTearlessGateResultInfo();
				}
				_1.ReadMessage(BasicResultInfo_);
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			}
		}
	}
}
