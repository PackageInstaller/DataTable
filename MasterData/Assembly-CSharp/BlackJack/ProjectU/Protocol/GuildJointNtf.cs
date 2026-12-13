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
	public GuildJointNtf(GuildJointNtf _1)
		: this()
	{
		Guild_ = ((_1.Guild_ != null) ? _1.Guild_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildJointNtf Clone()
	{
		return new GuildJointNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildJointNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildJointNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Guild, _1.Guild))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Guild_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Guild);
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
	public void MergeFrom(GuildJointNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Guild_ != null)
		{
			if (Guild_ == null)
			{
				Guild_ = new ProGuildInfo();
			}
			Guild.MergeFrom(_1.Guild);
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
			if (Guild_ == null)
			{
				Guild_ = new ProGuildInfo();
			}
			_1.ReadMessage(Guild_);
		}
	}
}
