using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanAddReq : IMessage<SoulFilterPlanAddReq>, IMessage, IEquatable<SoulFilterPlanAddReq>, IDeepCloneable<SoulFilterPlanAddReq>
{
	private static readonly MessageParser<SoulFilterPlanAddReq> _parser = new MessageParser<SoulFilterPlanAddReq>(() => new SoulFilterPlanAddReq());

	private UnknownFieldSet _unknownFields;

	public const int FilterPlanInfoFieldNumber = 1;

	private ProSoulFilterPlanInfo FilterPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanAddReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SoulFilterPlanAddReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanAddReq(SoulFilterPlanAddReq p1)
		: this()
	{
		FilterPlanInfo_ = ((p1.FilterPlanInfo_ != null) ? p1.FilterPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanAddReq Clone()
	{
		return new SoulFilterPlanAddReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulFilterPlanAddReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanAddReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (FilterPlanInfo_ != null)
		{
			p1.WriteRawTag(10);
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
	public void MergeFrom(SoulFilterPlanAddReq p1)
	{
		if (p1 == null)
		{
			return;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (FilterPlanInfo_ == null)
			{
				FilterPlanInfo_ = new ProSoulFilterPlanInfo();
			}
			p1.ReadMessage(FilterPlanInfo_);
		}
	}
}
