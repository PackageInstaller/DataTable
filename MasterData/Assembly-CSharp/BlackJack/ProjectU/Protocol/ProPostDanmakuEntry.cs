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
	public ProPostDanmakuEntry(ProPostDanmakuEntry _1)
		: this()
	{
		Turn_ = _1.Turn_;
		Content_ = _1.Content_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPostDanmakuEntry Clone()
	{
		return new ProPostDanmakuEntry(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPostDanmakuEntry);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPostDanmakuEntry _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Turn != _1.Turn)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Turn != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Turn);
		}
		if (Content.Length != 0)
		{
			_1.WriteRawTag(18);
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
	public void MergeFrom(ProPostDanmakuEntry _1)
	{
		if (_1 != null)
		{
			if (_1.Turn != 0)
			{
				Turn = _1.Turn;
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
				Turn = _1.ReadInt32();
				break;
			case 18u:
				Content = _1.ReadString();
				break;
			}
		}
	}
}
