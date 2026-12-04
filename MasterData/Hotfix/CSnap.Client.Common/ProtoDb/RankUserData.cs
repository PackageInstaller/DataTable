using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class RankUserData : IMessage<RankUserData>, IMessage, IEquatable<RankUserData>, IDeepCloneable<RankUserData>
{
	private static readonly MessageParser<RankUserData> _parser = new MessageParser<RankUserData>(() => new RankUserData());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int UserNameFieldNumber = 2;

	private string userName_ = "";

	public const int HeadFieldNumber = 3;

	private UserHead head_;

	[DebuggerNonUserCode]
	public static MessageParser<RankUserData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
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
	public string UserName
	{
		get
		{
			return userName_;
		}
		set
		{
			userName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public UserHead Head
	{
		get
		{
			return head_;
		}
		set
		{
			head_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankUserData()
	{
	}

	[DebuggerNonUserCode]
	public RankUserData(RankUserData other)
		: this()
	{
		userId_ = other.userId_;
		userName_ = other.userName_;
		head_ = ((other.head_ != null) ? other.head_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RankUserData Clone()
	{
		return new RankUserData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RankUserData);
	}

	[DebuggerNonUserCode]
	public bool Equals(RankUserData other)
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
		if (UserName != other.UserName)
		{
			return false;
		}
		if (!object.Equals(Head, other.Head))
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
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (head_ != null)
		{
			num ^= Head.GetHashCode();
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
			output.WriteUInt32(UserId);
		}
		if (UserName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(UserName);
		}
		if (head_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Head);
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
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (head_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Head);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RankUserData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
		}
		if (other.UserName.Length != 0)
		{
			UserName = other.UserName;
		}
		if (other.head_ != null)
		{
			if (head_ == null)
			{
				Head = new UserHead();
			}
			Head.MergeFrom(other.Head);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				UserId = input.ReadUInt32();
				break;
			case 18u:
				UserName = input.ReadString();
				break;
			case 26u:
				if (head_ == null)
				{
					Head = new UserHead();
				}
				input.ReadMessage(Head);
				break;
			}
		}
	}
}
