using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_InviteCodeNotify : IMessage<SC_InviteCodeNotify>, IMessage, IEquatable<SC_InviteCodeNotify>, IDeepCloneable<SC_InviteCodeNotify>
{
	private static readonly MessageParser<SC_InviteCodeNotify> _parser = new MessageParser<SC_InviteCodeNotify>(() => new SC_InviteCodeNotify());

	private UnknownFieldSet _unknownFields;

	public const int InviteCodeFieldNumber = 1;

	private string inviteCode_ = "";

	public const int BoundInviteCodeFieldNumber = 2;

	private string boundInviteCode_ = "";

	public const int InviteesFieldNumber = 3;

	private static readonly FieldCodec<BinderInfo> _repeated_invitees_codec = FieldCodec.ForMessage(26u, BinderInfo.Parser);

	private readonly RepeatedField<BinderInfo> invitees_ = new RepeatedField<BinderInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_InviteCodeNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivitySocialFissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string InviteCode
	{
		get
		{
			return inviteCode_;
		}
		set
		{
			inviteCode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BoundInviteCode
	{
		get
		{
			return boundInviteCode_;
		}
		set
		{
			boundInviteCode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BinderInfo> Invitees => invitees_;

	[DebuggerNonUserCode]
	public SC_InviteCodeNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_InviteCodeNotify(SC_InviteCodeNotify other)
		: this()
	{
		inviteCode_ = other.inviteCode_;
		boundInviteCode_ = other.boundInviteCode_;
		invitees_ = other.invitees_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_InviteCodeNotify Clone()
	{
		return new SC_InviteCodeNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_InviteCodeNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_InviteCodeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InviteCode != other.InviteCode)
		{
			return false;
		}
		if (BoundInviteCode != other.BoundInviteCode)
		{
			return false;
		}
		if (!invitees_.Equals(other.invitees_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InviteCode.Length != 0)
		{
			num ^= InviteCode.GetHashCode();
		}
		if (BoundInviteCode.Length != 0)
		{
			num ^= BoundInviteCode.GetHashCode();
		}
		num ^= invitees_.GetHashCode();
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
		if (InviteCode.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(InviteCode);
		}
		if (BoundInviteCode.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(BoundInviteCode);
		}
		invitees_.WriteTo(output, _repeated_invitees_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (InviteCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviteCode);
		}
		if (BoundInviteCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BoundInviteCode);
		}
		num += invitees_.CalculateSize(_repeated_invitees_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_InviteCodeNotify other)
	{
		if (other != null)
		{
			if (other.InviteCode.Length != 0)
			{
				InviteCode = other.InviteCode;
			}
			if (other.BoundInviteCode.Length != 0)
			{
				BoundInviteCode = other.BoundInviteCode;
			}
			invitees_.Add(other.invitees_);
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
			case 10u:
				InviteCode = input.ReadString();
				break;
			case 18u:
				BoundInviteCode = input.ReadString();
				break;
			case 26u:
				invitees_.AddEntriesFrom(input, _repeated_invitees_codec);
				break;
			}
		}
	}
}
