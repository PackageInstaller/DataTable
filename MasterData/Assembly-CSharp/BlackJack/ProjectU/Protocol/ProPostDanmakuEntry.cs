using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPostDanmakuEntry : IMessage<ProPostDanmakuEntry>, IMessage, IEquatable<ProPostDanmakuEntry>, IDeepCloneable<ProPostDanmakuEntry>
{
	private static readonly MessageParser<ProPostDanmakuEntry> _parser = new MessageParser<ProPostDanmakuEntry>(() => new ProPostDanmakuEntry());

	private UnknownFieldSet _unknownFields;

	public const int TurnFieldNumber = 1;

	private int Turn_;

	public const int ContentFieldNumber = 2;

	private string Content_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProPostDanmakuEntry> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(134);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Turn
	{
		get
		{
			return Turn_;
		}
		set
		{
			Turn_ = value;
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
	public ProPostDanmakuEntry()
	{
	}

	[DebuggerNonUserCode]
	public ProPostDanmakuEntry(ProPostDanmakuEntry p1)
		: this()
	{
		Turn_ = p1.Turn_;
		Content_ = p1.Content_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPostDanmakuEntry Clone()
	{
		return new ProPostDanmakuEntry(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPostDanmakuEntry);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPostDanmakuEntry p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Turn != p1.Turn)
		{
			return false;
		}
		if (Content != p1.Content)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Turn != 0)
		{
			num ^= Turn.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Turn != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Turn);
		}
		if (Content.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Content);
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
		if (Turn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Turn);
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
	public void MergeFrom(ProPostDanmakuEntry p1)
	{
		if (p1 != null)
		{
			if (p1.Turn != 0)
			{
				Turn = p1.Turn;
			}
			if (p1.Content.Length != 0)
			{
				Content = p1.Content;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				Turn = p1.ReadInt32();
				break;
			case 18u:
				Content = p1.ReadString();
				break;
			}
		}
	}
}
