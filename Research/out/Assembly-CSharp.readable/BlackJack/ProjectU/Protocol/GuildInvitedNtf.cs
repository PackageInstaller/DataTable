using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildInvitedNtf : IMessage<GuildInvitedNtf>, IMessage, IEquatable<GuildInvitedNtf>, IDeepCloneable<GuildInvitedNtf>
{
	private static readonly MessageParser<GuildInvitedNtf> _parser = new MessageParser<GuildInvitedNtf>(() => new GuildInvitedNtf());

	private UnknownFieldSet _unknownFields;

	public const int InfoFieldNumber = 1;

	private ProGuildInviteInfo Info_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildInvitedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(95);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildInviteInfo Info
	{
		get
		{
			return Info_;
		}
		set
		{
			Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildInvitedNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildInvitedNtf(GuildInvitedNtf p1)
		: this()
	{
		Info_ = ((p1.Info_ != null) ? p1.Info_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildInvitedNtf Clone()
	{
		return new GuildInvitedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildInvitedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildInvitedNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Info, p1.Info))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Info_ != null)
		{
			num ^= Info.GetHashCode();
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
		if (Info_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Info);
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
		if (Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Info);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildInvitedNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProGuildInviteInfo();
			}
			Info.MergeFrom(p1.Info);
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
			if (Info_ == null)
			{
				Info_ = new ProGuildInviteInfo();
			}
			p1.ReadMessage(Info_);
		}
	}
}
