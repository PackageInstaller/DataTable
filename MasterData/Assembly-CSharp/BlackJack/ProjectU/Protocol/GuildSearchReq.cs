using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildSearchReq : IMessage<GuildSearchReq>, IMessage, IEquatable<GuildSearchReq>, IDeepCloneable<GuildSearchReq>
{
	private static readonly MessageParser<GuildSearchReq> _parser = new MessageParser<GuildSearchReq>(() => new GuildSearchReq());

	private UnknownFieldSet _unknownFields;

	public const int SearchTextFieldNumber = 1;

	private string SearchText_ = "";

	public const int SearchModeFieldNumber = 2;

	private int SearchMode_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildSearchReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string SearchText
	{
		get
		{
			return SearchText_;
		}
		set
		{
			SearchText_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SearchMode
	{
		get
		{
			return SearchMode_;
		}
		set
		{
			SearchMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildSearchReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildSearchReq(GuildSearchReq p1)
		: this()
	{
		SearchText_ = p1.SearchText_;
		SearchMode_ = p1.SearchMode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildSearchReq Clone()
	{
		return new GuildSearchReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildSearchReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildSearchReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SearchText != p1.SearchText)
		{
			return false;
		}
		if (SearchMode != p1.SearchMode)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SearchText.Length != 0)
		{
			num ^= SearchText.GetHashCode();
		}
		if (SearchMode != 0)
		{
			num ^= SearchMode.GetHashCode();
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
		if (SearchText.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(SearchText);
		}
		if (SearchMode != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SearchMode);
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
		if (SearchText.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SearchText);
		}
		if (SearchMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SearchMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildSearchReq p1)
	{
		if (p1 != null)
		{
			if (p1.SearchText.Length != 0)
			{
				SearchText = p1.SearchText;
			}
			if (p1.SearchMode != 0)
			{
				SearchMode = p1.SearchMode;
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
			case 10u:
				SearchText = p1.ReadString();
				break;
			case 16u:
				SearchMode = p1.ReadInt32();
				break;
			}
		}
	}
}
