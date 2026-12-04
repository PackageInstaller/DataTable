using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserBaseSimpleShow : IMessage<UserBaseSimpleShow>, IMessage, IEquatable<UserBaseSimpleShow>, IDeepCloneable<UserBaseSimpleShow>
{
	private static readonly MessageParser<UserBaseSimpleShow> _parser = new MessageParser<UserBaseSimpleShow>(() => new UserBaseSimpleShow());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int HeadFieldNumber = 2;

	private UserHead head_;

	public const int UserNameFieldNumber = 3;

	private string userName_ = "";

	public const int LevelFieldNumber = 4;

	private int level_;

	public const int ShowUserParamsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_showUserParams_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> showUserParams_ = new RepeatedField<int>();

	public const int SignatureFieldNumber = 7;

	private string signature_ = "";

	public const int DanFieldNumber = 8;

	private int dan_;

	[DebuggerNonUserCode]
	public static MessageParser<UserBaseSimpleShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowUserParams => showUserParams_;

	[DebuggerNonUserCode]
	public string Signature
	{
		get
		{
			return signature_;
		}
		set
		{
			signature_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Dan
	{
		get
		{
			return dan_;
		}
		set
		{
			dan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserBaseSimpleShow()
	{
	}

	[DebuggerNonUserCode]
	public UserBaseSimpleShow(UserBaseSimpleShow other)
		: this()
	{
		userId_ = other.userId_;
		head_ = ((other.head_ != null) ? other.head_.Clone() : null);
		userName_ = other.userName_;
		level_ = other.level_;
		showUserParams_ = other.showUserParams_.Clone();
		signature_ = other.signature_;
		dan_ = other.dan_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBaseSimpleShow Clone()
	{
		return new UserBaseSimpleShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBaseSimpleShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBaseSimpleShow other)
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
		if (!object.Equals(Head, other.Head))
		{
			return false;
		}
		if (UserName != other.UserName)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!showUserParams_.Equals(other.showUserParams_))
		{
			return false;
		}
		if (Signature != other.Signature)
		{
			return false;
		}
		if (Dan != other.Dan)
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
		if (head_ != null)
		{
			num ^= Head.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= showUserParams_.GetHashCode();
		if (Signature.Length != 0)
		{
			num ^= Signature.GetHashCode();
		}
		if (Dan != 0)
		{
			num ^= Dan.GetHashCode();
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
		if (head_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(Head);
		}
		if (UserName.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(UserName);
		}
		if (Level != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Level);
		}
		showUserParams_.WriteTo(output, _repeated_showUserParams_codec);
		if (Signature.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(Signature);
		}
		if (Dan != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(Dan);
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
		if (head_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Head);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += showUserParams_.CalculateSize(_repeated_showUserParams_codec);
		if (Signature.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Signature);
		}
		if (Dan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBaseSimpleShow other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
		}
		if (other.head_ != null)
		{
			if (head_ == null)
			{
				Head = new UserHead();
			}
			Head.MergeFrom(other.Head);
		}
		if (other.UserName.Length != 0)
		{
			UserName = other.UserName;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		showUserParams_.Add(other.showUserParams_);
		if (other.Signature.Length != 0)
		{
			Signature = other.Signature;
		}
		if (other.Dan != 0)
		{
			Dan = other.Dan;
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
				if (head_ == null)
				{
					Head = new UserHead();
				}
				input.ReadMessage(Head);
				break;
			case 26u:
				UserName = input.ReadString();
				break;
			case 32u:
				Level = input.ReadInt32();
				break;
			case 48u:
			case 50u:
				showUserParams_.AddEntriesFrom(input, _repeated_showUserParams_codec);
				break;
			case 58u:
				Signature = input.ReadString();
				break;
			case 64u:
				Dan = input.ReadInt32();
				break;
			}
		}
	}
}
