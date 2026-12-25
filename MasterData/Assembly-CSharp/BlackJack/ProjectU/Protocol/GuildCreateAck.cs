using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildCreateAck : IMessage<GuildCreateAck>, IMessage, IEquatable<GuildCreateAck>, IDeepCloneable<GuildCreateAck>
{
	private static readonly MessageParser<GuildCreateAck> _parser = new MessageParser<GuildCreateAck>(() => new GuildCreateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GuildInfoFieldNumber = 2;

	private ProGuildInfo GuildInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildCreateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(30);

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
	public ProGuildInfo GuildInfo
	{
		get
		{
			return GuildInfo_;
		}
		set
		{
			GuildInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildCreateAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildCreateAck(GuildCreateAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GuildInfo_ = ((p1.GuildInfo_ != null) ? p1.GuildInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildCreateAck Clone()
	{
		return new GuildCreateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildCreateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildCreateAck p1)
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
		if (!object.Equals(GuildInfo, p1.GuildInfo))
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
		if (GuildInfo_ != null)
		{
			num ^= GuildInfo.GetHashCode();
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
		if (GuildInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(GuildInfo);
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
		if (GuildInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildCreateAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.GuildInfo_ != null)
		{
			if (GuildInfo_ == null)
			{
				GuildInfo_ = new ProGuildInfo();
			}
			GuildInfo.MergeFrom(p1.GuildInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (GuildInfo_ == null)
				{
					GuildInfo_ = new ProGuildInfo();
				}
				p1.ReadMessage(GuildInfo_);
				break;
			}
		}
	}
}
