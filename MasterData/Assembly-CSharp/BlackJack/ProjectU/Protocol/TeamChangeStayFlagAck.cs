using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamChangeStayFlagAck : IMessage<TeamChangeStayFlagAck>, IMessage, IEquatable<TeamChangeStayFlagAck>, IDeepCloneable<TeamChangeStayFlagAck>
{
	private static readonly MessageParser<TeamChangeStayFlagAck> _parser = new MessageParser<TeamChangeStayFlagAck>(() => new TeamChangeStayFlagAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StayAtTeamFlagFieldNumber = 2;

	private bool StayAtTeamFlag_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamChangeStayFlagAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool StayAtTeamFlag
	{
		get
		{
			return StayAtTeamFlag_;
		}
		set
		{
			StayAtTeamFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamChangeStayFlagAck()
	{
	}

	[DebuggerNonUserCode]
	public TeamChangeStayFlagAck(TeamChangeStayFlagAck p1)
		: this()
	{
		Result_ = p1.Result_;
		StayAtTeamFlag_ = p1.StayAtTeamFlag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamChangeStayFlagAck Clone()
	{
		return new TeamChangeStayFlagAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamChangeStayFlagAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamChangeStayFlagAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (StayAtTeamFlag != p1.StayAtTeamFlag)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (StayAtTeamFlag)
		{
			num ^= StayAtTeamFlag.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (StayAtTeamFlag)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(StayAtTeamFlag);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (StayAtTeamFlag)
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
	public void MergeFrom(TeamChangeStayFlagAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.StayAtTeamFlag)
			{
				StayAtTeamFlag = p1.StayAtTeamFlag;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				StayAtTeamFlag = p1.ReadBool();
				break;
			}
		}
	}
}
