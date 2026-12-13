using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMarquee : IMessage<ProMarquee>, IMessage, IEquatable<ProMarquee>, IDeepCloneable<ProMarquee>
{
	private static readonly MessageParser<ProMarquee> _parser = new MessageParser<ProMarquee>(() => new ProMarquee());

	private UnknownFieldSet _unknownFields;

	public const int SendTimeFieldNumber = 1;

	private long SendTime_;

	public const int TitleFieldNumber = 2;

	private string Title_ = "";

	public const int ContentFieldNumber = 3;

	private string Content_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProMarquee> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(86);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long SendTime
	{
		get
		{
			return SendTime_;
		}
		set
		{
			SendTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Title
	{
		get
		{
			return Title_;
		}
		set
		{
			Title_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Content
	{
		get
		{
			return Content_;
		}
		set
		{
			Content_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProMarquee()
	{
	}

	[DebuggerNonUserCode]
	public ProMarquee(ProMarquee _1)
		: this()
	{
		SendTime_ = _1.SendTime_;
		Title_ = _1.Title_;
		Content_ = _1.Content_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMarquee Clone()
	{
		return new ProMarquee(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMarquee);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMarquee _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SendTime != _1.SendTime)
		{
			return false;
		}
		if (Title != _1.Title)
		{
			return false;
		}
		if (Content != _1.Content)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SendTime != 0L)
		{
			num ^= SendTime.GetHashCode();
		}
		if (Title.Length != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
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
		if (SendTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(SendTime);
		}
		if (Title.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Title);
		}
		if (Content.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Content);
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
		if (SendTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SendTime);
		}
		if (Title.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMarquee _1)
	{
		if (_1 != null)
		{
			if (_1.SendTime != 0L)
			{
				SendTime = _1.SendTime;
			}
			if (_1.Title.Length != 0)
			{
				Title = _1.Title;
			}
			if (_1.Content.Length != 0)
			{
				Content = _1.Content;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				SendTime = _1.ReadInt64();
				break;
			case 18u:
				Title = _1.ReadString();
				break;
			case 26u:
				Content = _1.ReadString();
				break;
			}
		}
	}
}
