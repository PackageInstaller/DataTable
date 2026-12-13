using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeTravelStartAck : IMessage<HomeTravelStartAck>, IMessage, IEquatable<HomeTravelStartAck>, IDeepCloneable<HomeTravelStartAck>
{
	private static readonly MessageParser<HomeTravelStartAck> _parser = new MessageParser<HomeTravelStartAck>(() => new HomeTravelStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TravelInfoFieldNumber = 2;

	private ProHomeTravelInfo TravelInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeTravelStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(41);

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
	public ProHomeTravelInfo TravelInfo
	{
		get
		{
			return TravelInfo_;
		}
		set
		{
			TravelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeTravelStartAck()
	{
	}

	[DebuggerNonUserCode]
	public HomeTravelStartAck(HomeTravelStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TravelInfo_ = ((_1.TravelInfo_ != null) ? _1.TravelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeTravelStartAck Clone()
	{
		return new HomeTravelStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeTravelStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeTravelStartAck _1)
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
		if (!object.Equals(TravelInfo, _1.TravelInfo))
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
		if (TravelInfo_ != null)
		{
			num ^= TravelInfo.GetHashCode();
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
		if (TravelInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(TravelInfo);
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
		if (TravelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TravelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeTravelStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TravelInfo_ != null)
		{
			if (TravelInfo_ == null)
			{
				TravelInfo_ = new ProHomeTravelInfo();
			}
			TravelInfo.MergeFrom(_1.TravelInfo);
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
				if (TravelInfo_ == null)
				{
					TravelInfo_ = new ProHomeTravelInfo();
				}
				_1.ReadMessage(TravelInfo_);
				break;
			}
		}
	}
}
