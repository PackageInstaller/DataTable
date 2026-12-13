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
	public ProMomentOfAssistDelegateMission(ProMomentOfAssistDelegateMission _1)
		: this()
	{
		DelegateMissionId_ = _1.DelegateMissionId_;
		AssistMembers_ = _1.AssistMembers_.Clone();
		IsPending_ = _1.IsPending_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfAssistDelegateMission Clone()
	{
		return new ProMomentOfAssistDelegateMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMomentOfAssistDelegateMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfAssistDelegateMission _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DelegateMissionId != _1.DelegateMissionId)
		{
			return false;
		}
		if (!AssistMembers_.Equals(_1.AssistMembers_))
		{
			return false;
		}
		if (IsPending != _1.IsPending)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (DelegateMissionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DelegateMissionId);
		}
		AssistMembers_.WriteTo(_1, _repeated_AssistMembers_codec);
		if (IsPending)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsPending);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProMomentOfAssistDelegateMission _1)
	{
		if (_1 != null)
		{
			if (_1.DelegateMissionId != 0)
			{
				DelegateMissionId = _1.DelegateMissionId;
			}
			AssistMembers_.Add(_1.AssistMembers_);
			if (_1.IsPending)
			{
				IsPending = _1.IsPending;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				DelegateMissionId = _1.ReadInt32();
				break;
			case 18u:
				AssistMembers_.AddEntriesFrom(_1, _repeated_AssistMembers_codec);
				break;
			case 24u:
				IsPending = _1.ReadBool();
				break;
			}
		}
	}
}
