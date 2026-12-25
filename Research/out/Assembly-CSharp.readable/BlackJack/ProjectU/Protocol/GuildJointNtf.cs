using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildJointNtf : IMessage<GuildJointNtf>, IMessage, IEquatable<GuildJointNtf>, IDeepCloneable<GuildJointNtf>
{
	private static readonly MessageParser<GuildJointNtf> _parser = new MessageParser<GuildJointNtf>(() => new GuildJointNtf());

	private UnknownFieldSet _unknownFields;

	public const int GuildFieldNumber = 1;

	private ProGuildInfo Guild_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildJointNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildInfo Guild
	{
		get
		{
			return Guild_;
		}
		set
		{
			Guild_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildJointNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildJointNtf(GuildJointNtf p1)
		: this()
	{
		Guild_ = ((p1.Guild_ != null) ? p1.Guild_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildJointNtf Clone()
	{
		return new GuildJointNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildJointNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildJointNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Guild, p1.Guild))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Guild_ != null)
		{
			num ^= Guild.GetHashCode();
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
		if (Guild_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Guild);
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
		if (Guild_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Guild);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildJointNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Guild_ != null)
		{
			if (Guild_ == null)
			{
				Guild_ = new ProGuildInfo();
			}
			Guild.MergeFrom(p1.Guild);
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
			if (Guild_ == null)
			{
				Guild_ = new ProGuildInfo();
			}
			p1.ReadMessage(Guild_);
		}
	}
}
