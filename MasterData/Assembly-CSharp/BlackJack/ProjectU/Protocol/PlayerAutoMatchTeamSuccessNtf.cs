using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerAutoMatchTeamSuccessNtf : IMessage<PlayerAutoMatchTeamSuccessNtf>, IMessage, IEquatable<PlayerAutoMatchTeamSuccessNtf>, IDeepCloneable<PlayerAutoMatchTeamSuccessNtf>
{
	private static readonly MessageParser<PlayerAutoMatchTeamSuccessNtf> _parser = new MessageParser<PlayerAutoMatchTeamSuccessNtf>(() => new PlayerAutoMatchTeamSuccessNtf());

	private UnknownFieldSet _unknownFields;

	public const int TeamFieldNumber = 1;

	private ProTeam Team_;

	[DebuggerNonUserCode]
	public static MessageParser<PlayerAutoMatchTeamSuccessNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public PlayerAutoMatchTeamSuccessNtf()
	{
	}

	[DebuggerNonUserCode]
	public PlayerAutoMatchTeamSuccessNtf(PlayerAutoMatchTeamSuccessNtf p1)
		: this()
	{
		Team_ = ((p1.Team_ != null) ? p1.Team_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerAutoMatchTeamSuccessNtf Clone()
	{
		return new PlayerAutoMatchTeamSuccessNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PlayerAutoMatchTeamSuccessNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerAutoMatchTeamSuccessNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Team, p1.Team))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Team_ != null)
		{
			num ^= Team.GetHashCode();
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
		if (Team_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Team);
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
		if (Team_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Team);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerAutoMatchTeamSuccessNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Team_ != null)
		{
			if (Team_ == null)
			{
				Team_ = new ProTeam();
			}
			Team.MergeFrom(p1.Team);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (Team_ == null)
			{
				Team_ = new ProTeam();
			}
			p1.ReadMessage(Team_);
		}
	}
}
