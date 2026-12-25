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
	public XiyouSelectWayPointAck(XiyouSelectWayPointAck p1)
		: this()
	{
		Result_ = p1.Result_;
		WayPointInfo_ = ((p1.WayPointInfo_ != null) ? p1.WayPointInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouSelectWayPointAck Clone()
	{
		return new XiyouSelectWayPointAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouSelectWayPointAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouSelectWayPointAck p1)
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
		if (!object.Equals(WayPointInfo, p1.WayPointInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (WayPointInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(WayPointInfo);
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
	public void MergeFrom(XiyouSelectWayPointAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.WayPointInfo_ != null)
		{
			if (WayPointInfo_ == null)
			{
				WayPointInfo_ = new ProXiyouWayPointInfo();
			}
			WayPointInfo.MergeFrom(p1.WayPointInfo);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				if (WayPointInfo_ == null)
				{
					WayPointInfo_ = new ProXiyouWayPointInfo();
				}
				p1.ReadMessage(WayPointInfo_);
				break;
			}
		}
	}
}
