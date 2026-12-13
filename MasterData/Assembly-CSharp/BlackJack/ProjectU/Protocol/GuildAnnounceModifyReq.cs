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
	public GuildAnnounceModifyReq(GuildAnnounceModifyReq _1)
		: this()
	{
		Announce_ = _1.Announce_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildAnnounceModifyReq Clone()
	{
		return new GuildAnnounceModifyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildAnnounceModifyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildAnnounceModifyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Announce != _1.Announce)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Announce.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Announce);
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
	public void MergeFrom(GuildAnnounceModifyReq _1)
	{
		if (_1 != null)
		{
			if (_1.Announce.Length != 0)
			{
				Announce = _1.Announce;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Announce = _1.ReadString();
			}
		}
	}
}
