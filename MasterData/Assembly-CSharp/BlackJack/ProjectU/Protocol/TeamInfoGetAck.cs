using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamInfoGetAck : IMessage<TeamInfoGetAck>, IMessage, IEquatable<TeamInfoGetAck>, IDeepCloneable<TeamInfoGetAck>
{
	private static readonly MessageParser<TeamInfoGetAck> _parser = new MessageParser<TeamInfoGetAck>(() => new TeamInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TeamFieldNumber = 2;

	private ProTeam Team_;

	public const int FrontOfYouWaitingNumsFieldNumber = 3;

	private int FrontOfYouWaitingNums_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(17);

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
	public ProTeam Team
	{
		get
		{
			return Team_;
		}
		set
		{
			Team_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FrontOfYouWaitingNums
	{
		get
		{
			return FrontOfYouWaitingNums_;
		}
		set
		{
			FrontOfYouWaitingNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public TeamInfoGetAck(TeamInfoGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Team_ = ((p1.Team_ != null) ? p1.Team_.Clone() : null);
		FrontOfYouWaitingNums_ = p1.FrontOfYouWaitingNums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamInfoGetAck Clone()
	{
		return new TeamInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamInfoGetAck p1)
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
		if (!object.Equals(Team, p1.Team))
		{
			return false;
		}
		if (FrontOfYouWaitingNums != p1.FrontOfYouWaitingNums)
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
		if (Team_ != null)
		{
			num ^= Team.GetHashCode();
		}
		if (FrontOfYouWaitingNums != 0)
		{
			num ^= FrontOfYouWaitingNums.GetHashCode();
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
		if (Team_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Team);
		}
		if (FrontOfYouWaitingNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FrontOfYouWaitingNums);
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
		if (Team_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Team);
		}
		if (FrontOfYouWaitingNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrontOfYouWaitingNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TeamInfoGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Team_ != null)
		{
			if (Team_ == null)
			{
				Team_ = new ProTeam();
			}
			Team.MergeFrom(p1.Team);
		}
		if (p1.FrontOfYouWaitingNums != 0)
		{
			FrontOfYouWaitingNums = p1.FrontOfYouWaitingNums;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 18u:
				if (Team_ == null)
				{
					Team_ = new ProTeam();
				}
				p1.ReadMessage(Team_);
				break;
			case 24u:
				FrontOfYouWaitingNums = p1.ReadInt32();
				break;
			}
		}
	}
}
