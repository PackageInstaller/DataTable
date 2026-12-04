using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserMail : IMessage<UserMail>, IMessage, IEquatable<UserMail>, IDeepCloneable<UserMail>
{
	private static readonly MessageParser<UserMail> _parser = new MessageParser<UserMail>(() => new UserMail());

	private UnknownFieldSet _unknownFields;

	public const int GlobalMailLastSyncFieldNumber = 1;

	private long globalMailLastSync_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<MailTotalInfo> _repeated_infos_codec = FieldCodec.ForMessage(18u, MailTotalInfo.Parser);

	private readonly RepeatedField<MailTotalInfo> infos_ = new RepeatedField<MailTotalInfo>();

	public const int GlobalDelMailLastSyncFieldNumber = 4;

	private long globalDelMailLastSync_;

	[DebuggerNonUserCode]
	public static MessageParser<UserMail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long GlobalMailLastSync
	{
		get
		{
			return globalMailLastSync_;
		}
		set
		{
			globalMailLastSync_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MailTotalInfo> Infos => infos_;

	[DebuggerNonUserCode]
	public long GlobalDelMailLastSync
	{
		get
		{
			return globalDelMailLastSync_;
		}
		set
		{
			globalDelMailLastSync_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMail()
	{
	}

	[DebuggerNonUserCode]
	public UserMail(UserMail other)
		: this()
	{
		globalMailLastSync_ = other.globalMailLastSync_;
		infos_ = other.infos_.Clone();
		globalDelMailLastSync_ = other.globalDelMailLastSync_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserMail Clone()
	{
		return new UserMail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserMail);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserMail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GlobalMailLastSync != other.GlobalMailLastSync)
		{
			return false;
		}
		if (!infos_.Equals(other.infos_))
		{
			return false;
		}
		if (GlobalDelMailLastSync != other.GlobalDelMailLastSync)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GlobalMailLastSync != 0L)
		{
			num ^= GlobalMailLastSync.GetHashCode();
		}
		num ^= infos_.GetHashCode();
		if (GlobalDelMailLastSync != 0L)
		{
			num ^= GlobalDelMailLastSync.GetHashCode();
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
		if (GlobalMailLastSync != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(GlobalMailLastSync);
		}
		infos_.WriteTo(output, _repeated_infos_codec);
		if (GlobalDelMailLastSync != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(GlobalDelMailLastSync);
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
		if (GlobalMailLastSync != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GlobalMailLastSync);
		}
		num += infos_.CalculateSize(_repeated_infos_codec);
		if (GlobalDelMailLastSync != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GlobalDelMailLastSync);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserMail other)
	{
		if (other != null)
		{
			if (other.GlobalMailLastSync != 0L)
			{
				GlobalMailLastSync = other.GlobalMailLastSync;
			}
			infos_.Add(other.infos_);
			if (other.GlobalDelMailLastSync != 0L)
			{
				GlobalDelMailLastSync = other.GlobalDelMailLastSync;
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
				GlobalMailLastSync = input.ReadInt64();
				break;
			case 18u:
				infos_.AddEntriesFrom(input, _repeated_infos_codec);
				break;
			case 32u:
				GlobalDelMailLastSync = input.ReadInt64();
				break;
			}
		}
	}
}
