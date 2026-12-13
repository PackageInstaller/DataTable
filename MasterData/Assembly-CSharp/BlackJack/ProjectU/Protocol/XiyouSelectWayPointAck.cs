using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouSelectWayPointAck : IMessage<XiyouSelectWayPointAck>, IMessage, IEquatable<XiyouSelectWayPointAck>, IDeepCloneable<XiyouSelectWayPointAck>
{
	private static readonly MessageParser<XiyouSelectWayPointAck> _parser = new MessageParser<XiyouSelectWayPointAck>(() => new XiyouSelectWayPointAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WayPointInfoFieldNumber = 2;

	private ProXiyouWayPointInfo WayPointInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouSelectWayPointAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(5);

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
	public ProXiyouWayPointInfo WayPointInfo
	{
		get
		{
			return WayPointInfo_;
		}
		set
		{
			WayPointInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouSelectWayPointAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouSelectWayPointAck(XiyouSelectWayPointAck _1)
		: this()
	{
		Result_ = _1.Result_;
		WayPointInfo_ = ((_1.WayPointInfo_ != null) ? _1.WayPointInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouSelectWayPointAck Clone()
	{
		return new XiyouSelectWayPointAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouSelectWayPointAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouSelectWayPointAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(WayPointInfo, _1.WayPointInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (WayPointInfo_ != null)
		{
			num ^= WayPointInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (WayPointInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(WayPointInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (WayPointInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WayPointInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouSelectWayPointAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.WayPointInfo_ != null)
		{
			if (WayPointInfo_ == null)
			{
				WayPointInfo_ = new ProXiyouWayPointInfo();
			}
			WayPointInfo.MergeFrom(_1.WayPointInfo);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (WayPointInfo_ == null)
				{
					WayPointInfo_ = new ProXiyouWayPointInfo();
				}
				_1.ReadMessage(WayPointInfo_);
				break;
			}
		}
	}
}
