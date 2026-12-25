using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMomentOfAssistDelegateMission : IMessage<ProMomentOfAssistDelegateMission>, IMessage, IEquatable<ProMomentOfAssistDelegateMission>, IDeepCloneable<ProMomentOfAssistDelegateMission>
{
	private static readonly MessageParser<ProMomentOfAssistDelegateMission> _parser = new MessageParser<ProMomentOfAssistDelegateMission>(() => new ProMomentOfAssistDelegateMission());

	private UnknownFieldSet _unknownFields;

	public const int DelegateMissionIdFieldNumber = 1;

	private int DelegateMissionId_;

	public const int AssistMembersFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_AssistMembers_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> AssistMembers_ = new RepeatedField<string>();

	public const int IsPendingFieldNumber = 3;

	private bool IsPending_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMomentOfAssistDelegateMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DelegateMissionId
	{
		get
		{
			return DelegateMissionId_;
		}
		set
		{
			DelegateMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> AssistMembers => AssistMembers_;

	[DebuggerNonUserCode]
	public bool IsPending
	{
		get
		{
			return IsPending_;
		}
		set
		{
			IsPending_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMomentOfAssistDelegateMission()
	{
	}

	[DebuggerNonUserCode]
	public ProMomentOfAssistDelegateMission(ProMomentOfAssistDelegateMission p1)
		: this()
	{
		DelegateMissionId_ = p1.DelegateMissionId_;
		AssistMembers_ = p1.AssistMembers_.Clone();
		IsPending_ = p1.IsPending_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfAssistDelegateMission Clone()
	{
		return new ProMomentOfAssistDelegateMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMomentOfAssistDelegateMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfAssistDelegateMission p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DelegateMissionId != p1.DelegateMissionId)
		{
			return false;
		}
		if (!AssistMembers_.Equals(p1.AssistMembers_))
		{
			return false;
		}
		if (IsPending != p1.IsPending)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DelegateMissionId != 0)
		{
			num ^= DelegateMissionId.GetHashCode();
		}
		num ^= AssistMembers_.GetHashCode();
		if (IsPending)
		{
			num ^= IsPending.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (DelegateMissionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DelegateMissionId);
		}
		AssistMembers_.WriteTo(p1, _repeated_AssistMembers_codec);
		if (IsPending)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsPending);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DelegateMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DelegateMissionId);
		}
		num += AssistMembers_.CalculateSize(_repeated_AssistMembers_codec);
		if (IsPending)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMomentOfAssistDelegateMission p1)
	{
		if (p1 != null)
		{
			if (p1.DelegateMissionId != 0)
			{
				DelegateMissionId = p1.DelegateMissionId;
			}
			AssistMembers_.Add(p1.AssistMembers_);
			if (p1.IsPending)
			{
				IsPending = p1.IsPending;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				DelegateMissionId = p1.ReadInt32();
				break;
			case 18u:
				AssistMembers_.AddEntriesFrom(p1, _repeated_AssistMembers_codec);
				break;
			case 24u:
				IsPending = p1.ReadBool();
				break;
			}
		}
	}
}
