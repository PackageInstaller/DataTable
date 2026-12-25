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
	public TeamMemberReadyStatusNtf(TeamMemberReadyStatusNtf p1)
		: this()
	{
		TargetUserId_ = p1.TargetUserId_;
		ReadyStatus_ = p1.ReadyStatus_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamMemberReadyStatusNtf Clone()
	{
		return new TeamMemberReadyStatusNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamMemberReadyStatusNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamMemberReadyStatusNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TargetUserId != p1.TargetUserId)
		{
			return false;
		}
		if (ReadyStatus != p1.ReadyStatus)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (TargetUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(TargetUserId);
		}
		if (ReadyStatus)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(ReadyStatus);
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
	public void MergeFrom(TeamMemberReadyStatusNtf p1)
	{
		if (p1 != null)
		{
			if (p1.TargetUserId.Length != 0)
			{
				TargetUserId = p1.TargetUserId;
			}
			if (p1.ReadyStatus)
			{
				ReadyStatus = p1.ReadyStatus;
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
			case 10u:
				TargetUserId = p1.ReadString();
				break;
			case 16u:
				ReadyStatus = p1.ReadBool();
				break;
			}
		}
	}
}
