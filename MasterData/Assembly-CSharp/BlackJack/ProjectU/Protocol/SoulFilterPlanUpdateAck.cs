using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanUpdateAck : IMessage<SoulFilterPlanUpdateAck>, IMessage, IEquatable<SoulFilterPlanUpdateAck>, IDeepCloneable<SoulFilterPlanUpdateAck>
{
	private static readonly MessageParser<SoulFilterPlanUpdateAck> _parser = new MessageParser<SoulFilterPlanUpdateAck>(() => new SoulFilterPlanUpdateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int FilterPlanInfoFieldNumber = 3;

	private ProSoulFilterPlanInfo FilterPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanUpdateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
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
	public SoulFilterPlanUpdateAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanUpdateAck(SoulFilterPlanUpdateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Index_ = _1.Index_;
		FilterPlanInfo_ = ((_1.FilterPlanInfo_ != null) ? _1.FilterPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanUpdateAck Clone()
	{
		return new SoulFilterPlanUpdateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulFilterPlanUpdateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanUpdateAck _1)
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
		if (Index != _1.Index)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (FilterPlanInfo_ != null)
		{
			_1.WriteRawTag(26);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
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
	public void MergeFrom(SoulFilterPlanUpdateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Index != 0)
		{
			Index = _1.Index;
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
			case 16u:
				Index = _1.ReadInt32();
				break;
			case 26u:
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
