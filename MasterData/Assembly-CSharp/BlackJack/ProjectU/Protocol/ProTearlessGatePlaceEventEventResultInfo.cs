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
	public ProTearlessGatePlaceEventEventResultInfo(ProTearlessGatePlaceEventEventResultInfo _1)
		: this()
	{
		BasicEventResultInfo_ = ((_1.BasicEventResultInfo_ != null) ? _1.BasicEventResultInfo_.Clone() : null);
		PlacedGridInfo_ = ((_1.PlacedGridInfo_ != null) ? _1.PlacedGridInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGatePlaceEventEventResultInfo Clone()
	{
		return new ProTearlessGatePlaceEventEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGatePlaceEventEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGatePlaceEventEventResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicEventResultInfo, _1.BasicEventResultInfo))
		{
			return false;
		}
		if (!object.Equals(PlacedGridInfo, _1.PlacedGridInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicEventResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicEventResultInfo);
		}
		if (PlacedGridInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(PlacedGridInfo);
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
	public void MergeFrom(ProTearlessGatePlaceEventEventResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicEventResultInfo_ != null)
		{
			if (BasicEventResultInfo_ == null)
			{
				BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			BasicEventResultInfo.MergeFrom(_1.BasicEventResultInfo);
		}
		if (_1.PlacedGridInfo_ != null)
		{
			if (PlacedGridInfo_ == null)
			{
				PlacedGridInfo_ = new ProTearlessGateGridInfo();
			}
			PlacedGridInfo.MergeFrom(_1.PlacedGridInfo);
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
				if (BasicEventResultInfo_ == null)
				{
					BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				_1.ReadMessage(BasicEventResultInfo_);
				break;
			case 18u:
				if (PlacedGridInfo_ == null)
				{
					PlacedGridInfo_ = new ProTearlessGateGridInfo();
				}
				_1.ReadMessage(PlacedGridInfo_);
				break;
			}
		}
	}
}
