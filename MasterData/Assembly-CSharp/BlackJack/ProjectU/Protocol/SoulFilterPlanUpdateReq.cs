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
	public SoulFilterPlanUpdateReq(SoulFilterPlanUpdateReq p1)
		: this()
	{
		Index_ = p1.Index_;
		FilterPlanInfo_ = ((p1.FilterPlanInfo_ != null) ? p1.FilterPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanUpdateReq Clone()
	{
		return new SoulFilterPlanUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulFilterPlanUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanUpdateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (!object.Equals(FilterPlanInfo, p1.FilterPlanInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (FilterPlanInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(FilterPlanInfo);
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
	public void MergeFrom(SoulFilterPlanUpdateReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Index != 0)
		{
			Index = p1.Index;
		}
		if (p1.FilterPlanInfo_ != null)
		{
			if (FilterPlanInfo_ == null)
			{
				FilterPlanInfo_ = new ProSoulFilterPlanInfo();
			}
			FilterPlanInfo.MergeFrom(p1.FilterPlanInfo);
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
				Index = p1.ReadInt32();
				break;
			case 18u:
				if (FilterPlanInfo_ == null)
				{
					FilterPlanInfo_ = new ProSoulFilterPlanInfo();
				}
				p1.ReadMessage(FilterPlanInfo_);
				break;
			}
		}
	}
}
