using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamMemberReadyStatusNtf : IMessage<TeamMemberReadyStatusNtf>, IMessage, IEquatable<TeamMemberReadyStatusNtf>, IDeepCloneable<TeamMemberReadyStatusNtf>
{
	private static readonly MessageParser<TeamMemberReadyStatusNtf> _parser = new MessageParser<TeamMemberReadyStatusNtf>(() => new TeamMemberReadyStatusNtf());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private string TargetUserId_ = "";

	public const int ReadyStatusFieldNumber = 2;

	private bool ReadyStatus_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamMemberReadyStatusNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string TargetUserId
	{
		get
		{
			return TargetUserId_;
		}
		set
		{
			TargetUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool ReadyStatus
	{
		get
		{
			return ReadyStatus_;
		}
		set
		{
			ReadyStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamMemberReadyStatusNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamMemberReadyStatusNtf(TeamMemberReadyStatusNtf _1)
		: this()
	{
		TargetUserId_ = _1.TargetUserId_;
		ReadyStatus_ = _1.ReadyStatus_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamMemberReadyStatusNtf Clone()
	{
		return new TeamMemberReadyStatusNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamMemberReadyStatusNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamMemberReadyStatusNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetUserId != _1.TargetUserId)
		{
			return false;
		}
		if (ReadyStatus != _1.ReadyStatus)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetUserId.Length != 0)
		{
			num ^= TargetUserId.GetHashCode();
		}
		if (ReadyStatus)
		{
			num ^= ReadyStatus.GetHashCode();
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
		if (TargetUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(TargetUserId);
		}
		if (ReadyStatus)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(ReadyStatus);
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
		if (TargetUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetUserId);
		}
		if (ReadyStatus)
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
	public void MergeFrom(TeamMemberReadyStatusNtf _1)
	{
		if (_1 != null)
		{
			if (_1.TargetUserId.Length != 0)
			{
				TargetUserId = _1.TargetUserId;
			}
			if (_1.ReadyStatus)
			{
				ReadyStatus = _1.ReadyStatus;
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
			case 10u:
				TargetUserId = _1.ReadString();
				break;
			case 16u:
				ReadyStatus = _1.ReadBool();
				break;
			}
		}
	}
}
