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
	public NewMarqueeNtf(NewMarqueeNtf _1)
		: this()
	{
		MarqueueInfo_ = ((_1.MarqueueInfo_ != null) ? _1.MarqueueInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NewMarqueeNtf Clone()
	{
		return new NewMarqueeNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as NewMarqueeNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(NewMarqueeNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(MarqueueInfo, _1.MarqueueInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MarqueueInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(MarqueueInfo);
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
	public void MergeFrom(NewMarqueeNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.MarqueueInfo_ != null)
		{
			if (MarqueueInfo_ == null)
			{
				MarqueueInfo_ = new ProMarquee();
			}
			MarqueueInfo.MergeFrom(_1.MarqueueInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (MarqueueInfo_ == null)
			{
				MarqueueInfo_ = new ProMarquee();
			}
			_1.ReadMessage(MarqueueInfo_);
		}
	}
}
