using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V;

public sealed class RelinkPlayerReq : IMessage<RelinkPlayerReq>, IMessage, IEquatable<RelinkPlayerReq>, IDeepCloneable<RelinkPlayerReq>
{
	private static readonly MessageParser<RelinkPlayerReq> _parser = new MessageParser<RelinkPlayerReq>(() => new RelinkPlayerReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private int userId_;

	public const int SessionFieldNumber = 2;

	private string session_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<RelinkPlayerReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BProtoReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Session
	{
		get
		{
			return session_;
		}
		set
		{
			session_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RelinkPlayerReq()
	{
	}

	[DebuggerNonUserCode]
	public RelinkPlayerReq(RelinkPlayerReq other)
		: this()
	{
		userId_ = other.userId_;
		session_ = other.session_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelinkPlayerReq Clone()
	{
		return new RelinkPlayerReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RelinkPlayerReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelinkPlayerReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (Session != other.Session)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Session.Length != 0)
		{
			num ^= Session.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(UserId);
		}
		if (Session.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Session);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserId);
		}
		if (Session.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Session);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RelinkPlayerReq other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.Session.Length != 0)
			{
				Session = other.Session;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				UserId = input.ReadInt32();
				break;
			case 18u:
				Session = input.ReadString();
				break;
			}
		}
	}
}
