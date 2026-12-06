using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V;

public sealed class RelinkPlayerRep : IMessage<RelinkPlayerRep>, IMessage, IEquatable<RelinkPlayerRep>, IDeepCloneable<RelinkPlayerRep>
{
	private static readonly MessageParser<RelinkPlayerRep> _parser = new MessageParser<RelinkPlayerRep>(() => new RelinkPlayerRep());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int result_;

	public const int UserIdFieldNumber = 2;

	private int userId_;

	public const int SessionFieldNumber = 3;

	private string session_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<RelinkPlayerRep> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BProtoReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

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
	public RelinkPlayerRep()
	{
	}

	[DebuggerNonUserCode]
	public RelinkPlayerRep(RelinkPlayerRep other)
		: this()
	{
		result_ = other.result_;
		userId_ = other.userId_;
		session_ = other.session_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelinkPlayerRep Clone()
	{
		return new RelinkPlayerRep(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RelinkPlayerRep);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelinkPlayerRep other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Result != other.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Result);
		}
		if (UserId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(UserId);
		}
		if (Session.Length != 0)
		{
			output.WriteRawTag(26);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(RelinkPlayerRep other)
	{
		if (other != null)
		{
			if (other.Result != 0)
			{
				Result = other.Result;
			}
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
				Result = input.ReadInt32();
				break;
			case 16u:
				UserId = input.ReadInt32();
				break;
			case 26u:
				Session = input.ReadString();
				break;
			}
		}
	}
}
