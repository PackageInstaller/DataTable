using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserBaseData : IMessage<UserBaseData>, IMessage, IEquatable<UserBaseData>, IDeepCloneable<UserBaseData>
{
	private static readonly MessageParser<UserBaseData> _parser = new MessageParser<UserBaseData>(() => new UserBaseData());

	private UnknownFieldSet _unknownFields;

	public const int HeadFieldNumber = 1;

	private UserHead head_;

	public const int StatDataFieldNumber = 2;

	private UserStatisticData statData_;

	public const int SignatureFieldNumber = 3;

	private string signature_ = "";

	public const int GuestFieldNumber = 4;

	private bool guest_;

	public const int BanTimeFieldNumber = 13;

	private long banTime_;

	public const int SkinShowDataFieldNumber = 14;

	private static readonly FieldCodec<UserSkinShowData> _repeated_skinShowData_codec = FieldCodec.ForMessage(114u, UserSkinShowData.Parser);

	private readonly RepeatedField<UserSkinShowData> skinShowData_ = new RepeatedField<UserSkinShowData>();

	[DebuggerNonUserCode]
	public static MessageParser<UserBaseData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public UserStatisticData StatData
	{
		get
		{
			return statData_;
		}
		set
		{
			statData_ = value;
		}
	}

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
	public bool Guest
	{
		get
		{
			return guest_;
		}
		set
		{
			guest_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long BanTime
	{
		get
		{
			return banTime_;
		}
		set
		{
			banTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserSkinShowData> SkinShowData => skinShowData_;

	[DebuggerNonUserCode]
	public UserBaseData()
	{
	}

	[DebuggerNonUserCode]
	public UserBaseData(UserBaseData other)
		: this()
	{
		head_ = ((other.head_ != null) ? other.head_.Clone() : null);
		statData_ = ((other.statData_ != null) ? other.statData_.Clone() : null);
		signature_ = other.signature_;
		guest_ = other.guest_;
		banTime_ = other.banTime_;
		skinShowData_ = other.skinShowData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBaseData Clone()
	{
		return new UserBaseData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBaseData);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBaseData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Head, other.Head))
		{
			return false;
		}
		if (!object.Equals(StatData, other.StatData))
		{
			return false;
		}
		if (Signature != other.Signature)
		{
			return false;
		}
		if (Guest != other.Guest)
		{
			return false;
		}
		if (BanTime != other.BanTime)
		{
			return false;
		}
		if (!skinShowData_.Equals(other.skinShowData_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (head_ != null)
		{
			num ^= Head.GetHashCode();
		}
		if (statData_ != null)
		{
			num ^= StatData.GetHashCode();
		}
		if (Signature.Length != 0)
		{
			num ^= Signature.GetHashCode();
		}
		if (Guest)
		{
			num ^= Guest.GetHashCode();
		}
		if (BanTime != 0L)
		{
			num ^= BanTime.GetHashCode();
		}
		num ^= skinShowData_.GetHashCode();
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
		if (head_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Head);
		}
		if (statData_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(StatData);
		}
		if (Signature.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Signature);
		}
		if (Guest)
		{
			output.WriteRawTag(32);
			output.WriteBool(Guest);
		}
		if (BanTime != 0L)
		{
			output.WriteRawTag(104);
			output.WriteInt64(BanTime);
		}
		skinShowData_.WriteTo(output, _repeated_skinShowData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (head_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Head);
		}
		if (statData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatData);
		}
		if (Signature.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Signature);
		}
		if (Guest)
		{
			num += 2;
		}
		if (BanTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BanTime);
		}
		num += skinShowData_.CalculateSize(_repeated_skinShowData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBaseData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.head_ != null)
		{
			if (head_ == null)
			{
				Head = new UserHead();
			}
			Head.MergeFrom(other.Head);
		}
		if (other.statData_ != null)
		{
			if (statData_ == null)
			{
				StatData = new UserStatisticData();
			}
			StatData.MergeFrom(other.StatData);
		}
		if (other.Signature.Length != 0)
		{
			Signature = other.Signature;
		}
		if (other.Guest)
		{
			Guest = other.Guest;
		}
		if (other.BanTime != 0L)
		{
			BanTime = other.BanTime;
		}
		skinShowData_.Add(other.skinShowData_);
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
			case 10u:
				if (head_ == null)
				{
					Head = new UserHead();
				}
				input.ReadMessage(Head);
				break;
			case 18u:
				if (statData_ == null)
				{
					StatData = new UserStatisticData();
				}
				input.ReadMessage(StatData);
				break;
			case 26u:
				Signature = input.ReadString();
				break;
			case 32u:
				Guest = input.ReadBool();
				break;
			case 104u:
				BanTime = input.ReadInt64();
				break;
			case 114u:
				skinShowData_.AddEntriesFrom(input, _repeated_skinShowData_codec);
				break;
			}
		}
	}
}
