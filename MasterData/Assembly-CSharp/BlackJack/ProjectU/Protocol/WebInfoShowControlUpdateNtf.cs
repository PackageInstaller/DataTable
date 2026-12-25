using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WebInfoShowControlUpdateNtf : IMessage<WebInfoShowControlUpdateNtf>, IMessage, IEquatable<WebInfoShowControlUpdateNtf>, IDeepCloneable<WebInfoShowControlUpdateNtf>
{
	private static readonly MessageParser<WebInfoShowControlUpdateNtf> _parser = new MessageParser<WebInfoShowControlUpdateNtf>(() => new WebInfoShowControlUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int WebInfoFieldNumber = 1;

	private ProWebInfoShowControl WebInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<WebInfoShowControlUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProWebInfoShowControl WebInfo
	{
		get
		{
			return WebInfo_;
		}
		set
		{
			WebInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WebInfoShowControlUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public WebInfoShowControlUpdateNtf(WebInfoShowControlUpdateNtf p1)
		: this()
	{
		WebInfo_ = ((p1.WebInfo_ != null) ? p1.WebInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WebInfoShowControlUpdateNtf Clone()
	{
		return new WebInfoShowControlUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WebInfoShowControlUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(WebInfoShowControlUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(WebInfo, p1.WebInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WebInfo_ != null)
		{
			num ^= WebInfo.GetHashCode();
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
		if (WebInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(WebInfo);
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
		if (WebInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(WebInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WebInfoShowControlUpdateNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.WebInfo_ != null)
		{
			if (WebInfo_ == null)
			{
				WebInfo_ = new ProWebInfoShowControl();
			}
			WebInfo.MergeFrom(p1.WebInfo);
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
			if (WebInfo_ == null)
			{
				WebInfo_ = new ProWebInfoShowControl();
			}
			p1.ReadMessage(WebInfo_);
		}
	}
}
