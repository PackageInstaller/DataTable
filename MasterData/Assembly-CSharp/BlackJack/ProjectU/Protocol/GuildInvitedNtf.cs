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
	public GuildInvitedNtf(GuildInvitedNtf _1)
		: this()
	{
		Info_ = ((_1.Info_ != null) ? _1.Info_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildInvitedNtf Clone()
	{
		return new GuildInvitedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildInvitedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildInvitedNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Info, _1.Info))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Info_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Info);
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
	public void MergeFrom(GuildInvitedNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Info_ != null)
		{
			if (Info_ == null)
			{
				Info_ = new ProGuildInviteInfo();
			}
			Info.MergeFrom(_1.Info);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				continue;
			}
			if (Info_ == null)
			{
				Info_ = new ProGuildInviteInfo();
			}
			_1.ReadMessage(Info_);
		}
	}
}
