using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildNewRedPointNtf : IMessage<GuildNewRedPointNtf>, IMessage, IEquatable<GuildNewRedPointNtf>, IDeepCloneable<GuildNewRedPointNtf>
{
	private static readonly MessageParser<GuildNewRedPointNtf> _parser = new MessageParser<GuildNewRedPointNtf>(() => new GuildNewRedPointNtf());

	private UnknownFieldSet _unknownFields;

	public const int RedPointInfoFieldNumber = 2;

	private ProGuildRedPointInfo RedPointInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildNewRedPointNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(87);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildRedPointInfo RedPointInfo
	{
		get
		{
			return RedPointInfo_;
		}
		set
		{
			RedPointInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildNewRedPointNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildNewRedPointNtf(GuildNewRedPointNtf _1)
		: this()
	{
		RedPointInfo_ = ((_1.RedPointInfo_ != null) ? _1.RedPointInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildNewRedPointNtf Clone()
	{
		return new GuildNewRedPointNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildNewRedPointNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildNewRedPointNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(RedPointInfo, _1.RedPointInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RedPointInfo_ != null)
		{
			num ^= RedPointInfo.GetHashCode();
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
		if (RedPointInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(RedPointInfo);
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
		if (RedPointInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RedPointInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildNewRedPointNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.RedPointInfo_ != null)
		{
			if (RedPointInfo_ == null)
			{
				RedPointInfo_ = new ProGuildRedPointInfo();
			}
			RedPointInfo.MergeFrom(_1.RedPointInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (RedPointInfo_ == null)
			{
				RedPointInfo_ = new ProGuildRedPointInfo();
			}
			_1.ReadMessage(RedPointInfo_);
		}
	}
}
