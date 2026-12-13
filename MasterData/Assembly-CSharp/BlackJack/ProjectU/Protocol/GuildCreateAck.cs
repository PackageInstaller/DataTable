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
	public GuildCreateAck(GuildCreateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GuildInfo_ = ((_1.GuildInfo_ != null) ? _1.GuildInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildCreateAck Clone()
	{
		return new GuildCreateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildCreateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildCreateAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!object.Equals(GuildInfo, _1.GuildInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (GuildInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GuildInfo);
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
	public void MergeFrom(GuildCreateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.GuildInfo_ != null)
		{
			if (GuildInfo_ == null)
			{
				GuildInfo_ = new ProGuildInfo();
			}
			GuildInfo.MergeFrom(_1.GuildInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (GuildInfo_ == null)
				{
					GuildInfo_ = new ProGuildInfo();
				}
				_1.ReadMessage(GuildInfo_);
				break;
			}
		}
	}
}
