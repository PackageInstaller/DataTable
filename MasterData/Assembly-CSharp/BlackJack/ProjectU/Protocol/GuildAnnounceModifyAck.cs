using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildAnnounceModifyAck : IMessage<GuildAnnounceModifyAck>, IMessage, IEquatable<GuildAnnounceModifyAck>, IDeepCloneable<GuildAnnounceModifyAck>
{
	private static readonly MessageParser<GuildAnnounceModifyAck> _parser = new MessageParser<GuildAnnounceModifyAck>(() => new GuildAnnounceModifyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AnnounceFieldNumber = 2;

	private string Announce_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GuildAnnounceModifyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public GuildAnnounceModifyAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildAnnounceModifyAck(GuildAnnounceModifyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Announce_ = p1.Announce_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAnnounceModifyAck Clone()
	{
		return new GuildAnnounceModifyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildAnnounceModifyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAnnounceModifyAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Announce.Length != 0)
		{
			p1.WriteRawTag(18);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(GuildAnnounceModifyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				Announce = p1.ReadString();
				break;
			}
		}
	}
}
