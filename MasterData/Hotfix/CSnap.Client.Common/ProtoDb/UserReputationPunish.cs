using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserReputationPunish : IMessage<UserReputationPunish>, IMessage, IEquatable<UserReputationPunish>, IDeepCloneable<UserReputationPunish>
{
	private static readonly MessageParser<UserReputationPunish> _parser = new MessageParser<UserReputationPunish>(() => new UserReputationPunish());

	private UnknownFieldSet _unknownFields;

	public const int BaseFieldNumber = 1;

	private ReputationBase base_;

	[DebuggerNonUserCode]
	public static MessageParser<UserReputationPunish> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ReputationBase Base
	{
		get
		{
			return base_;
		}
		set
		{
			base_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserReputationPunish()
	{
	}

	[DebuggerNonUserCode]
	public UserReputationPunish(UserReputationPunish other)
		: this()
	{
		base_ = ((other.base_ != null) ? other.base_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserReputationPunish Clone()
	{
		return new UserReputationPunish(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserReputationPunish);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserReputationPunish other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Base, other.Base))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (base_ != null)
		{
			num ^= Base.GetHashCode();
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
		if (base_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Base);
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
		if (base_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Base);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserReputationPunish other)
	{
		if (other == null)
		{
			return;
		}
		if (other.base_ != null)
		{
			if (base_ == null)
			{
				Base = new ReputationBase();
			}
			Base.MergeFrom(other.Base);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (base_ == null)
			{
				Base = new ReputationBase();
			}
			input.ReadMessage(Base);
		}
	}
}
