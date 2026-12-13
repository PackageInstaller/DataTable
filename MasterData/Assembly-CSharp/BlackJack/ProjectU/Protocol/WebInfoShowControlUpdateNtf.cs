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
	public WebInfoShowControlUpdateNtf(WebInfoShowControlUpdateNtf _1)
		: this()
	{
		WebInfo_ = ((_1.WebInfo_ != null) ? _1.WebInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WebInfoShowControlUpdateNtf Clone()
	{
		return new WebInfoShowControlUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WebInfoShowControlUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(WebInfoShowControlUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(WebInfo, _1.WebInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (WebInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(WebInfo);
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
	public void MergeFrom(WebInfoShowControlUpdateNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.WebInfo_ != null)
		{
			if (WebInfo_ == null)
			{
				WebInfo_ = new ProWebInfoShowControl();
			}
			WebInfo.MergeFrom(_1.WebInfo);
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
			if (WebInfo_ == null)
			{
				WebInfo_ = new ProWebInfoShowControl();
			}
			_1.ReadMessage(WebInfo_);
		}
	}
}
