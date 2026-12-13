using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanUpdateReq : IMessage<SoulFilterPlanUpdateReq>, IMessage, IEquatable<SoulFilterPlanUpdateReq>, IDeepCloneable<SoulFilterPlanUpdateReq>
{
	private static readonly MessageParser<SoulFilterPlanUpdateReq> _parser = new MessageParser<SoulFilterPlanUpdateReq>(() => new SoulFilterPlanUpdateReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int FilterPlanInfoFieldNumber = 2;

	private ProSoulFilterPlanInfo FilterPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SoulFilterPlanUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanUpdateReq(SoulFilterPlanUpdateReq _1)
		: this()
	{
		Index_ = _1.Index_;
		FilterPlanInfo_ = ((_1.FilterPlanInfo_ != null) ? _1.FilterPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanUpdateReq Clone()
	{
		return new SoulFilterPlanUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulFilterPlanUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanUpdateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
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
	public void MergeFrom(SoulFilterPlanUpdateReq _1)
	{
		if (_1 == null)
		{
			return;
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
				Index = _1.ReadInt32();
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
