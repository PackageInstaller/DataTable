using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildRandomListReq : IMessage<GuildRandomListReq>, IMessage, IEquatable<GuildRandomListReq>, IDeepCloneable<GuildRandomListReq>
{
	private static readonly MessageParser<GuildRandomListReq> _parser = new MessageParser<GuildRandomListReq>(() => new GuildRandomListReq());

	private UnknownFieldSet _unknownFields;

	public const int PageFieldNumber = 1;

	private int Page_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildRandomListReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Page
	{
		get
		{
			return Page_;
		}
		set
		{
			Page_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildRandomListReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildRandomListReq(GuildRandomListReq p1)
		: this()
	{
		Page_ = p1.Page_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildRandomListReq Clone()
	{
		return new GuildRandomListReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildRandomListReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildRandomListReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Page != p1.Page)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Page != 0)
		{
			num ^= Page.GetHashCode();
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
		if (Page != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Page);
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
		if (Page != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Page);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildRandomListReq p1)
	{
		if (p1 != null)
		{
			if (p1.Page != 0)
			{
				Page = p1.Page;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Page = p1.ReadInt32();
			}
		}
	}
}
