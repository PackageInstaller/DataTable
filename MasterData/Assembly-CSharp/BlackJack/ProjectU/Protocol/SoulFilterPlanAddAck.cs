using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanAddAck : IMessage<SoulFilterPlanAddAck>, IMessage, IEquatable<SoulFilterPlanAddAck>, IDeepCloneable<SoulFilterPlanAddAck>
{
	private static readonly MessageParser<SoulFilterPlanAddAck> _parser = new MessageParser<SoulFilterPlanAddAck>(() => new SoulFilterPlanAddAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FilterPlanInfoFieldNumber = 2;

	private ProSoulFilterPlanInfo FilterPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanAddAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(9);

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
	public ProSoulFilterPlanInfo FilterPlanInfo
	{
		get
		{
			return FilterPlanInfo_;
		}
		set
		{
			FilterPlanInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanAddAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanAddAck(SoulFilterPlanAddAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FilterPlanInfo_ = ((_1.FilterPlanInfo_ != null) ? _1.FilterPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanAddAck Clone()
	{
		return new SoulFilterPlanAddAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulFilterPlanAddAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanAddAck _1)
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
		if (!object.Equals(FilterPlanInfo, _1.FilterPlanInfo))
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
		if (FilterPlanInfo_ != null)
		{
			num ^= FilterPlanInfo.GetHashCode();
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
		if (FilterPlanInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(FilterPlanInfo);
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
		if (FilterPlanInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FilterPlanInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanAddAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.FilterPlanInfo_ != null)
		{
			if (FilterPlanInfo_ == null)
			{
				FilterPlanInfo_ = new ProSoulFilterPlanInfo();
			}
			FilterPlanInfo.MergeFrom(_1.FilterPlanInfo);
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
				if (FilterPlanInfo_ == null)
				{
					FilterPlanInfo_ = new ProSoulFilterPlanInfo();
				}
				_1.ReadMessage(FilterPlanInfo_);
				break;
			}
		}
	}
}
