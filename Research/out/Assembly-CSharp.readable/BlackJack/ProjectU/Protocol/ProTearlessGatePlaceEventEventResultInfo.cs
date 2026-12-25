using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGatePlaceEventEventResultInfo : IMessage<ProTearlessGatePlaceEventEventResultInfo>, IMessage, IEquatable<ProTearlessGatePlaceEventEventResultInfo>, IDeepCloneable<ProTearlessGatePlaceEventEventResultInfo>
{
	private static readonly MessageParser<ProTearlessGatePlaceEventEventResultInfo> _parser = new MessageParser<ProTearlessGatePlaceEventEventResultInfo>(() => new ProTearlessGatePlaceEventEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicEventResultInfoFieldNumber = 1;

	private ProTearlessGateEventResultInfo BasicEventResultInfo_;

	public const int PlacedGridInfoFieldNumber = 2;

	private ProTearlessGateGridInfo PlacedGridInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGatePlaceEventEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateEventResultInfo BasicEventResultInfo
	{
		get
		{
			return BasicEventResultInfo_;
		}
		set
		{
			BasicEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateGridInfo PlacedGridInfo
	{
		get
		{
			return PlacedGridInfo_;
		}
		set
		{
			PlacedGridInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGatePlaceEventEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGatePlaceEventEventResultInfo(ProTearlessGatePlaceEventEventResultInfo p1)
		: this()
	{
		BasicEventResultInfo_ = ((p1.BasicEventResultInfo_ != null) ? p1.BasicEventResultInfo_.Clone() : null);
		PlacedGridInfo_ = ((p1.PlacedGridInfo_ != null) ? p1.PlacedGridInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGatePlaceEventEventResultInfo Clone()
	{
		return new ProTearlessGatePlaceEventEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGatePlaceEventEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGatePlaceEventEventResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicEventResultInfo, p1.BasicEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(PlacedGridInfo, p1.PlacedGridInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicEventResultInfo_ != null)
		{
			num ^= BasicEventResultInfo.GetHashCode();
		}
		if (PlacedGridInfo_ != null)
		{
			num ^= PlacedGridInfo.GetHashCode();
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
		if (BasicEventResultInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicEventResultInfo);
		}
		if (PlacedGridInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(PlacedGridInfo);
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
		if (BasicEventResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicEventResultInfo);
		}
		if (PlacedGridInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlacedGridInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGatePlaceEventEventResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicEventResultInfo_ != null)
		{
			if (BasicEventResultInfo_ == null)
			{
				BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			BasicEventResultInfo.MergeFrom(p1.BasicEventResultInfo);
		}
		if (p1.PlacedGridInfo_ != null)
		{
			if (PlacedGridInfo_ == null)
			{
				PlacedGridInfo_ = new ProTearlessGateGridInfo();
			}
			PlacedGridInfo.MergeFrom(p1.PlacedGridInfo);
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
				if (BasicEventResultInfo_ == null)
				{
					BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				p1.ReadMessage(BasicEventResultInfo_);
				break;
			case 18u:
				if (PlacedGridInfo_ == null)
				{
					PlacedGridInfo_ = new ProTearlessGateGridInfo();
				}
				p1.ReadMessage(PlacedGridInfo_);
				break;
			}
		}
	}
}
