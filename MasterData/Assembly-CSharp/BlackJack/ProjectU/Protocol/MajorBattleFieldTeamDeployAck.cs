using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldTeamDeployAck : IMessage<MajorBattleFieldTeamDeployAck>, IMessage, IEquatable<MajorBattleFieldTeamDeployAck>, IDeepCloneable<MajorBattleFieldTeamDeployAck>
{
	private static readonly MessageParser<MajorBattleFieldTeamDeployAck> _parser = new MessageParser<MajorBattleFieldTeamDeployAck>(() => new MajorBattleFieldTeamDeployAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int TeamIdFieldNumber = 3;

	private int TeamId_;

	public const int TeamInfoFieldNumber = 4;

	private ProMajorBattleFieldTeamInfo TeamInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldTeamDeployAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldTeamInfo TeamInfo
	{
		get
		{
			return TeamInfo_;
		}
		set
		{
			TeamInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldTeamDeployAck()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldTeamDeployAck(MajorBattleFieldTeamDeployAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		TeamId_ = p1.TeamId_;
		TeamInfo_ = ((p1.TeamInfo_ != null) ? p1.TeamInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldTeamDeployAck Clone()
	{
		return new MajorBattleFieldTeamDeployAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldTeamDeployAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldTeamDeployAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (!object.Equals(TeamInfo, p1.TeamInfo))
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (TeamInfo_ != null)
		{
			num ^= TeamInfo.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (TeamId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TeamId);
		}
		if (TeamInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(TeamInfo);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		if (TeamInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TeamInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldTeamDeployAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.TeamId != 0)
		{
			TeamId = p1.TeamId;
		}
		if (p1.TeamInfo_ != null)
		{
			if (TeamInfo_ == null)
			{
				TeamInfo_ = new ProMajorBattleFieldTeamInfo();
			}
			TeamInfo.MergeFrom(p1.TeamInfo);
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
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				TeamId = p1.ReadInt32();
				break;
			case 34u:
				if (TeamInfo_ == null)
				{
					TeamInfo_ = new ProMajorBattleFieldTeamInfo();
				}
				p1.ReadMessage(TeamInfo_);
				break;
			}
		}
	}
}
