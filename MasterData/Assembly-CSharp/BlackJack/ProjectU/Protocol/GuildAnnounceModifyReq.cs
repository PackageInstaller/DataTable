using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildAnnounceModifyReq : IMessage<GuildAnnounceModifyReq>, IMessage, IEquatable<GuildAnnounceModifyReq>, IDeepCloneable<GuildAnnounceModifyReq>
{
	private static readonly MessageParser<GuildAnnounceModifyReq> _parser = new MessageParser<GuildAnnounceModifyReq>(() => new GuildAnnounceModifyReq());

	private UnknownFieldSet _unknownFields;

	public const int AnnounceFieldNumber = 1;

	private string Announce_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GuildAnnounceModifyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Announce
	{
		get
		{
			return Announce_;
		}
		set
		{
			Announce_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GuildAnnounceModifyReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildAnnounceModifyReq(GuildAnnounceModifyReq p1)
		: this()
	{
		Announce_ = p1.Announce_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAnnounceModifyReq Clone()
	{
		return new GuildAnnounceModifyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildAnnounceModifyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAnnounceModifyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Announce != p1.Announce)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Announce.Length != 0)
		{
			num ^= Announce.GetHashCode();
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
		if (Announce.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Announce);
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
		if (Announce.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Announce);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildAnnounceModifyReq p1)
	{
		if (p1 != null)
		{
			if (p1.Announce.Length != 0)
			{
				Announce = p1.Announce;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Announce = p1.ReadString();
			}
		}
	}
}
