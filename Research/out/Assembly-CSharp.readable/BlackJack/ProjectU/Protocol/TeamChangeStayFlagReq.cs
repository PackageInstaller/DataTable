using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamChangeStayFlagReq : IMessage<TeamChangeStayFlagReq>, IMessage, IEquatable<TeamChangeStayFlagReq>, IDeepCloneable<TeamChangeStayFlagReq>
{
	private static readonly MessageParser<TeamChangeStayFlagReq> _parser = new MessageParser<TeamChangeStayFlagReq>(() => new TeamChangeStayFlagReq());

	private UnknownFieldSet _unknownFields;

	public const int StayAtTeamFlagFieldNumber = 1;

	private bool StayAtTeamFlag_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamChangeStayFlagReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TeamChangeStayFlagReq()
	{
	}

	[DebuggerNonUserCode]
	public TeamChangeStayFlagReq(TeamChangeStayFlagReq p1)
		: this()
	{
		StayAtTeamFlag_ = p1.StayAtTeamFlag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamChangeStayFlagReq Clone()
	{
		return new TeamChangeStayFlagReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamChangeStayFlagReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamChangeStayFlagReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (StayAtTeamFlag)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(TeamChangeStayFlagReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				StayAtTeamFlag = p1.ReadBool();
			}
		}
	}
}
