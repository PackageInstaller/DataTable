using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class NewMarqueeNtf : IMessage<NewMarqueeNtf>, IMessage, IEquatable<NewMarqueeNtf>, IDeepCloneable<NewMarqueeNtf>
{
	private static readonly MessageParser<NewMarqueeNtf> _parser = new MessageParser<NewMarqueeNtf>(() => new NewMarqueeNtf());

	private UnknownFieldSet _unknownFields;

	public const int MarqueueInfoFieldNumber = 1;

	private ProMarquee MarqueueInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<NewMarqueeNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GmReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProMarquee MarqueueInfo
	{
		get
		{
			return MarqueueInfo_;
		}
		set
		{
			MarqueueInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public NewMarqueeNtf()
	{
	}

	[DebuggerNonUserCode]
	public NewMarqueeNtf(NewMarqueeNtf p1)
		: this()
	{
		MarqueueInfo_ = ((p1.MarqueueInfo_ != null) ? p1.MarqueueInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NewMarqueeNtf Clone()
	{
		return new NewMarqueeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as NewMarqueeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(NewMarqueeNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(MarqueueInfo, p1.MarqueueInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MarqueueInfo_ != null)
		{
			num ^= MarqueueInfo.GetHashCode();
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
		if (MarqueueInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(MarqueueInfo);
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
		if (MarqueueInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MarqueueInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NewMarqueeNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.MarqueueInfo_ != null)
		{
			if (MarqueueInfo_ == null)
			{
				MarqueueInfo_ = new ProMarquee();
			}
			MarqueueInfo.MergeFrom(p1.MarqueueInfo);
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
			if (MarqueueInfo_ == null)
			{
				MarqueueInfo_ = new ProMarquee();
			}
			p1.ReadMessage(MarqueueInfo_);
		}
	}
}
