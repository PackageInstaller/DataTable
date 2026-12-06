using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BProto.V;

public sealed class SC_LOGIN : IMessage<SC_LOGIN>, IMessage, IEquatable<SC_LOGIN>, IDeepCloneable<SC_LOGIN>
{
	private static readonly MessageParser<SC_LOGIN> _parser = new MessageParser<SC_LOGIN>(() => new SC_LOGIN());

	private UnknownFieldSet _unknownFields;

	public const int RetFieldNumber = 1;

	private int ret_;

	public const int MsgFieldNumber = 2;

	private string msg_ = "";

	public const int VersionsFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_versions_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> versions_ = new RepeatedField<string>();

	public const int BundleVersionsFieldNumber = 4;

	private string bundleVersions_ = "";

	public const int SessionFieldNumber = 5;

	private string session_ = "";

	public const int UserIdFieldNumber = 6;

	private int userId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_LOGIN> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BProtoReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Ret
	{
		get
		{
			return ret_;
		}
		set
		{
			ret_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Msg
	{
		get
		{
			return msg_;
		}
		set
		{
			msg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> Versions => versions_;

	[DebuggerNonUserCode]
	public string BundleVersions
	{
		get
		{
			return bundleVersions_;
		}
		set
		{
			bundleVersions_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public SC_LOGIN()
	{
	}

	[DebuggerNonUserCode]
	public SC_LOGIN(SC_LOGIN other)
		: this()
	{
		ret_ = other.ret_;
		msg_ = other.msg_;
		versions_ = other.versions_.Clone();
		bundleVersions_ = other.bundleVersions_;
		session_ = other.session_;
		userId_ = other.userId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LOGIN Clone()
	{
		return new SC_LOGIN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LOGIN);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LOGIN other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Ret != other.Ret)
		{
			return false;
		}
		if (Msg != other.Msg)
		{
			return false;
		}
		if (!versions_.Equals(other.versions_))
		{
			return false;
		}
		if (BundleVersions != other.BundleVersions)
		{
			return false;
		}
		if (Session != other.Session)
		{
			return false;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Ret != 0)
		{
			num ^= Ret.GetHashCode();
		}
		if (Msg.Length != 0)
		{
			num ^= Msg.GetHashCode();
		}
		num ^= versions_.GetHashCode();
		if (BundleVersions.Length != 0)
		{
			num ^= BundleVersions.GetHashCode();
		}
		if (Session.Length != 0)
		{
			num ^= Session.GetHashCode();
		}
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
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
		if (Ret != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Ret);
		}
		if (Msg.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Msg);
		}
		versions_.WriteTo(output, _repeated_versions_codec);
		if (BundleVersions.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(BundleVersions);
		}
		if (Session.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(Session);
		}
		if (UserId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(UserId);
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
		if (Ret != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ret);
		}
		if (Msg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Msg);
		}
		num += versions_.CalculateSize(_repeated_versions_codec);
		if (BundleVersions.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BundleVersions);
		}
		if (Session.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Session);
		}
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_LOGIN other)
	{
		if (other != null)
		{
			if (other.Ret != 0)
			{
				Ret = other.Ret;
			}
			if (other.Msg.Length != 0)
			{
				Msg = other.Msg;
			}
			versions_.Add(other.versions_);
			if (other.BundleVersions.Length != 0)
			{
				BundleVersions = other.BundleVersions;
			}
			if (other.Session.Length != 0)
			{
				Session = other.Session;
			}
			if (other.UserId != 0)
			{
				UserId = other.UserId;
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
				Ret = input.ReadInt32();
				break;
			case 18u:
				Msg = input.ReadString();
				break;
			case 26u:
				versions_.AddEntriesFrom(input, _repeated_versions_codec);
				break;
			case 34u:
				BundleVersions = input.ReadString();
				break;
			case 42u:
				Session = input.ReadString();
				break;
			case 48u:
				UserId = input.ReadInt32();
				break;
			}
		}
	}
}
