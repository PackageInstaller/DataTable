using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildKickOutAck : IMessage<GuildKickOutAck>, IMessage, IEquatable<GuildKickOutAck>, IDeepCloneable<GuildKickOutAck>
{
	private static readonly MessageParser<GuildKickOutAck> _parser = new MessageParser<GuildKickOutAck>(() => new GuildKickOutAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TargetUserIdFieldNumber = 2;

	private string TargetUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GuildKickOutAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(60);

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
	public string TargetUserId
	{
		get
		{
			return TargetUserId_;
		}
		set
		{
			TargetUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GuildKickOutAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildKickOutAck(GuildKickOutAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TargetUserId_ = _1.TargetUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildKickOutAck Clone()
	{
		return new GuildKickOutAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildKickOutAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildKickOutAck _1)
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
		if (TargetUserId != _1.TargetUserId)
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
		if (TargetUserId.Length != 0)
		{
			num ^= TargetUserId.GetHashCode();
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
		if (TargetUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(TargetUserId);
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
		if (TargetUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildKickOutAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.TargetUserId.Length != 0)
			{
				TargetUserId = _1.TargetUserId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				TargetUserId = _1.ReadString();
				break;
			}
		}
	}
}
