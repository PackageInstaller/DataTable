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
	public TeamChangeStayFlagReq(TeamChangeStayFlagReq _1)
		: this()
	{
		StayAtTeamFlag_ = _1.StayAtTeamFlag_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamChangeStayFlagReq Clone()
	{
		return new TeamChangeStayFlagReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamChangeStayFlagReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamChangeStayFlagReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StayAtTeamFlag != _1.StayAtTeamFlag)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (StayAtTeamFlag)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(StayAtTeamFlag);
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
	public void MergeFrom(TeamChangeStayFlagReq _1)
	{
		if (_1 != null)
		{
			if (_1.StayAtTeamFlag)
			{
				StayAtTeamFlag = _1.StayAtTeamFlag;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				StayAtTeamFlag = _1.ReadBool();
			}
		}
	}
}
